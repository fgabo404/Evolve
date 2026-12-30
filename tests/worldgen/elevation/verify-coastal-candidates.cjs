// Independently decodes complete provisional revision-3 payloads with Node/Brotli.
// Verifies frozen Landmass identity, monotone lowering, high cells and summit heights without Engine code.
'use strict';
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),zlib=require('node:zlib');
const assert=(ok,message)=>{if(!ok)throw Error(message);};
const sha=bytes=>crypto.createHash('sha256').update(bytes).digest('hex').toUpperCase();
function decode(bytes,entry,landmass,before){
    const size={Small:0,Medium:1,Large:2}[entry.size],count={Small:20000,Medium:45000,Large:80000}[entry.size];
    const type={Pangea:0,Continents:1,Archipelagos:2}[entry.type];
    assert(Number.isInteger(size)&&Number.isInteger(type)&&bytes.length===count+24&&entry.length===bytes.length,'Invalid exact length/metadata');
    assert(bytes.readUInt32LE(0)===0x56454c45&&bytes.readUInt32LE(4)===1&&bytes.readUInt32LE(8)===3&&bytes.readUInt32LE(12)===size&&bytes.readUInt32LE(16)===count&&bytes.readUInt32LE(20)===type,'Invalid revision-3 header');
    assert(landmass.length===16+count*4&&landmass.readUInt32LE(0)===0x4c4d4153&&landmass.readUInt32LE(4)===1&&landmass.readUInt32LE(8)===size&&landmass.readUInt32LE(12)===count,'Invalid complete frozen Landmass');
    assert(before.length===bytes.length&&before.readUInt32LE(8)===2,'Invalid frozen revision-2 baseline');
    let changed=0,high=0;
    for(let cell=0;cell<count;cell++){
        const land=landmass.readInt32LE(16+4*cell)>0,h=bytes[24+cell],old=before[24+cell];
        assert(land?h>=1&&h<=99:h===0,'Land/ocean identity/range differs at '+cell);
        assert(h<=old,'Coastal adjustment raised terrain at '+cell);
        if(old>=60){assert(h===old,'Frozen high mountain changed at '+cell);high++;}
        if(h!==old)changed++;
    }
    for(const summit of entry.summits||[])assert(bytes[24+summit.CellId]===summit.PublishedHeight,'Selected summit height changed');
    return{cells:count,changed,high,summits:(entry.summits||[]).length};
}
function selfTest(){
    const count=20000,land=Buffer.alloc(16+count*4),bytes=Buffer.alloc(count+24,2);
    [0x4c4d4153,1,0,count].forEach((v,i)=>land.writeUInt32LE(v,i*4));
    for(let i=0;i<count;i++)land.writeInt32LE(1,16+i*4);
    [0x56454c45,1,3,0,count,0].forEach((v,i)=>bytes.writeUInt32LE(v,i*4));
    const old=Buffer.from(bytes);old.writeUInt32LE(2,8);const entry={type:'Pangea',size:'Small',length:bytes.length};decode(bytes,entry,land,old);
    let negatives=0;
    for(const mutate of [b=>b.writeUInt32LE(2,8),b=>b[24]=0,b=>b[24]=100,b=>b[24]=3,b=>b.writeUInt32LE(19999,16)]){
        const bad=Buffer.from(bytes);mutate(bad);let rejected=false;try{decode(bad,entry,land,old);}catch{rejected=true;}assert(rejected,'Malformed candidate accepted');negatives++;
    }
    assert(zlib.brotliDecompressSync(zlib.brotliCompressSync(bytes)).equals(bytes),'Brotli round trip failed');
    console.log('PASS coastal independent decoder: complete synthetic payload and '+negatives+' negative controls');
}
try{
    selfTest();if(process.argv[2]==='--self-test')return;
    const [baseline,directory,destination]=process.argv.slice(2);assert(baseline&&directory&&destination&&!fs.existsSync(destination),'Use <frozen-baseline> <coastal-matrix> <new-report-directory>');
    const frozen=JSON.parse(fs.readFileSync(path.join(baseline,'manifest.json'),'utf8'));
    const candidate=JSON.parse(fs.readFileSync(path.join(directory,'manifest.json'),'utf8'));
    assert(candidate.generationRevision===3&&candidate.provisional===true&&candidate.entries.length===369&&candidate.failures===0,'Incomplete provisional matrix');
    const key=r=>[r.type,r.size,r.seed].join('/'),oldCases=new Map(frozen.entries.map(r=>[key(r),r]));assert(oldCases.size===369,'Invalid frozen cases');
    const seen=new Set(),records=[];let cells=0,summits=0;
    for(const entry of candidate.entries){
        const id=key(entry),old=oldCases.get(id);assert(old&&!seen.has(id),'Missing/duplicate case');seen.add(id);
        assert(path.basename(entry.file)===entry.file,'Unsafe candidate path');
        const compressed=fs.readFileSync(path.join(directory,entry.file)),bytes=zlib.brotliDecompressSync(compressed,{maxOutputLength:entry.length+1});
        assert(sha(bytes)===entry.sha256.toUpperCase(),'Candidate SHA mismatch: '+id);
        const land=fs.readFileSync(path.join(baseline,old.landmass)),before=fs.readFileSync(path.join(baseline,old.payload));
        assert(sha(land)===old.landmassSha256.toUpperCase()&&sha(before)===old.sha256.toUpperCase(),'Frozen baseline identity mismatch');
        const frozenSummits=JSON.parse(fs.readFileSync(path.join(baseline,[entry.type,entry.size,entry.seed].join('-')+'.diagnostics.json'),'utf8')).Summits;
        assert(JSON.stringify(entry.summits)===JSON.stringify(frozenSummits),'Complete frozen summit metadata changed');
        const result=decode(bytes,entry,land,before);cells+=result.cells;summits+=result.summits;
        records.push({case:id,compressedBytes:compressed.length,compressedSha256:sha(compressed),sha256:sha(bytes),...result});
    }
    assert(cells===17835000&&summits===606,'Incomplete full-cell or summit coverage');
    fs.mkdirSync(destination,{recursive:true});fs.writeFileSync(path.join(destination,'records.json'),JSON.stringify({runtime:process.version,platform:process.platform,architecture:process.arch,cells,summits,records},null,2));
    console.log('PASS coastal independent binary audit: 369 complete payloads, '+cells+' cells, '+summits+' selected summit heights; frozen Landmass, no rises and high cells preserved.');
}catch(error){console.error('FAIL coastal binary audit: '+error.stack);process.exitCode=1;}
