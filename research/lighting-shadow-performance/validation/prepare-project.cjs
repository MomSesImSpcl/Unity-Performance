// Creates only a new disposable project; original sources are copied after each checked increment.
const fs=require('node:fs'),path=require('node:path'),assert=require('node:assert/strict');
const root=process.argv[2];
assert(root&&path.isAbsolute(root),'Supply a new absolute disposable project path');
assert(!fs.existsSync(path.join(root,'Assets')),'Disposable project already exists');
for(const p of ['Assets/Editor','Assets/Probe','Packages','ProjectSettings'])fs.mkdirSync(path.join(root,p),{recursive:true});
const builtin='C:/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Data/Resources/PackageManager/BuiltInPackages';
const names=['com.unity.render-pipelines.universal','com.unity.modules.physics','com.unity.modules.imageconversion','com.unity.modules.screencapture','com.unity.modules.jsonserialize'];
const dependencies=Object.fromEntries(names.map(n=>[n,JSON.parse(fs.readFileSync(path.join(builtin,n,'package.json'))).version]));
fs.writeFileSync(path.join(root,'Packages/manifest.json'),JSON.stringify({dependencies},null,2));
fs.writeFileSync(path.join(root,'ProjectSettings/ProjectVersion.txt'),'m_EditorVersion: 6000.7.1f1\n');
for(const n of ['LightingProbeBootstrap.cs'])fs.copyFileSync(path.join(__dirname,n),path.join(root,'Assets/Editor',n));
console.log(root);
