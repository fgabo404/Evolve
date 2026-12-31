// Independently audits accepted revision-3 references and preserves the historical freeze audit protocol.
// Binds exact publications, Landmass, six field locks and summit metadata using Node/Brotli and AwayFromZero.
'use strict';
const fs=require('node:fs'),path=require('node:path'),zlib=require('node:zlib'),crypto=require('node:crypto');
const assert=(ok,message)=>{if(!ok)throw Error(message);};
const sha=b=>crypto.createHash('sha256').update(b).digest('hex').toUpperCase();
const load=p=>JSON.parse(fs.readFileSync(p,'utf8').replace(/^\uFEFF/,''));
function roundAway(value){const magnitude=Math.abs(value),floor=Math.floor(magnitude);return Math.sign(value)*(floor+(magnitude-floor>=.5?1:0));}
function quantize(h,land){assert(Number.isFinite(h),'Nonfinite provisional height');return land?roundAway(Math.max(1,Math.min(99,h))):0;}
function validateFields(fields,payload,land,count){
    assert(fields.length===count*48&&payload.length===count+24,'Invalid complete field/payload lengths');
    for(let cell=0;cell<count;cell++){
        const values=Array.from({length:6},(_,i)=>fields.readDoubleLE(cell*48+i*8));
        assert(values.every(Number.isFinite)&&values[5]<=0,'Nonfinite or positive C');
        const isLand=land.readInt32LE(16+cell*4)>0;
        const height=values.reduce((sum,next)=>sum+next,0);
        assert(payload[24+cell]===quantize(height,isLand),'Independent B+T+M+D+P+C quantization differs at '+cell);
        if(!isLand)assert(values.every(v=>v===0),'Ocean has nonzero contributions');
    }
}
function controls(){
    const rounding=[[-3.5,-4],[-2.5,-3],[-1.5,-2],[0,0],[1.5,2],[2.4999999999999996,2],[2.5,3],[2.5000000000000004,3],[3.5,4],[98.5,99]];
    for(const [input,expected] of rounding)assert(roundAway(input)===expected,'AwayFromZero midpoint/neighbor control');
    for(const [input,expected] of [[-2.5,1],[.5,1],[1.5,2],[2.5,3],[3.5,4],[98.5,99],[110,99]])assert(quantize(input,true)===expected,'Clamp-before-AwayFromZero control');
    assert(quantize(99,false)===0,'Ocean quantization control');
    const fields=Buffer.alloc(48),payload=Buffer.alloc(25),land=Buffer.alloc(20);fields.writeDoubleLE(3,0);payload[24]=3;land.writeInt32LE(1,16);validateFields(fields,payload,land,1);
    let rejected=0;
    for(const mutate of [b=>b.writeDoubleLE(NaN,0),b=>b.writeDoubleLE(1,40),b=>b.writeDoubleLE(4,0)]){const bad=Buffer.from(fields);mutate(bad);try{validateFields(bad,payload,land,1);}catch{rejected++;}}
    const midpoint=Buffer.from(fields);midpoint.writeDoubleLE(2.5,0);const awayPayload=Buffer.from(payload);awayPayload[24]=3;validateFields(midpoint,awayPayload,land,1);
    const bankersPayload=Buffer.from(awayPayload);bankersPayload[24]=2;try{validateFields(midpoint,bankersPayload,land,1);}catch{rejected++;}
    assert(rejected===4,'Malformed fields or banker midpoint escaped the independent oracle');
}
function validateReferenceCase(e,current,previous,land,metadata){
    const n={Small:20000,Medium:45000,Large:80000}[e.size],s={Small:0,Medium:1,Large:2}[e.size],t={Pangea:0,Continents:1,Archipelagos:2}[e.type];
    assert(Number.isInteger(n)&&Number.isInteger(t)&&e.cells===n&&e.length===n+24&&current.length===n+24&&previous.length===n+24&&land.length===16+n*4,'Invalid complete reference length');
    for(const [bytes,revision]of [[current,3],[previous,2]])assert(bytes.readUInt32LE(0)===0x56454c45&&bytes.readUInt32LE(4)===1&&bytes.readUInt32LE(8)===revision&&bytes.readUInt32LE(12)===s&&bytes.readUInt32LE(16)===n&&bytes.readUInt32LE(20)===t,'Invalid accepted payload header');
    assert(land.readUInt32LE(0)===0x4c4d4153&&land.readUInt32LE(4)===1&&land.readUInt32LE(8)===s&&land.readUInt32LE(12)===n,'Invalid accepted Landmass header');
    for(let cell=0;cell<n;cell++){const terrestrial=land.readInt32LE(16+cell*4)>0,h=current[24+cell],old=previous[24+cell];assert(terrestrial?h>=1&&h<=99&&old>=1&&old<=99:h===0&&old===0,'Reference Landmass/height identity differs');assert(h<=old&&(old<60||h===old),'Reference coast raises terrain or changes high mountains');}
    assert(Array.isArray(metadata.Summits)&&metadata.Summits.length===e.summits,'Invalid summit count');
    for(const peak of metadata.Summits)assert(Number.isSafeInteger(peak.CellId)&&peak.CellId>=0&&peak.CellId<n&&current[24+peak.CellId]===peak.PublishedHeight&&previous[24+peak.CellId]===peak.PublishedHeight,'Reference summit binding differs');
}
function referenceControls(){
    const n=20000,e={type:'Pangea',size:'Small',cells:n,length:n+24,summits:0},current=Buffer.alloc(n+24,3),previous=Buffer.alloc(n+24,3),land=Buffer.alloc(n*4+16);
    for(const [b,r]of[[current,3],[previous,2]])[0x56454c45,1,r,0,n,0].forEach((v,i)=>b.writeUInt32LE(v,i*4));
    [0x4c4d4153,1,0,n].forEach((v,i)=>land.writeUInt32LE(v,i*4));for(let i=0;i<n;i++)land.writeInt32LE(1,16+i*4);
    validateReferenceCase(e,current,previous,land,{Summits:[]});let rejected=0;
    for(const mutate of [b=>b.writeUInt32LE(2,8),b=>b.writeUInt32LE(n-1,16),b=>b[24]=0,b=>b[24]=100,b=>b[24]=4]){const bad=Buffer.from(current);mutate(bad);try{validateReferenceCase(e,bad,previous,land,{Summits:[]});}catch{rejected++;}}
    const wrongLand=Buffer.from(land);wrongLand.writeInt32LE(-1,16);try{validateReferenceCase(e,current,previous,wrongLand,{Summits:[]});}catch{rejected++;}
    try{validateReferenceCase({...e,summits:1},current,previous,land,{Summits:[{CellId:0,PublishedHeight:90}]});}catch{rejected++;}
    assert(rejected===7,'Malformed accepted reference escaped controls');return rejected;
}
function acceptedReferences(root,destination,fieldDirectory){
    assert(root&&destination&&!fs.existsSync(destination),'Use --references <reference-directory> <new-report-directory> [original-fields-directory]');
    const bytes=fs.readFileSync(path.join(root,'revision3-lock.json')),digest=fs.readFileSync(path.join(root,'revision3-lock.sha256'),'utf8').trim();assert(sha(bytes)===digest,'Root reference manifest SHA differs');
    const manifest=JSON.parse(bytes),names=['revision3','revision2','landmass','mountains'],bundles={};
    assert(manifest.schema===1&&manifest.status==='accepted'&&manifest.generationRevision===3&&manifest.sourceCommit==='fa8a066932de0277cc727b449fa95ef2929a74f5'&&manifest.entries.length===369&&JSON.stringify(manifest.fieldOrder)===JSON.stringify(['B','T','M','D','P','C']),'Invalid accepted manifest');
    assert(Object.keys(manifest.bundles).sort().join('/')===names.sort().join('/'),'Unexpected reference bundle set');
    for(const name of names){const item=manifest.bundles[name];assert(path.basename(item.file)===item.file,'Unsafe bundle path');const packed=fs.readFileSync(path.join(root,item.file));assert(packed.length===item.compressedLength&&sha(packed)===item.compressedSHA256,'Compressed bundle binding differs');const raw=zlib.brotliDecompressSync(packed,{maxOutputLength:item.length+1});assert(raw.length===item.length&&sha(raw)===item.sha256,'Logical bundle binding differs');bundles[name]=raw;}
    let offset=0,landOffset=0,metaOffset=0,cells=0,summits=0;const seen=new Set(),records=[];
    for(const e of manifest.entries){
        const id=[e.type,e.size,e.seed].join('/');assert(!seen.has(id)&&e.offset===offset&&e.landmassOffset===landOffset&&e.metadataOffset===metaOffset&&e.fieldsLength===e.cells*48,'Duplicate/noncontiguous reference');seen.add(id);
        const payload=bundles.revision3.subarray(offset,offset+e.length),previous=bundles.revision2.subarray(offset,offset+e.length),land=bundles.landmass.subarray(landOffset,landOffset+e.landmassLength),meta=bundles.mountains.subarray(metaOffset,metaOffset+e.metadataLength);
        assert(sha(payload)===e.sha256&&sha(previous)===e.revision2SHA256&&sha(land)===e.landmassSHA256&&sha(meta)===e.metadataSHA256,'Individual accepted binding differs');
        validateReferenceCase(e,payload,previous,land,JSON.parse(meta));
        assert(Object.keys(e.fieldSHA256).sort().join('/')===['B','T','M','D','P','C'].sort().join('/'),'Incomplete six-field lock');
        if(fieldDirectory){const name=[e.type,e.size,e.seed].join('-')+'.fields.br',packed=fs.readFileSync(path.join(fieldDirectory,name));assert(sha(packed)===e.sourceFieldsCompressedSHA256,'Original field physical SHA differs');const fields=zlib.brotliDecompressSync(packed,{maxOutputLength:e.fieldsLength+1});assert(sha(fields)===e.fieldsSHA256,'Complete six-field SHA differs');validateFields(fields,payload,land,e.cells);
            for(let k=0;k<6;k++){const component=Buffer.alloc(e.cells*8);for(let cell=0;cell<e.cells;cell++)fields.copy(component,cell*8,(cell*6+k)*8,(cell*6+k+1)*8);assert(sha(component)===e.fieldSHA256['BTMDPC'[k]],'Individual IEEE754 field SHA differs');}}
        records.push({case:id,payloadSHA256:e.sha256,fieldsSHA256:e.fieldsSHA256,landmassSHA256:e.landmassSHA256,metadataSHA256:e.metadataSHA256});offset+=e.length;landOffset+=e.landmassLength;metaOffset+=e.metadataLength;cells+=e.cells;summits+=e.summits;
    }
    assert(cells===17835000&&summits===606&&offset===bundles.revision3.length&&offset===bundles.revision2.length&&landOffset===bundles.landmass.length&&metaOffset===bundles.mountains.length,'Incomplete/trailing accepted archive');
    fs.mkdirSync(destination,{recursive:true});fs.writeFileSync(path.join(destination,'audit.json'),JSON.stringify({status:'accepted',sourceCommit:manifest.sourceCommit,worlds:369,cells,summits,rounding:'AwayFromZero',completeFieldsVerified:!!fieldDirectory,negativeControls:11,records},null,2));
    console.log(`PASS accepted binary references: 369 revision-3 and 369 revision-2 payloads; ${cells} cells; ${summits} summit records; Landmass, all SHA/interval/header bindings${fieldDirectory?', six complete IEEE754 fields':''}; 11 negative controls.`);
}
try{
    controls();referenceControls();if(process.argv[2]==='--self-test'){console.log('PASS AwayFromZero: 10 midpoint/neighbor vectors, 7 clamp vectors, ocean identity; 4 malformed/banker and 7 accepted-reference controls');return;}
    if(process.argv[2]==='--references'){acceptedReferences(...process.argv.slice(3));return;}
    const [frozen,revision2,destination,after]=process.argv.slice(2);assert(frozen&&revision2&&destination&&!fs.existsSync(destination),'Use <freeze> <original-revision2> <new-audit-directory> [verified-after]');
    const manifest=load(path.join(frozen,'manifest.json')),old=load(path.join(revision2,'manifest.json'));
    const key=e=>[e.type,e.size,e.seed].join('/'),original=new Map(old.entries.map(e=>[key(e),e]));
    assert(manifest.generationRevision===3&&manifest.provisional===true&&manifest.failures===0&&manifest.entries.length===369&&original.size===369,'Invalid matrix manifest');
    const seen=new Set(),rows=[];let cells=0,summits=0;
    const afterManifest=after?load(path.join(after,'manifest.json')):null,afterCases=afterManifest?new Map(afterManifest.entries.map(e=>[key(e),e])):null;
    if(afterManifest)assert(afterManifest.generationRevision===3&&afterManifest.failures===0&&afterCases.size===369,'Incomplete after manifest');
    for(const entry of manifest.entries){
        const id=key(entry),prior=original.get(id),name=[entry.type,entry.size,entry.seed].join('-');
        assert(prior&&!seen.has(id)&&!name.includes('/')&&!name.includes('\\'),'Unknown/duplicate/unsafe case');seen.add(id);
        const count={Small:20000,Medium:45000,Large:80000}[entry.size],type={Pangea:0,Continents:1,Archipelagos:2}[entry.type],size={Small:0,Medium:1,Large:2}[entry.size];
        const packed=fs.readFileSync(path.join(frozen,name+'.payload.br')),fieldPacked=fs.readFileSync(path.join(frozen,name+'.fields.br'));
        const payload=zlib.brotliDecompressSync(packed,{maxOutputLength:count+25}),fields=zlib.brotliDecompressSync(fieldPacked,{maxOutputLength:count*48+1});
        const meta=fs.readFileSync(path.join(frozen,name+'.mountains.json')),land=fs.readFileSync(path.join(revision2,prior.landmass));
        assert(sha(payload)===entry.sha256&&sha(fields)===entry.fieldsSHA256&&sha(meta)===entry.metadataSHA256&&sha(land)===entry.landmassSHA256&&sha(land)===prior.landmassSha256.toUpperCase(),'Complete SHA binding mismatch: '+id);
        assert(entry.length===count+24&&entry.fieldsLength===count*48&&payload.readUInt32LE(0)===0x56454c45&&payload.readUInt32LE(4)===1&&payload.readUInt32LE(8)===3&&payload.readUInt32LE(12)===size&&payload.readUInt32LE(16)===count&&payload.readUInt32LE(20)===type,'Invalid revision-3 header: '+id);
        assert(land.length===16+count*4&&land.readUInt32LE(0)===0x4c4d4153&&land.readUInt32LE(4)===1&&land.readUInt32LE(8)===size&&land.readUInt32LE(12)===count,'Invalid Landmass header');
        validateFields(fields,payload,land,count);
        if(after){
            const current=afterCases.get(id);assert(current,'Missing optimized case');
            const actual=zlib.brotliDecompressSync(fs.readFileSync(path.join(after,name+'.payload.br')),{maxOutputLength:count+25});
            assert(actual.equals(payload)&&sha(actual)===current.sha256&&current.fieldsSHA256===entry.fieldsSHA256&&current.metadataSHA256===entry.metadataSHA256&&current.landmassSHA256===entry.landmassSHA256,'Optimized complete payload/field/metadata binding differs');
            assert(fs.readFileSync(path.join(after,name+'.mountains.json')).equals(meta),'Optimized summit/recovery bytes differ');
        }
        const metadata=JSON.parse(meta),historical=load(path.join(revision2,name+'.diagnostics.json'));
        assert(JSON.stringify(metadata)===JSON.stringify(historical)&&metadata.Summits.length===entry.summits,'Complete historical summit/recovery metadata differs');
        cells+=count;summits+=entry.summits;rows.push({case:id,payloadSHA256:sha(payload),fieldsSHA256:sha(fields),physicalPayload:packed.length,physicalFields:fieldPacked.length});
    }
    assert(cells===17835000&&summits===606,'Incomplete totals');fs.mkdirSync(destination,{recursive:true});
    fs.writeFileSync(path.join(destination,'audit.json'),JSON.stringify({generationRevision:3,worlds:rows.length,cells,summits,negativeControls:4,rounding:'AwayFromZero',rows},null,2));
    console.log(`PASS independent coastal freeze: ${rows.length}/369; ${cells} cells, six IEEE754 little-endian fields, ${summits} summit/recovery records; complete Landmass/hash/header/composition bindings.`);
}catch(error){console.error('FAIL independent coastal freeze: '+error.stack);process.exitCode=1;}
