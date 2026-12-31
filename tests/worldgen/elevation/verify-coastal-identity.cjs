// Independently decodes the provisional revision-3 optimization freeze with Node/Brotli.
// Binds complete fields, payloads, mountain metadata and the original immutable Landmass publication.
'use strict';
const fs=require('node:fs'),path=require('node:path'),zlib=require('node:zlib'),crypto=require('node:crypto');
const assert=(ok,message)=>{if(!ok)throw Error(message);};
const sha=b=>crypto.createHash('sha256').update(b).digest('hex').toUpperCase();
const load=p=>JSON.parse(fs.readFileSync(p,'utf8').replace(/^\uFEFF/,''));
function quantize(h,land){if(!land)return 0;h=Math.max(1,Math.min(99,h));const floor=Math.floor(h),part=h-floor;return part<.5?floor:part>.5?floor+1:floor%2===0?floor:floor+1;}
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
    assert(quantize(2.5,true)===2&&quantize(3.5,true)===4&&quantize(-2,true)===1&&quantize(110,true)===99&&quantize(99,false)===0,'Independent quantizer controls');
    const fields=Buffer.alloc(48),payload=Buffer.alloc(25),land=Buffer.alloc(20);fields.writeDoubleLE(3,0);payload[24]=3;land.writeInt32LE(1,16);validateFields(fields,payload,land,1);
    let rejected=0;
    for(const mutate of [b=>b.writeDoubleLE(NaN,0),b=>b.writeDoubleLE(1,40),b=>b.writeDoubleLE(4,0)]){const bad=Buffer.from(fields);mutate(bad);try{validateFields(bad,payload,land,1);}catch{rejected++;}}
    assert(rejected===3,'Malformed fields escaped the independent oracle');
}
try{
    controls();if(process.argv[2]==='--self-test'){console.log('PASS coastal freeze scalar quantization and 3 malformed-field controls');return;}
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
    fs.writeFileSync(path.join(destination,'audit.json'),JSON.stringify({generationRevision:3,worlds:rows.length,cells,summits,negativeControls:3,rows},null,2));
    console.log(`PASS independent coastal freeze: ${rows.length}/369; ${cells} cells, six IEEE754 little-endian fields, ${summits} summit/recovery records; complete Landmass/hash/header/composition bindings.`);
}catch(error){console.error('FAIL independent coastal freeze: '+error.stack);process.exitCode=1;}
