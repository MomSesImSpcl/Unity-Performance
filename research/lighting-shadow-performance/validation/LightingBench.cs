using System;
using System.Globalization;
using System.IO;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Finite player-only lighting comparisons; configuration and output happen outside measured frames.</summary>
public sealed class LightingBench : MonoBehaviour
{
    /// <summary>Version-matched pipeline assets retained in the player.</summary>
    [SerializeField, Tooltip("Forward, Deferred, Forward+, Deferred+ assets.")]
    private UniversalRenderPipelineAsset[] _pipelines;
    /// <summary>Referenced Lit material keeps its shader in the player.</summary>
    [SerializeField, Tooltip("Original probe's URP Lit material.")]
    private Material _material;
    /// <summary>Frames discarded after every state change.</summary>
    private const int WarmupFrames = 120;
    /// <summary>Unique timing records retained per case and repeat.</summary>
    private const int Samples = 240;
    /// <summary>Maximum runtime lights in this finite fixture.</summary>
    private const int LightLimit = 64;
    /// <summary>Maximum visible caster objects in this finite fixture.</summary>
    private const int CasterLimit = 256;
    /// <summary>One configuration, with units in the settings and stable ID in reports.</summary>
    private readonly struct Case
    {
        /// <summary>Stable name, including path/count/distribution or shadow setting.</summary>
        internal readonly string Name;
        /// <summary>Index into <see cref="_pipelines"/>.</summary>
        internal readonly int Path;
        /// <summary>Number of enabled local lights.</summary>
        internal readonly int Lights;
        /// <summary>Whether local light ranges cover most of the scene.</summary>
        internal readonly bool Overlap;
        /// <summary>Local-light shape.</summary>
        internal readonly LightType Type;
        /// <summary>Disabled, hard or soft shadow filtering.</summary>
        internal readonly LightShadows Shadows;
        /// <summary>URP per-light soft quality.</summary>
        internal readonly SoftShadowQuality Quality;
        /// <summary>Whether the directional main light casts shadows.</summary>
        internal readonly bool MainShadows;
        /// <summary>Number of main-light cascades.</summary>
        internal readonly int Cascades;
        /// <summary>Main-light atlas edge in pixels.</summary>
        internal readonly int Resolution;
        /// <summary>Whether visible boxes cast shadows.</summary>
        internal readonly bool Cast;
        /// <summary>Defines one controlled configuration.</summary>
        internal Case(string name, int path, int lights, bool overlap = false, LightType type = LightType.Point,
            LightShadows shadows = LightShadows.None, SoftShadowQuality quality = SoftShadowQuality.Low,
            bool mainShadows = false, int cascades = 2, int resolution = 2048, bool cast = true)
        { Name=name; Path=path; Lights=lights; Overlap=overlap; Type=type; Shadows=shadows; Quality=quality; MainShadows=mainShadows; Cascades=cascades; Resolution=resolution; Cast=cast; }
    }
    /// <summary>Finite configurations created before timing starts.</summary>
    private Case[] _cases;
    /// <summary>Fixed light pool; no spawn/despawn in measured frames.</summary>
    private readonly Light[] _lights = new Light[LightLimit];
    /// <summary>Cached URP settings for <see cref="_lights"/>.</summary>
    private readonly UniversalAdditionalLightData[] _lightData = new UniversalAdditionalLightData[LightLimit];
    /// <summary>Visible, fixed shadow casters.</summary>
    private readonly MeshRenderer[] _casters = new MeshRenderer[CasterLimit];
    /// <summary>One reusable engine timing slot.</summary>
    private readonly FrameTiming[] _timing = new FrameTiming[1];
    /// <summary>Preallocated CPU-main, render-thread and GPU samples.</summary>
    private readonly double[][] _values = { new double[Samples], new double[Samples], new double[Samples] };
    /// <summary>Fixed directional source.</summary>
    private Light _sun;
    /// <summary>Rendering counters for the whole frame, not shadow-only passes.</summary>
    private ProfilerRecorder _draws, _triangles;
    /// <summary>Attaches the engine frame counters so their backing timing values are recorded.</summary>
    private ProfilerRecorder _cpuMain, _cpuRender, _gpu;
    /// <summary>Number of observed unique records in this block.</summary>
    private int _count;
    /// <summary>Discard/timeout frame count since the last change.</summary>
    private int _frames;
    /// <summary>Case ordinal over two repeats in opposite order.</summary>
    private int _ordinal;
    /// <summary>Frames held after screenshot requests, before the next configuration.</summary>
    private int _pendingFrames;
    /// <summary>Last engine record timestamp, used to reject duplicate timings.</summary>
    private ulong _lastTimestamp;
    /// <summary>Accumulated whole-frame counters.</summary>
    private long _drawSum, _triangleSum;
    /// <summary>Output directory is set once.</summary>
    private string _output;

