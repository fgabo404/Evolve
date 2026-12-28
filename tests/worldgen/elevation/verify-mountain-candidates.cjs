// Independently audits provisional revision-2 candidates without loading the production reader or .NET.
// Keeps the accepted revision-1 Brotli fixture/auditor separate; this tool never writes references.
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto');
const types=['Pangea','Continents','Archipelagos'],sizes=['Small','Medium','Large'],counts=[20000,45000,80000];
const hash=b=>crypto.createHash('sha256').update(b).digest('hex').toUpperCase();
function requireValid(ok,message){if(!ok)throw Error(message);}
function verify(bytes,row){
    const type=types.indexOf(row.type),size=sizes.indexOf(row.size),n=counts[size];
    requireValid(type>=0&&size>=0&&/^(?:0|-?[1-9]\d*)$/.test(row.seed),'Invalid canonical case metadata');
    const seed=BigInt(row.seed);requireValid(seed>=-(1n<<63n)&&seed<(1n<<63n),'Seed outside signed 64-bit range');
    requireValid(bytes.length===24+n,'Invalid exact payload length');
    const header=Array.from({length:6},(_,i)=>bytes.readUInt32LE(4*i));
    requireValid(header.every((v,i)=>v===[0x56454c45,1,2,size,n,type][i]),'Invalid header/schema/revision/metadata');
    let land=0;for(let cell=0;cell<n;cell++){const height=bytes[24+cell];requireValid(height<=99,'Height outside 0-99');if(height)land++;}
    requireValid(/^\d+$/.test(row.land)&&Number(row.land)===land,'Land count differs from real-world manifest');
    requireValid(/^[0-9A-F]{64}$/.test(row.new_sha256)&&hash(bytes)===row.new_sha256,'Candidate SHA-256 differs');
    return{bytes:bytes.length,cells:n,land};
}
function controls(){
    const bytes=Buffer.alloc(20024);[0x56454c45,1,2,0,20000,0].forEach((x,i)=>bytes.writeUInt32LE(x,4*i));bytes[24]=50;
    const row={type:'Pangea',size:'Small',seed:'0',land:'1',new_sha256:hash(bytes)};verify(bytes,row);let negative=0;
    for(const mutate of [b=>b.writeUInt32LE(2,4),b=>b.writeUInt32LE(1,8),b=>b.writeUInt32LE(45000,16),b=>b[24]=100]){
        const bad=Buffer.from(bytes);mutate(bad);let rejected=false;try{verify(bad,{...row,new_sha256:hash(bad)});}catch{rejected=true;}requireValid(rejected,'Malformed payload accepted');negative++;
    }
    for(const [b,r] of [[bytes.subarray(1),row],[bytes,{...row,land:'0'}],[bytes,{...row,new_sha256:'0'.repeat(64)}]]){
        let rejected=false;try{verify(b,r);}catch{rejected=true;}requireValid(rejected,'Malformed reference accepted');negative++;
    }
    return negative;
}
try{
    const negativeControls=controls();
    if(process.argv[2]==='--self-test'){console.log('PASS independent revision-2 candidate controls: '+negativeControls);process.exit(0);}
    const directory=process.argv[2];requireValid(directory,'Use <fresh-evaluation-directory> or --self-test');
    const lines=fs.readFileSync(path.join(directory,'worlds.csv'),'utf8').replace(/^\uFEFF/,'').trim().split(/\r?\n/),header=lines.shift().split(',');
    const seen=new Set();let bytes=0,cells=0;
    for(const line of lines){const values=line.split(',');requireValid(values.length===header.length,'Malformed world row');const row=Object.fromEntries(header.map((k,i)=>[k,values[i]]));
        requireValid(types.includes(row.type)&&sizes.includes(row.size)&&/^(?:0|-?[1-9]\d*)$/.test(row.seed),'Invalid path metadata');
        const name=[row.type,row.size,row.seed].join('-');requireValid(!seen.has(name),'Duplicate case');seen.add(name);
        const result=verify(fs.readFileSync(path.join(directory,name+'.elevation-candidate')),row);bytes+=result.bytes;cells+=result.cells;
    }
    requireValid(seen.size>0,'No candidate records');console.log('PASS independent provisional candidate audit: '+JSON.stringify({candidates:seen.size,bytes,cells,negativeControls,revision:2,acceptance:'pending owner/audit'}));
}catch(error){console.error('FAIL mountain candidate audit: '+error.stack);process.exitCode=1;}
