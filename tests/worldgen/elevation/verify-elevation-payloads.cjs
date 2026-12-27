// Audits the complete F1 Elevation archive with Node/libbrotli and explicit LE decoding, without Engine/.NET readers.
// Never regenerates references; every interval/header/payload digest must match the accepted v0.0.87 manifest.
const fs = require('node:fs'), path = require('node:path'), crypto = require('node:crypto'), zlib = require('node:zlib'), os = require('node:os');
const fixtures = path.resolve(process.argv[2] || 'tests/worldgen/elevation');
const destination = path.resolve(process.argv[3] || 'output/elevation-f2/binary-audit');
const sha = bytes => crypto.createHash('sha256').update(bytes).digest('hex');
function requireValid(ok, reason) { if (!ok) throw Error(reason); }
function validate(bytes, rows) {
    let offset = 0, keys = new Set(), cells = 0, land = 0;
    const seeds = new Set(['0','1','-1','2','42','12345','-42','2026','-9223372036854775808','9223372036854775807']);
    for (const r of rows) {
        const [type, size, seed, start, length, revision, digest, ...upstream] = r;
        const typeId = ['Pangea','Continents','Archipelagos'].indexOf(type), sizeId = ['Small','Medium','Large'].indexOf(size);
        requireValid(typeId >= 0 && sizeId >= 0 && seeds.has(seed), 'Invalid request identity');
        requireValid(!keys.has([type,size,seed].join(',')), 'Duplicate request'); keys.add([type,size,seed].join(','));
        const n = [20000,45000,80000][sizeId];
        requireValid(Number(start) === offset && Number(length) === 24+n && revision === '1', 'Invalid interval/length/revision');
        const payload = bytes.subarray(offset, offset+Number(length));
        requireValid(payload.length === Number(length) && sha(payload).toUpperCase() === digest, 'Payload digest/length mismatch');
        const expected = [0x56454c45,1,1,sizeId,n,typeId];
        for (let word=0;word<6;word++) requireValid(payload.readUInt32LE(word*4) === expected[word], 'Invalid binary header');
        requireValid(upstream.length === 3 && upstream.every(x => /^[0-9A-F]{64}$/.test(x)), 'Missing prerequisite hashes');
        for (const h of payload.subarray(24)) { requireValid(h<=99,'Invalid height'); land += h!==0 ? 1 : 0; }
        cells += n; offset += payload.length;
    }
    requireValid(rows.length === 90 && offset === bytes.length && offset === 4352160 && cells === 4350000, 'Incomplete/trailing archive');
    return {payloads:90,bytes:offset,cells,land};
}
try {
    requireValid(!fs.existsSync(destination),'Use a fresh audit directory'); fs.mkdirSync(destination,{recursive:true});
    const manifest = fs.readFileSync(path.join(fixtures,'f1-elevation-lock.csv'),'utf8').replace(/^\uFEFF/,'').trim().split(/\r?\n/);
    requireValid(manifest[0] === '# c9e7b31127e7957f973c9ab5ed0aa6cc3647e1dc','Wrong provenance');
    requireValid(manifest[1] === 'type,size,seed,offset,length,revision,sha256,grid,tectonics,landmass','Wrong manifest schema');
    const rows = manifest.slice(2).map(x=>x.split(','));
    const compressed = fs.readFileSync(path.join(fixtures,'f1-elevation-payloads.br'));
    requireValid(compressed.length === 707640 && sha(compressed) === 'ec485803e17cc40e7f075d750dd14a59fd4f72adbbac4754ca9f8a8ba7eb9253','Compressed archive changed');
    const bytes = zlib.brotliDecompressSync(compressed), result = validate(bytes,rows);
    // Negative controls use private copies and never touch the accepted fixture.
    let negatives=0;
    for(const mutate of [b=>b[0]^=1,b=>b.writeUInt32LE(2,4),b=>b[24]=100]) {
        const altered=Buffer.from(bytes); mutate(altered); const changedRows=rows.map(x=>x.slice()); changedRows[0][6]=sha(altered.subarray(0,Number(changedRows[0][4]))).toUpperCase(); try{validate(altered,changedRows);throw Error('Negative control accepted');}catch(e){if(e.message==='Negative control accepted')throw e;negatives++;}
    }
    const badRows=rows.map(x=>x.slice()); badRows[1][3]='0'; try{validate(bytes,badRows);throw Error('Overlap accepted');}catch(e){if(e.message==='Overlap accepted')throw e;negatives++;}
    fs.writeFileSync(path.join(destination,'audit.json'),JSON.stringify({...result,compressedBytes:compressed.length,compressedSha256:sha(compressed),logicalSha256:sha(bytes),negativeControls:negatives,node:process.version,brotli:process.versions.brotli,os:os.version(),arch:os.arch(),utc:new Date().toISOString(),independence:'Node/libbrotli, explicit header decoding, no productive reader or generator; developer execution is not independent Auditor acceptance.'},null,2));
    fs.writeFileSync(path.join(destination,'payloads.csv'),manifest.slice(1).join('\n')+'\n');
    console.log('PASS independent Elevation archive audit: '+JSON.stringify({...result,negativeControls:negatives}));
} catch(error) { console.error('FAIL independent Elevation audit: '+error.stack); process.exitCode=1; }
