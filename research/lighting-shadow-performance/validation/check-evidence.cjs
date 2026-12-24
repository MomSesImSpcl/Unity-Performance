// Finite published-data integrity and independent arithmetic checks; no Unity execution or new performance claims.
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),assert=require('node:assert/strict');
const root=path.resolve(__dirname,'..'),repo=path.resolve(root,'../..');
const read=p=>fs.readFileSync(p,'utf8'),json=p=>JSON.parse(read(path.join(root,p)));
const walk=p=>fs.readdirSync(p,{withFileTypes:true}).flatMap(e=>e.isDirectory()?walk(path.join(p,e.name)):[path.join(p,e.name)]);
const sources=json('sources.json'),coverage=json('coverage.json'),manifest=json('evidence/manifest.json');
assert.equal(sources.filter(s=>s.origin==='brief').length,82);
assert.equal(new Set(sources.map(s=>s.id)).size,sources.length);
assert.equal(coverage.length,224); assert.equal(new Set(coverage.map(c=>c.id)).size,224);
for(const c of coverage)for(const target of c.targets)assert(fs.existsSync(path.resolve(root,target)),c.id+' '+target);
for(const file of walk(root).filter(p=>p.endsWith('.md')))for(const m of read(file).matchAll(/\[[^\]]*\]\(([^)]+)\)/g)){
 const target=m[1].split('#')[0]; if(target&&!/^[a-z]+:\/\//i.test(target))assert(fs.existsSync(path.resolve(path.dirname(file),target)),file+' '+target);
}
for(const entry of manifest.files){
 const p=path.join(root,entry.path),raw=fs.readFileSync(p),bytes=entry.normalizedText?Buffer.from(raw.toString('utf8').replace(/\r\n/g,'\n')):raw;
 assert.equal(bytes.length,entry.bytesHashed,entry.path+' length');
 assert.equal(crypto.createHash('sha256').update(bytes).digest('hex'),entry.sha256,entry.path+' sha256');
}
assert.equal(fs.readdirSync(path.join(root,'evidence')).filter(f=>f.endsWith('.png')).length,8);
assert(read(path.join(root,'evidence/result.txt')).includes('8 scalar'));
assert(read(path.join(root,'evidence/timing-diagnostic.txt')).includes('No accepted lighting-performance samples.'));
const shader=read(path.join(root,'validation/LightingScalar.compute'));
const topic=read(path.join(repo,'knowledge/lighting/shadow-filtering-pcss.md'));
const scalar=/float PenumbraWidth\([\s\S]*?\n\}/;
assert.equal(topic.match(scalar)[0].replace(/\r/g,''),shader.match(scalar)[0].replace(/\r/g,''));
// Calculations are checked independently; they are not reported as resident-memory measurements.
assert.equal(2048*2048*2,8*1024*1024); assert.equal(2048*2048*4,16*1024*1024);
assert.equal(6*256*256*8*4/3,4*1024*1024); assert.equal(6*512*512*8*4/3,16*1024*1024);
const split=(i,c,n,f,l)=>l*n*Math.pow(f/n,i/c)+(1-l)*(n+(f-n)*i/c);
for(const l of [0,0.5,1]){let previous=1;for(let i=1;i<=4;i++){const value=split(i,4,1,100,l);assert(value>previous&&value<=100+1e-8);previous=value;}assert(Math.abs(previous-100)<1e-8);}
const penumbra=(r,b,w)=>w*Math.max(r-b,0)/Math.max(b,1e-5);
assert.equal(penumbra(4,2,0.5),0.5);assert.equal(penumbra(2,2,0.5),0);assert(Number.isFinite(penumbra(1,0,0.5)));
console.log(JSON.stringify({briefSources:82,coverageBullets:224,captures:8,checksummedFiles:manifest.files.length,originalHlslMatches:true,arithmeticChecks:true,acceptedPlayerTimingBlocks:0}));
