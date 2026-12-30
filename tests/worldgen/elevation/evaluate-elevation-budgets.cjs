// Reports the eight owner-accepted F2 budgets from complete raw observations without imposing CI timing assertions.
// Keeps deviations and qualification limits visible; malformed/incomplete evidence is an error, slower hardware is not.
const fs=require('node:fs'),path=require('node:path');
const types=['Pangea','Continents','Archipelagos'],sizes=['Small','Medium','Large'];
const expected={runtime:'.NET 10.0.13',processor:'Intel64 Family 6 Model 154 Stepping 3, GenuineIntel',gpu:'NVIDIA GeForce RTX 3050 Laptop GPU/PCIe/SSE2',version:'3.3.0 NVIDIA 592.00',framebuffer:'(1280, 720)',vsync:'Off',hiddenWindow:true};
function requireValid(ok,message){if(!ok)throw Error(message);}
function quantile(values,p){requireValid(values.length>0,'Empty sample');const a=[...values].sort((x,y)=>x-y),z=(a.length-1)*p,i=Math.floor(z);return a[i]+(a[Math.min(i+1,a.length-1)]-a[i])*(z-i);}
// Schemas describe the unchanged measurement protocol; every numeric cell is checked, even unused columns.
const enginePhases=['harness-empty','B-construct','B-sample','T-construct','T-sample','M-construct','M-sample','D-construct','D-sample','quantization','encoding-validation-copy','reader-validation','complete-generator','layer-validation-generation','CORE-candidate-envelope','CORE-first-execution','CORE-rebuild'];
const engineHeader='phase,iteration,operations,ms,thread_allocated,total_allocated,gc0,gc1,gc2,managed_before,managed_after,managed_sampled_peak,private_before,private_after,private_sampled_peak,working_before,working_after,working_sampled_peak,layer_ms,layer_thread_allocated'.split(',');
const nativeHeader='type,size,view,operation,iteration,cpu_ms,gpu_query_ms,completion_wait_ms,thread_allocated,managed_bytes,color_buffer_bytes'.split(',');
const nativeRepetitions={'first-view-sync':1,'first-view-frame':1,'CPU-recolor':9,'GPU-upload':9,'steady-frame':30,'pan-zoom-select-frame':9,'reflection-harness':9,'first-elevation-and-diagnostics':1,'rebuild-release-and-frame':4};
const timeFields=new Set(['ms','layer_ms','cpu_ms','gpu_query_ms','completion_wait_ms']);
function parseCsv(text,kind,origin){
    const schema=kind==='engine'?engineHeader:nativeHeader,labels=kind==='engine'?new Set(['phase']):new Set(['type','size','operation']);
    const lines=text.replace(/^\uFEFF/,'').trimEnd().split(/\r?\n/),header=lines.shift().split(',');
    requireValid(header.length===schema.length&&header.every((name,i)=>name===schema[i]),'Unexpected '+kind+' CSV header: '+origin);
    return lines.map((line,index)=>{
        const cells=line.split(',');requireValid(cells.length===header.length,'Incomplete CSV row: '+origin+':'+(index+2));
        return Object.fromEntries(cells.map((value,i)=>{
            const name=header[i];requireValid(value.trim().length>0,'Empty '+name+' cell: '+origin+':'+(index+2));
            if(labels.has(name))return[name,value];
            const number=Number(value);requireValid(Number.isFinite(number)&&number>=0,'Invalid nonnegative finite '+name+': '+origin+':'+(index+2));
            if(!timeFields.has(name))requireValid(Number.isSafeInteger(number),'Expected safe integer '+name+': '+origin+':'+(index+2));
            return[name,number];
        }));
    });
}
function csv(file,kind){return parseCsv(fs.readFileSync(file,'utf8'),kind,file);}
function checkIterations(group,count,label){requireValid(group.length===count&&new Set(group.map(x=>x.iteration)).size===count&&group.every(x=>Number.isSafeInteger(x.iteration)&&x.iteration>=0&&x.iteration<count),'Invalid iteration coverage: '+label);}
function validateEngineRows(rows,key,size){
    requireValid(rows.length===153,'Expected 17x9 engine rows: '+key);
    const phases=new Set(rows.map(x=>x.phase));requireValid(phases.size===enginePhases.length&&enginePhases.every(x=>phases.has(x)),'Unexpected exact engine phase set: '+key);
    const cells={Small:20000,Medium:45000,Large:80000}[size];requireValid(cells!==undefined,'Unknown engine size');
    for(const phase of enginePhases){const group=rows.filter(x=>x.phase===phase);checkIterations(group,9,key+'/'+phase);const operations=phase.endsWith('-sample')||['quantization','encoding-validation-copy','reader-validation'].includes(phase)?cells:1;requireValid(group.every(x=>x.operations===operations),'Wrong operation count: '+key+'/'+phase);}
    for(const row of rows)for(const prefix of ['managed','private','working'])requireValid(row[prefix+'_sampled_peak']>=row[prefix+'_before']&&row[prefix+'_sampled_peak']>=row[prefix+'_after'],'Sampled peak below its endpoints: '+key+'/'+prefix);
}
function validateNativeRows(rows){
    requireValid([6777,7389,8001].includes(rows.length),'Expected complete historical, P or P/C native protocol');const lastView=rows.length===8001?24:rows.length===7389?23:22,groups=new Map();
    for(const row of rows){const count=nativeRepetitions[row.operation];requireValid(types.includes(row.type)&&sizes.includes(row.size)&&Object.hasOwn(nativeRepetitions,row.operation),'Unknown native case/operation');
        const lifecycle=['first-elevation-and-diagnostics','rebuild-release-and-frame'].includes(row.operation);requireValid(Number.isSafeInteger(row.view)&&(lifecycle?row.view===14:row.view>=12&&row.view<=lastView),'Invalid native view index');
        requireValid(Number.isSafeInteger(row.iteration)&&row.iteration>=0&&row.iteration<count,'Invalid native iteration index');
        requireValid(row.color_buffer_bytes==={Small:20000,Medium:45000,Large:80000}[row.size]*18*4,'Invalid logical color buffer length');
        const key=[row.type,row.size,row.view,row.operation].join('/');if(!groups.has(key))groups.set(key,[]);groups.get(key).push(row);
    }
    for(const type of types)for(const size of sizes){for(let view=12;view<=lastView;view++)for(const [op,count]of Object.entries(nativeRepetitions)){const lifecycle=['first-elevation-and-diagnostics','rebuild-release-and-frame'].includes(op);if(lifecycle&&view!==14)continue;checkIterations(groups.get([type,size,view,op].join('/'))||[],count,[type,size,view,op].join('/'));}}
    return groups;
}
function maximum(samples){requireValid(samples.length>0,'Missing budget evidence');return samples.reduce((best,next)=>next.value>best.value?next:best);}
function diagnosticCoverage(groups,responses){
    const last=groups.has('Pangea/Small/24/first-view-sync')?24:groups.has('Pangea/Small/23/first-view-sync')?23:22;
    const expected=new Set(types.flatMap(type=>sizes.flatMap(size=>Array.from({length:last-11},(_,i)=>[type,size,i+12].join('/')))));
    requireValid(responses.length===expected.size&&responses.every(row=>expected.delete(row.case))&&expected.size===0,'Incomplete exact P03 view coverage');
}
function diagnosticResponses(groups){
    const last=groups.has('Pangea/Small/24/first-view-sync')?24:groups.has('Pangea/Small/23/first-view-sync')?23:22,responses=[];
    for(const type of types)for(const size of sizes)for(let view=12;view<=last;view++){
        const key=[type,size,view],a=groups.get([...key,'first-view-sync'].join('/'))[0],b=groups.get([...key,'first-view-frame'].join('/'))[0];
        responses.push({case:key.join('/'),value:a.cpu_ms+a.completion_wait_ms+b.cpu_ms+b.completion_wait_ms,n:1});
    }
    diagnosticCoverage(groups,responses);return responses;
}
function describe(value,limit){return value<=limit?'OBSERVED_WITHIN_TARGET':'OBSERVED_DEVIATION';}
function selfTest(){
    requireValid(quantile([20,10],.95)===19.5&&quantile([7],.95)===7,'Quantile control');
    requireValid(describe(128,128)==='OBSERVED_WITHIN_TARGET'&&describe(129,128)==='OBSERVED_DEVIATION','Deviations remain nonblocking observations');
    requireValid(maximum([{value:1},{value:3},{value:2}]).value===3,'Keep unfavorable maximum');
    const make=(header,labels)=>Object.fromEntries(header.map(name=>[name,labels[name]??(timeFields.has(name)?1:0)]));
    const engine=enginePhases.flatMap(phase=>Array.from({length:9},(_,iteration)=>make(engineHeader,{phase,iteration,operations:phase.endsWith('-sample')||['quantization','encoding-validation-copy','reader-validation'].includes(phase)?20000:1})));
    const native=types.flatMap(type=>sizes.flatMap(size=>Array.from({length:11},(_,i)=>i+12).flatMap(view=>Object.entries(nativeRepetitions).flatMap(([operation,count])=>['first-elevation-and-diagnostics','rebuild-release-and-frame'].includes(operation)&&view!==14?[]:Array.from({length:count},(_,iteration)=>make(nativeHeader,{type,size,view,operation,iteration,color_buffer_bytes:{Small:20000,Medium:45000,Large:80000}[size]*72}))))));
    const serialize=(header,rows)=>header.join(',')+'\n'+rows.map(row=>header.map(key=>row[key]).join(',')).join('\n')+'\n';
    const check=(kind,rows)=>{const parsed=parseCsv(serialize(kind==='engine'?engineHeader:nativeHeader,rows),kind,'synthetic control');if(kind==='engine')validateEngineRows(parsed,'control','Small');else validateNativeRows(parsed);};
    const mountainNative=native.concat(types.flatMap(type=>sizes.flatMap(size=>Object.entries(nativeRepetitions).filter(([operation])=>!['first-elevation-and-diagnostics','rebuild-release-and-frame'].includes(operation)).flatMap(([operation,count])=>Array.from({length:count},(_,iteration)=>make(nativeHeader,{type,size,view:23,operation,iteration,color_buffer_bytes:{Small:20000,Medium:45000,Large:80000}[size]*72}))))));
    check('engine',engine);check('native',native);check('native',mountainNative);let negatives=0;
    function reject(kind,source,mutate){const rows=source.map(x=>({...x}));mutate(rows);let rejected=false;try{check(kind,rows);}catch{rejected=true;}requireValid(rejected,'Malformed '+kind+' evidence accepted');negatives++;}
    const slowMountain=mountainNative.map(row=>({...row}));
    slowMountain.find(row=>row.type==='Pangea'&&row.size==='Small'&&row.view===23&&row.operation==='first-view-sync').cpu_ms=500;
    const mountainGroups=validateNativeRows(slowMountain),responses=diagnosticResponses(mountainGroups);
    requireValid(maximum(responses).case==='Pangea/Small/23'&&maximum(responses).value>=500,'P03 ignored slow view 23');
    let omitted=false;try{diagnosticCoverage(mountainGroups,responses.filter(row=>!row.case.endsWith('/23')));}catch{omitted=true;}
    requireValid(omitted,'P03 accepted a report omitting view 23');negatives++;
    reject('native',mountainNative,r=>r.pop());
    reject('native',mountainNative,r=>r.find(x=>x.view===23).view=24);
    const coastalNative=mountainNative.concat(types.flatMap(type=>sizes.flatMap(size=>Object.entries(nativeRepetitions).filter(([op])=>!['first-elevation-and-diagnostics','rebuild-release-and-frame'].includes(op)).flatMap(([operation,count])=>Array.from({length:count},(_,iteration)=>make(nativeHeader,{type,size,view:24,operation,iteration,color_buffer_bytes:{Small:20000,Medium:45000,Large:80000}[size]*72}))))));
    check('native',coastalNative);
    const coastalGroups=validateNativeRows(coastalNative),coastalResponses=diagnosticResponses(coastalGroups);
    let omittedCoast=false;try{diagnosticCoverage(coastalGroups,coastalResponses.filter(row=>!row.case.endsWith('/24')));}catch{omittedCoast=true;}
    requireValid(omittedCoast,'P03 accepted a report omitting coastal view 24');negatives++;
    reject('native',coastalNative,r=>r.find(x=>x.view===24).view=25);
    reject('engine',engine,r=>{for(const x of r)if(x.phase==='B-sample')x.phase='unrecognized-phase';});
    reject('engine',engine,r=>{for(const x of r)if(x.phase==='B-sample')x.phase='T-sample';});
    for(const value of ['', '  ','NaN','Infinity','-Infinity',-1])reject('engine',engine,r=>r[0].ms=value);
    reject('engine',engine,r=>r[0].layer_thread_allocated='');
    reject('engine',engine,r=>r[0].managed_after=Infinity);
    for(const key of ['iteration','operations','thread_allocated','total_allocated','gc0','gc1','gc2','managed_before','managed_after','managed_sampled_peak','private_before','private_after','private_sampled_peak','working_before','working_after','working_sampled_peak','layer_thread_allocated'])reject('engine',engine,r=>r[0][key]=.5);
    reject('engine',engine,r=>r[0].iteration=9);reject('engine',engine,r=>r[1].iteration=0);reject('engine',engine,r=>r[0].operations=0);
    reject('engine',engine,r=>r[0].managed_before=2);reject('engine',engine,r=>r[0].thread_allocated=Number.MAX_SAFE_INTEGER+1);
    for(const value of ['', '  ','NaN','Infinity',-1])reject('native',native,r=>r[0].gpu_query_ms=value);
    for(const key of ['view','iteration','thread_allocated','managed_bytes','color_buffer_bytes'])reject('native',native,r=>r[0][key]=.5);
    reject('native',native,r=>r[0].view=23);reject('native',native,r=>r[0].operation='unknown');reject('native',native,r=>r[0].type='Unknown');
    reject('native',native,r=>r[0].color_buffer_bytes=0);
    reject('native',native,r=>r.find(x=>x.operation==='rebuild-release-and-frame').iteration=4);
    reject('native',native,r=>r.find(x=>x.operation==='first-elevation-and-diagnostics').iteration=1);
    reject('native',native,r=>r.find(x=>x.operation==='first-view-sync').iteration=-1);
    let badHeader=false;try{parseCsv('phase,phase\n0,0','engine','control');}catch{badHeader=true;}requireValid(badHeader,'Malformed header accepted');negatives++;
    console.log('PASS budget parser: 4 complete synthetic protocols, '+negatives+' negative controls, unchanged percentile/budget/nonblocking-deviation controls.');
}
if(process.argv[2]==='--self-test'){selfTest();process.exit(0);}
try{
    const [engineDirectory,nativeDirectory,destination]=process.argv.slice(2);requireValid(engineDirectory&&nativeDirectory&&destination,'Use <engine-directory> <native-directory> <fresh-report-directory>');requireValid(!fs.existsSync(destination),'Use a fresh report directory');
    const differences=[],engine=[],native=csv(path.join(nativeDirectory,'native.csv'),'native'),env=JSON.parse(fs.readFileSync(path.join(nativeDirectory,'environment.json'),'utf8'));
    // Current native generation may include P; historical F2 budgets must not imply numerical-policy equivalence.
    function generationCondition(metadata,label){const revision=Object.hasOwn(metadata,'generationRevision')?metadata.generationRevision:1;requireValid(Number.isSafeInteger(revision)&&revision>=1,'Invalid generation revision metadata');if(revision!==1)differences.push(label+' generation revision '+revision+' differs from historical F2 revision 1');}
    generationCondition(env,"Native");
    for(const [key,value]of Object.entries(expected))if(env[key]!==value)differences.push('Native '+key+': '+JSON.stringify(env[key]));
    for(const type of types)for(const size of sizes){const key=type+'-'+size,rows=csv(path.join(engineDirectory,key+'.csv'),'engine'),metadata=JSON.parse(fs.readFileSync(path.join(engineDirectory,key+'-environment.json'),'utf8'));
        validateEngineRows(rows,key,size);generationCondition(metadata,key);
        requireValid(metadata.type===type&&metadata.size===size&&metadata.seed==='0'&&metadata.warmups===2&&metadata.repetitions===9,'Engine protocol changed: '+key);
        for(const field of ['runtime','processor'])if(metadata[field]!==expected[field])differences.push(key+' '+field+': '+metadata[field]);
        if(metadata.architecture!=='X64'||metadata.processors!==16||metadata.serverGC!==false)differences.push(key+' CPU/GC qualification differs');
        for(const row of rows)engine.push({...row,type,size});
    }
    requireValid(env.operationWarmups===2&&env.operationRepetitions===9&&env.warmupFrames===5&&env.steadyFrames===30,'Native warmup protocol differs');
    const groups=validateNativeRows(native);
    const end=x=>x.cpu_ms+x.completion_wait_ms,budgets=[];
    function budget(id,label,unit,limit,samples,method,limitations){const worst=maximum(samples);budgets.push({id,label,unit,limit,observed:worst.value,decision:describe(worst.value,limit),qualification:differences.length?'CONDITION_DIFFERENCE_REVIEW_REQUIRED':'MATCHES_RECORDED_F2_HARDWARE_AND_PROTOCOL',groups:samples.length,worst,method,limitations,samples});}
    const large=types.map(type=>{const r=engine.filter(x=>x.type===type&&x.size==='Large'&&x.phase==='CORE-rebuild');return{case:type+'/Large',value:quantile(r.map(x=>x.ms),.95),n:r.length,maximum:Math.max(...r.map(x=>x.ms))};});
    budget('P01','Large CORE rebuild P95','ms',350,large,'Worst per-WorldType P95; linear interpolation','Nine repetitions after two warmups; seed 0; real prerequisites prebuilt, not full world generation.');
    budget('P02','First Elevation visualization','ms',500,native.filter(x=>x.operation==='first-elevation-and-diagnostics').map(x=>({case:x.type+'/'+x.size,value:end(x),n:1})),'Maximum observed CPU plus subsequent completion wait','One cold observation per world; stage/diagnostics/frame, not application startup or a cold-tail guarantee.');
    const responses=diagnosticResponses(groups);
    budget('P03','Diagnostic response','ms',100,responses,'Maximum of sequential measured sync plus first-frame intervals','F2 proxy excludes the preceding selector/camera-fit call and physical input/compositor latency; one observation per view/world.');
    function groupP95(op){return [...groups.entries()].filter(([,g])=>g[0].operation===op).map(([key,g])=>({case:key,value:quantile(g.map(end),.95),n:g.length,maximum:Math.max(...g.map(end))}));}
    budget('P04','Upload and completion P95','ms',15,groupP95('GPU-upload'),'Worst per-view/world P95 of CPU submission plus following GL.Finish','GPU elapsed query is reported separately, not added as independent time or interpreted as pure DMA bandwidth.');
    budget('P05','Frame P95','ms',33.3,[...groupP95('steady-frame'),...groupP95('pan-zoom-select-frame')],'Worst separate steady/interactive group P95 of serialized CPU plus completion wait','30 steady / 9 programmatic interactive samples; hidden window, VSync Off, forced completion differs from normal pipelining.');
    budget('P06','Stable UI caller-thread allocations','bytes',128*1024,native.filter(x=>x.operation==='steady-frame').map(x=>({case:[x.type,x.size,x.view,x.iteration].join('/'),value:x.thread_allocated,n:1})),'Maximum observed warm steady-frame allocation, not merely median','Includes reflection harness; warm-up and sampled routes only; no assertion about every future screen/frame.');
    budget('P07','Sampled Engine managed increment','bytes',64*1024*1024,engine.map(x=>({case:[x.type,x.size,x.phase,x.iteration].join('/'),value:Math.max(0,x.managed_sampled_peak-x.managed_before),n:1})),'Maximum sampled peak-minus-operation-start','2 ms observer gives a lower bound on instantaneous peaks; fixed cohort and test readers/scalars already exist; not exact ownership.');
    budget('P08','Sampled graphical managed memory','bytes',256*1024*1024,native.map(x=>({case:[x.type,x.size,x.view,x.operation,x.iteration].join('/'),value:x.managed_bytes,n:1})),'Maximum row-observed managed memory','Includes harness/garbage/JIT/GC scheduling; not exact instantaneous peak, physical RAM ownership or GPU VRAM.');
    fs.mkdirSync(destination,{recursive:true});const result={acceptedIn:'WG-03-F3 owner authorization',baseline:'6604f61ddfa62f0c2064e389baadcc18bce2964e',expectedConditions:expected,conditionDifferences:differences,engineRows:engine.length,nativeRows:native.length,budgets,policy:'Conditional reporting only. Deviations remain visible and return exit 0; malformed evidence returns exit 1. No independent Auditor execution or owner acceptance is inferred.'};
    fs.writeFileSync(path.join(destination,'budgets.json'),JSON.stringify(result,null,2));fs.writeFileSync(path.join(destination,'budgets.csv'),'id,label,unit,limit,observed,decision,qualification\n'+budgets.map(x=>[x.id,x.label,x.unit,x.limit,x.observed,x.decision,x.qualification].join(',')).join('\n')+'\n');console.log(JSON.stringify({conditionDifferences:differences,budgets:budgets.map(({id,observed,limit,decision})=>({id,observed,limit,decision}))},null,2));
}catch(error){console.error('FAIL budget evidence validation: '+error.stack);process.exitCode=1;}
