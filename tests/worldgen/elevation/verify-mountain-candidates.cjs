// Independently checks the exact F1-plus-control matrix and every Elevation/Landmass CellId.
// Reads explicit little-endian contracts without loading production .NET readers or rewriting any fixture.
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto');
const types=['Pangea','Continents','Archipelagos'],sizes=['Small','Medium','Large'],counts=[20000,45000,80000];
const hash=b=>crypto.createHash('sha256').update(b).digest('hex').toUpperCase();
const check=(ok,message)=>{if(!ok)throw Error(message);};
const historical=['0','1','-1','2','42','12345','-42','2026','-9223372036854775808','9223372036854775807'];
const seeds=[...historical,...Array.from({length:30},(_,i)=>crypto.createHash('sha256').update('EVOLVE/WG-03-F1/new/'+String(i).padStart(2,'0')).digest().readBigInt64LE().toString()),'4'];
function manifest(m){
    check(m&&m.schema===1&&m.generationRevision===2&&m.algorithm==='exceptional-mountains-fix01'&&m.expectedWorlds===369&&m.historicalF1===90&&m.newF1===270&&m.upperCountControls===9,'Invalid complete manifest metadata');
    check(Array.isArray(m.entries)&&m.entries.length===369,'Missing exact 369-case matrix');
    const required=new Set(types.flatMap(t=>sizes.flatMap(s=>seeds.map(seed=>[t,s,seed].join('-')))));
    for(const row of m.entries){
        check(row&&typeof row==='object','Null manifest reference');const name=[row.type,row.size,row.seed].join('-');
        check(typeof row.seed==='string'&&/^(?:0|-?[1-9]\d*)$/.test(row.seed),'Seed must be a canonical exact string');
        check(required.delete(name),'Duplicate or unexpected matrix case');
        check(row.payload===name+'.elevation-candidate'&&row.landmass===name+'.landmass','Noncanonical or unsafe relative path');
        const n=counts[sizes.indexOf(row.size)];
        check(row.length===24+n&&row.landmassLength===16+4*n,'Invalid exact pair length');
        check(/^[0-9A-F]{64}$/.test(row.sha256)&&/^[0-9A-F]{64}$/.test(row.landmassSha256),'Invalid digest');
    }
    check(required.size===0,'Incomplete matrix coverage');
}
function pair(bytes,land,row){
    const size=sizes.indexOf(row.size),type=types.indexOf(row.type),n=counts[size];
    check(size>=0&&type>=0&&bytes.length===24+n&&land.length===16+4*n,'Invalid pair size');
    check([0x56454c45,1,2,size,n,type].every((v,i)=>bytes.readUInt32LE(i*4)===v),'Invalid Elevation header');
    check([0x4c4d4153,1,size,n].every((v,i)=>land.readInt32LE(i*4)===v),'Invalid Landmass header');
    check(hash(bytes)===row.sha256&&hash(land)===row.landmassSha256,'Digest mismatch');
    for(let cell=0;cell<n;cell++){
        const id=land.readInt32LE(16+4*cell),height=bytes[24+cell];
        check(id!==0&&Math.abs(id)<=n&&height<=99&&((id>0)===(height>0)),'CellId '+cell+' Landmass/Elevation identity/range mismatch');
    }
    return n;
}
function controls(){
    const entries=types.flatMap(type=>sizes.flatMap(size=>seeds.map(seed=>{const name=[type,size,seed].join('-'),n=counts[sizes.indexOf(size)];return{type,size,seed,payload:name+'.elevation-candidate',length:24+n,sha256:'A'.repeat(64),landmass:name+'.landmass',landmassLength:16+4*n,landmassSha256:'B'.repeat(64)};})));
    const good={schema:1,generationRevision:2,algorithm:'exceptional-mountains-fix01',expectedWorlds:369,historicalF1:90,newF1:270,upperCountControls:9,entries};manifest(good);let negative=0;
    const reject=f=>{let rejected=false;try{f();}catch{rejected=true;}check(rejected,'Negative audit control accepted');negative++;};
    for(const mutate of [m=>m.entries.pop(),m=>m.entries[1]=m.entries[0],m=>m.entries[0]=null,m=>m.entries[0].payload='../bad',m=>m.entries[0].sha256='',m=>m.entries[0].length++,m=>m.expectedWorlds=360,m=>m.entries[0].seed='999',m=>m.algorithm='unknown']){
        const m=structuredClone(good);mutate(m);reject(()=>manifest(m));
    }
    const bytes=Buffer.alloc(20024),land=Buffer.alloc(80016);[0x56454c45,1,2,0,20000,0].forEach((x,i)=>bytes.writeUInt32LE(x,4*i));[0x4c4d4153,1,0,20000].forEach((x,i)=>land.writeInt32LE(x,4*i));
    for(let i=0;i<20000;i++)land.writeInt32LE(i===0?1:-1,16+4*i);bytes[24]=90;
    const row={type:'Pangea',size:'Small',sha256:hash(bytes),landmassSha256:hash(land)};pair(bytes,land,row);
    for(const mutate of [b=>b.writeUInt32LE(1,8),b=>b[24]=100,b=>{b[24]=0;b[25]=90;},b=>b[25]=1]){
        const b=Buffer.from(bytes);mutate(b);reject(()=>pair(b,land,{...row,sha256:hash(b)}));
    }
    reject(()=>pair(bytes.subarray(1),land,row));reject(()=>pair(bytes,land,{...row,sha256:'0'.repeat(64)}));
    const bad=Buffer.from(land);bad.writeInt32LE(0,16);reject(()=>pair(bytes,bad,{...row,landmassSha256:hash(bad)}));
    return negative;
}
try{
    const negatives=controls();if(process.argv[2]==='--self-test'){console.log('PASS complete mountain manifest: '+negatives+' negative controls');process.exit(0);}
    const directory=process.argv[2];check(directory,'Use <matrix-directory> or --self-test');
    const m=JSON.parse(fs.readFileSync(path.join(directory,'manifest.json'),'utf8'));manifest(m);let cells=0;
    const listed=new Set(m.entries.flatMap(row=>[row.payload,row.landmass]));
    const actual=fs.readdirSync(directory).filter(name=>name.endsWith('.elevation-candidate')||name.endsWith('.landmass'));
    check(actual.length===listed.size&&actual.every(name=>listed.has(name)),'Unlisted or missing binary evidence');
    for(const row of m.entries)cells+=pair(fs.readFileSync(path.join(directory,row.payload)),fs.readFileSync(path.join(directory,row.landmass)),row);
    check(cells===17835000,'Unexpected cell total');console.log('PASS independent revision-2 FIX01 audit: '+JSON.stringify({worlds:m.entries.length,F1worlds:360,F1cells:17400000,cells,negativeControls:negatives,acceptance:'provisional'}));
}catch(error){console.error('FAIL complete mountain audit: '+error.stack);process.exitCode=1;}
