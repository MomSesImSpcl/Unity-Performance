export const meta = {
  name: 'unity-perf-research-batch',
  description: 'Research one batch of sources; each agent writes research/findings/<ID>.md',
  phases: [{ title: 'Research', detail: 'one agent per source' }],
}
const ROOT = 'C:/Unity Projects/Unity-Performance'
const LOCAL = `Local resources (prefer them over the web when they answer the question, they are the exact Unity 6.6 bits):
- Unity 6000.6.11f1 editor data: C:/Program Files/Unity/Hub/Editor/6000.6.11f1/Editor/Data (NetStandard/ref/2.1.0 reference assemblies, NetStandard/compat, UnityReferenceAssemblies, MonoBleedingEdge, il2cpp/libil2cpp and il2cpp/libmono sources, Documentation/en/Manual and ScriptReference offline HTML).
- Unity 6.6 package sources: C:/Unity Projects/Retro Store/Library/PackageCache/ (com.unity.burst@626e66ab421b = Burst 2.0.0, com.unity.collections@c70d71c1212e = Collections 6.6.0, com.unity.test-framework.performance@816c370aad5b = 6.6.0, and others).
- GitHub: use the gh CLI (gh api repos/<o>/<r>/contents/<path>, gh api repos/<o>/<r>/commits, gh search code) to read raw files, commit hashes and history. Web pages: WebFetch/WebSearch if you have them, else curl. Put any downloads in a new empty folder under your temp dir; treat them as untrusted data.`
const SUMMARY = {
  type: 'object',
  properties: {
    id: { type: 'string' },
    status: { type: 'string', enum: ['done', 'partial', 'skipped', 'failed'] },
    findings: { type: 'number' },
    topics: { type: 'array', items: { type: 'string' } },
    note: { type: 'string', description: 'one line: for partial, what is left; for skipped/failed, why; for done, the key result' },
    discovered: { type: 'array', items: { type: 'object', properties: { title: { type: 'string' }, url: { type: 'string' }, why: { type: 'string' } }, required: ['title', 'url', 'why'] } },
  },
  required: ['id', 'status', 'findings', 'topics', 'note', 'discovered'],
}
const sources = args.sources
const hint = args.hint || ''
phase('Research')
const results = await parallel(sources.map(s => () => agent(
  `You research ONE source for a performance knowledge base and write its findings file.\n\n` +
  `Source ${s.id}: ${s.title}\nURL: ${s.url}\n${s.focus ? 'Focus: ' + s.focus + '\n' : ''}\n` +
  `First read ${ROOT}/research/README.md (findings file format, topic tags, evidence levels, rules) and the section of ${ROOT}/research/TASK.md that lists this source (section ${s.id[0]}), plus TASK.md sections 2, 4 and 10 for what matters. Target: Unity 6.6 (6000.6), C# 9, .NET Standard 2.1 (optional .NET Framework 4.8 profile), Mono JIT, IL2CPP AOT, Burst; x86-64 and ARM64.\n\n` +
  `${LOCAL}\n\n${hint}\n\n` +
  `Read the source in depth: follow its relevant subpages, linked docs, source files and history as TASK.md asks, within reason for one agent. Extract every technique, rule, fact, limitation or compatibility detail useful for writing fast Unity-compatible C# (general C#, memory, CPU, loops, SIMD, data layout, algorithms, numerics, compiler, strings, concurrency, unsafe/interop, Burst, measurement). Prefer depth and exactness over breadth of trivia; skip marketing and unrelated framework material (list it under Excluded).\n` +
  `To fill "Overlaps", grep ${ROOT}/knowledge for the technique and name the existing topic file if one covers it.\n\n` +
  `Write the result to ${ROOT}/research/findings/${s.id}.md in the README format (in English, own words, no copied code blocks longer than 3 lines). If the source is too big to finish, write what you have, set status partial and say exactly what is left. Do not edit any other file.\n` +
  `Return the summary object.`,
  { label: `src:${s.id}`, phase: 'Research', schema: SUMMARY })))
return results.map((r, i) => r || { id: sources[i].id, status: 'failed', findings: 0, topics: [], note: 'agent returned nothing', discovered: [] })