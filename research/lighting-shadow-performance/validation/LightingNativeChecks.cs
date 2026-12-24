using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Explicit off-screen camera and scalar GPU checks, never accepted as Player performance timings.</summary>
public static class LightingNativeChecks
{
    /// <summary>Checks real shadow output and original HLSL scalar examples in a disposable Editor project.</summary>
    public static void Run()
    {
        RenderTexture target = null; Material material = null;
        try
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Probe/PipelineForwardPlus.asset");
            GraphicsSettings.defaultRenderPipeline=pipeline; QualitySettings.renderPipeline=pipeline;
            pipeline.shadowDistance=60; pipeline.shadowCascadeCount=1; pipeline.mainLightShadowmapResolution=2048;
            RenderSettings.ambientMode=AmbientMode.Flat; RenderSettings.ambientLight=Color.gray*0.1f; RenderSettings.skybox=null;
            material=new Material(Shader.Find("Universal Render Pipeline/Lit")); material.color=new Color(0.5f,0.5f,0.5f);
            var camera=new GameObject("CheckCamera").AddComponent<Camera>(); camera.transform.position=new Vector3(14,18,-22); camera.transform.LookAt(Vector3.zero);
            camera.farClipPlane=90; camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=Color.black;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing=false;
            var ground=GameObject.CreatePrimitive(PrimitiveType.Plane); ground.transform.localScale=Vector3.one*4; ground.GetComponent<Renderer>().sharedMaterial=material;
            for(int i=0;i<16;i++)
            {
                var box=GameObject.CreatePrimitive(PrimitiveType.Cube); box.transform.position=new Vector3((i%4-1.5f)*4,1,(i/4-1.5f)*4);
                box.transform.localScale=new Vector3(1,2,1); box.GetComponent<Renderer>().sharedMaterial=material;
            }
            var sun=new GameObject("Sun").AddComponent<Light>(); sun.type=LightType.Directional; sun.intensity=1;
            sun.transform.rotation=Quaternion.Euler(40,-35,0); RenderSettings.sun=sun;
            target=new RenderTexture(512,512,24,RenderTextureFormat.ARGBHalf); target.Create(); Directory.CreateDirectory("Evidence/native");
            sun.shadows=LightShadows.None; Color[] baseline=Capture(camera,target,"main-none");
            sun.shadows=LightShadows.Hard; Color[] hard=Capture(camera,target,"main-hard-c1");
            CheckDifference(baseline,hard,"Main hard shadow");
            pipeline.shadowCascadeCount=4; Capture(camera,target,"main-hard-c4");
            sun.shadows=LightShadows.Soft; sun.GetUniversalAdditionalLightData().softShadowQuality=SoftShadowQuality.High;
            Capture(camera,target,"main-soft-high");
            sun.shadows=LightShadows.None; sun.intensity=0;
            var local=new GameObject("Local").AddComponent<Light>(); local.type=LightType.Point; local.range=22; local.intensity=20; local.transform.position=new Vector3(0,7,0);
            local.shadows=LightShadows.None; Color[] pointNone=Capture(camera,target,"point-none");
            local.shadows=LightShadows.Hard; CheckDifference(pointNone,Capture(camera,target,"point-hard"),"Point hard shadow");
            local.type=LightType.Spot; local.spotAngle=100; local.transform.rotation=Quaternion.Euler(90,0,0);
            local.shadows=LightShadows.None; Color[] spotNone=Capture(camera,target,"spot-none");
            local.shadows=LightShadows.Hard; CheckDifference(spotNone,Capture(camera,target,"spot-hard"),"Spot hard shadow");
            CheckScalar();
            File.WriteAllText("Evidence/native/result.txt","Unity="+Application.unityVersion+"\nURP=17.7.0\nGPU="+SystemInfo.graphicsDeviceName+"\nAPI="+SystemInfo.graphicsDeviceType+"\nMain/point/spot neutral-vs-hard pixel differences passed; 8 captures\n8 scalar PCSS/variance/guard results passed\nNo frame-time or production filter acceptance");
            Debug.Log("LIGHTING_NATIVE_PASSED"); EditorApplication.Exit(0);
        }
        catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        finally { RenderTexture.active=null; if(target!=null){target.Release();UnityEngine.Object.DestroyImmediate(target);} if(material!=null)UnityEngine.Object.DestroyImmediate(material); }
    }

    /// <summary>Renders the actual URP camera to <paramref name="target"/> and saves its pixels without image editing.</summary>
    private static Color[] Capture(Camera camera,RenderTexture target,string name)
    {
        RenderPipeline.SubmitRenderRequest(camera,new RenderPipeline.StandardRequest { destination=target });
        RenderTexture.active=target; var image=new Texture2D(512,512,TextureFormat.RGBAFloat,false,true);
        try { image.ReadPixels(new Rect(0,0,512,512),0,0); image.Apply(); File.WriteAllBytes("Evidence/native/"+name+".png",image.EncodeToPNG()); return image.GetPixels(); }
        finally { RenderTexture.active=null; UnityEngine.Object.DestroyImmediate(image); }
    }

    /// <summary>Rejects absent/unchanged shadow output; this checks change, not complete artistic correctness.</summary>
    private static void CheckDifference(Color[] baseline,Color[] shadow,string label)
    {
        int darker=0; double energy=0;
        for(int i=0;i<baseline.Length;i++) { float delta=baseline[i].grayscale-shadow[i].grayscale; if(delta>0.005f)darker++; energy+=baseline[i].grayscale; }
        if(darker<100||energy<100)throw new InvalidOperationException(label+" failed: darker="+darker+" energy="+energy);
        File.AppendAllText("Evidence/native/pixels.txt",label+" darkerPixels="+darker+" baselineEnergy="+energy+"\n");
    }

    /// <summary>Executes original scalar HLSL and compares every GPU result with an analytic value.</summary>
    private static void CheckScalar()
    {
        var shader=AssetDatabase.LoadAssetAtPath<ComputeShader>("Assets/Probe/LightingScalar.compute");
        using(var buffer=new ComputeBuffer(8,sizeof(float)))
        {
            int kernel=shader.FindKernel("Check"); shader.SetBuffer(kernel,"Results",buffer); shader.Dispatch(kernel,1,1,1);
            var values=new float[8]; buffer.GetData(values); float[] expected={0.5f,0,0,0,1,0.05f/0.1125f,1e-5f/0.06251f,1};
            for(int i=0;i<8;i++)if(float.IsNaN(values[i])||Mathf.Abs(values[i]-expected[i])>1e-4f)throw new InvalidOperationException("Scalar "+i+" got "+values[i]);
            File.WriteAllText("Evidence/native/scalars.txt",string.Join(",",values));
        }
    }
}