    /// <summary>Constructs the bounded scene and report before any timed block.</summary>
    private void Start()
    {
        Application.runInBackground = true; Application.targetFrameRate = -1; QualitySettings.vSyncCount = 0;
        _output = Path.GetFullPath("Evidence"); Directory.CreateDirectory(_output);
        RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = Color.gray * 0.1f;
        RenderSettings.skybox = null; RenderSettings.fog = false;
        var camera = new GameObject("FixedCamera").AddComponent<Camera>();
        camera.transform.position = new Vector3(27,24,-31); camera.transform.LookAt(new Vector3(0,0,0));
        camera.farClipPlane = 100; camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(0.06f,0.07f,0.09f);
        camera.allowMSAA = false; camera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
        _sun = new GameObject("Main").AddComponent<Light>(); _sun.type = LightType.Directional;
        _sun.intensity = 0.65f; _sun.transform.rotation = Quaternion.Euler(48,-35,0); RenderSettings.sun = _sun;
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane); ground.transform.localScale = Vector3.one * 5;
        ground.GetComponent<Renderer>().sharedMaterial = _material;
        for (int i=0;i<CasterLimit;i++)
        {
            var box=GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.transform.position=new Vector3((i%16-7.5f)*2.5f,0.75f,(i/16-7.5f)*2.5f);
            box.transform.localScale=new Vector3(0.8f,1.5f,0.8f); _casters[i]=box.GetComponent<MeshRenderer>(); _casters[i].sharedMaterial=_material;
        }
        for (int i=0;i<LightLimit;i++)
        { _lights[i]=new GameObject("Local"+i).AddComponent<Light>(); _lightData[i]=_lights[i].GetUniversalAdditionalLightData(); }
        _cases=CreateCases();
        _draws=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count");
        _triangles=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Triangles Count");
        _cpuMain=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"CPU Main Thread Frame Time");
        _cpuRender=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"CPU Render Thread Frame Time");
        _gpu=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"GPU Frame Time");
        File.WriteAllText(Path.Combine(_output,"environment.txt"),"Unity="+Application.unityVersion+"\nURP=17.7.0\nBackend=CoreCLR Development\nGPU="+SystemInfo.graphicsDeviceName+"\nCPU="+SystemInfo.processorType+"\nAPI="+SystemInfo.graphicsDeviceType+"\nResolution="+Screen.width+"x"+Screen.height+"\nColor=Linear\nMSAA=1\nVSync=0\nWarmup="+WarmupFrames+"\nSamples="+Samples+"\nCasters="+CasterLimit+"\nDrawCounter="+_draws.Valid+"\nTriangleCounter="+_triangles.Valid);
        File.WriteAllText(Path.Combine(_output,"blocks.csv"),"case,repeat,samples,cpuMainMedianMs,cpuMainP95Ms,cpuRenderMedianMs,cpuRenderP95Ms,gpuMedianMs,gpuP95Ms,frameDrawsMean,frameTrianglesMean\n");
        Configure();
    }

    /// <summary>O(1) per frame, bounded by one timing record; 0 B managed allocation in timed frames.<br/>
    /// Report serialization and sorting occur only at block boundaries.</summary>
    private void Update()
    {
        if (_pendingFrames > 0)
        {
            if (--_pendingFrames == 0)
            {
                if (_ordinal == _cases.Length * 2) { Debug.Log("LIGHTING_COMPLETE blocks="+_ordinal); Application.Quit(0); }
                else Configure();
            }
            return;
        }
        FrameTimingManager.CaptureFrameTimings(); _frames++;
        if (_ordinal==0 && _frames==60)
        {
            uint available=FrameTimingManager.GetLatestTimings(1,_timing);
            Debug.Log("LIGHTING_TIMING_DIAGNOSTIC latest="+available+" stamp="+_timing[0].frameStartTimestamp+" cpu="+_timing[0].cpuMainThreadFrameTime+" render="+_timing[0].cpuRenderThreadFrameTime+" gpu="+_timing[0].gpuFrameTime+" counters="+_cpuMain.Valid+","+_cpuRender.Valid+","+_gpu.Valid+" valuesNs="+_cpuMain.LastValue+","+_cpuRender.LastValue+","+_gpu.LastValue);
            ScreenCapture.CaptureScreenshot(Path.Combine(_output,"diagnostic.png"));
        }
        if (_frames <= WarmupFrames) return;
        if (_frames > WarmupFrames + Samples * 20) { Debug.LogError("LIGHTING_TIMING_TIMEOUT"); Application.Quit(2); return; }
        if (FrameTimingManager.GetLatestTimings(1,_timing)==0) return;
        FrameTiming value=_timing[0];
        if (value.frameStartTimestamp==_lastTimestamp || value.gpuFrameTime<=0 || value.cpuMainThreadFrameTime<=0) return;
        _lastTimestamp=value.frameStartTimestamp;
        _values[0][_count]=value.cpuMainThreadFrameTime; _values[1][_count]=value.cpuRenderThreadFrameTime; _values[2][_count]=value.gpuFrameTime;
        _drawSum+=_draws.LastValue; _triangleSum+=_triangles.LastValue; _count++;
        if (_count==Samples) FinishBlock();
    }

    /// <summary>Applies one case outside its measured interval.</summary>
    private void Configure()
    {
        int index=_ordinal<_cases.Length?_ordinal:2*_cases.Length-1-_ordinal; Case c=_cases[index];
        var pipeline=_pipelines[c.Path]; QualitySettings.renderPipeline=pipeline; GraphicsSettings.defaultRenderPipeline=pipeline;
        pipeline.shadowCascadeCount=c.Cascades; pipeline.mainLightShadowmapResolution=c.Resolution;
        _sun.shadows=c.MainShadows?LightShadows.Soft:LightShadows.None;
        _sun.GetUniversalAdditionalLightData().softShadowQuality=SoftShadowQuality.Low;
        for(int i=0;i<CasterLimit;i++) _casters[i].shadowCastingMode=c.Cast?ShadowCastingMode.On:ShadowCastingMode.Off;
        for(int i=0;i<LightLimit;i++)
        {
            Light light=_lights[i]; light.enabled=i<c.Lights; light.type=c.Type; light.intensity=c.Overlap?0.12f:2.5f;
            light.range=c.Overlap?48:7; light.spotAngle=90; light.shadows=c.Shadows;
            light.transform.position=new Vector3((i%8-3.5f)*5,4,(i/8-3.5f)*5);
            light.transform.rotation=Quaternion.Euler(90,0,0); _lightData[i].softShadowQuality=c.Quality;
        }
        _frames=0; _count=0; _drawSum=0; _triangleSum=0; _lastTimestamp=0;
        Debug.Log("LIGHTING_CASE "+_ordinal+" "+c.Name);
    }

    /// <summary>Writes raw distributions and summaries after timing, then starts the next block.</summary>
    private void FinishBlock()
    {
        int index=_ordinal<_cases.Length?_ordinal:2*_cases.Length-1-_ordinal; string id=_cases[index].Name;
        int repeat=_ordinal/_cases.Length; var culture=CultureInfo.InvariantCulture;
        string raw=Path.Combine(_output,id+"-"+repeat+".csv");
        using(var writer=new StreamWriter(raw))
        { writer.WriteLine("cpuMainMs,cpuRenderMs,gpuMs"); for(int i=0;i<Samples;i++) writer.WriteLine(_values[0][i].ToString("F6",culture)+","+_values[1][i].ToString("F6",culture)+","+_values[2][i].ToString("F6",culture)); }
        string line=id+","+repeat+","+Samples;
        for(int i=0;i<3;i++) { Array.Sort(_values[i]); line+=","+_values[i][Samples/2].ToString("F6",culture)+","+_values[i][(int)(Samples*0.95)].ToString("F6",culture); }
        line+=","+((double)_drawSum/Samples).ToString("F2",culture)+","+((double)_triangleSum/Samples).ToString("F2",culture)+"\n";
        File.AppendAllText(Path.Combine(_output,"blocks.csv"),line);
        if(repeat==0 && (id.Contains("dense") || id.Contains("hard") || id.Contains("cascade"))) ScreenCapture.CaptureScreenshot(Path.Combine(_output,id+".png"));
        _ordinal++;
        _pendingFrames = 5;
    }

    /// <summary>Constructs the finite matrix; Forward light caps can change image quality and are not equivalent-lighting wins.</summary>
    private static Case[] CreateCases()
    {
        var cases=new System.Collections.Generic.List<Case>(40);
        for(int path=0;path<4;path++)
        {
            cases.Add(new Case("path"+path+"-zero",path,0));
            cases.Add(new Case("path"+path+"-8-sparse",path,8));
            cases.Add(new Case("path"+path+"-64-sparse",path,64));
            cases.Add(new Case("path"+path+"-8-dense",path,8,true));
            cases.Add(new Case("path"+path+"-64-dense",path,64,true));
        }
        foreach(LightType type in new[]{LightType.Point,LightType.Spot})
        {
            string prefix=type.ToString().ToLowerInvariant();
            cases.Add(new Case(prefix+"-none",2,4,type:type));
            cases.Add(new Case(prefix+"-hard",2,4,type:type,shadows:LightShadows.Hard));
            for(int q=1;q<=3;q++) cases.Add(new Case(prefix+"-soft"+q,2,4,type:type,shadows:LightShadows.Soft,quality:(SoftShadowQuality)q));
        }
        foreach(int n in new[]{1,2,4}) cases.Add(new Case("main-cascade"+n,2,0,mainShadows:true,cascades:n));
        foreach(int n in new[]{512,1024,4096}) cases.Add(new Case("main-res"+n,2,0,mainShadows:true,resolution:n));
        cases.Add(new Case("point-casters-off",2,4,type:LightType.Point,shadows:LightShadows.Hard,cast:false));
        return cases.ToArray();
    }

    /// <summary>Releases only recorders owned by this fixture.</summary>
    private void OnDestroy() { _draws.Dispose(); _triangles.Dispose(); _cpuMain.Dispose(); _cpuRender.Dispose(); _gpu.Dispose(); }
}
