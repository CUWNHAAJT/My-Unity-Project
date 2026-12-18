using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.InputSystem.UI;
using Vuforia;
using Lab26110;
using Object=UnityEngine.Object;

public static class LabBuilder {
    public const string Scene="Assets/Scenes/LabProcedure.unity";
    const string Data="Assets/Lab/StepContent.asset";
    static void Require(bool ok,string msg){if(!ok)throw new BuildFailedException(msg);}
    [MenuItem("Lab 26110/Configure project")]
    public static void Setup(){
        // Keep scene and prefab references intact when importing a fresh checkout.
        const ImportAssetOptions force=ImportAssetOptions.ForceUpdate|ImportAssetOptions.ForceSynchronousImport;
        foreach(string name in new[]{"LabManager","TargetStatusRelay","StepContent","HUDController","Apparatus"}){
            string path="Assets/Lab/"+name+".cs";
            var script=AssetDatabase.LoadAssetAtPath<MonoScript>(path);
            if(!script || script.GetClass()==null)AssetDatabase.ImportAsset(path,force);
            script=AssetDatabase.LoadAssetAtPath<MonoScript>(path);
            Require(script && script.GetClass()!=null, "Missing Unity type: "+path);
            Require(AssetDatabase.AssetPathToGUID(path).Length==32,"Missing script GUID: "+path);
        }
        if(File.Exists(Data))AssetDatabase.ImportAsset(Data,force);
        if(Directory.Exists("Assets/Lab/Prefabs"))
        foreach(string path in Directory.GetFiles("Assets/Lab/Prefabs","*.prefab"))
            AssetDatabase.ImportAsset(path.Replace('\\','/'),force);
        var content=AssetDatabase.LoadAssetAtPath<StepContent>(Data);
        Require(content || !File.Exists(Data),"Cannot read lab content");
        if(!content){content=ScriptableObject.CreateInstance<StepContent>();AssetDatabase.CreateAsset(content,Data);}
        if(!File.Exists(Scene)){
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
            var ar=GameObject.Find("ARCamera");var target=GameObject.Find("ImageTarget");
            var input=GameObject.Find("EventSystem");
            Require(ar&&target&&input&&input.GetComponent<InputSystemUIInputModule>(),"AR scene missing components");
            foreach(var o in scene.GetRootGameObjects())
                if(o!=ar&&o!=target&&o!=input&&o.name!="Directional Light")Object.DestroyImmediate(o);
            foreach(var x in ar.GetComponents<MonoBehaviour>())if(x&&x.GetType().Name=="DefaultInitializationErrorHandler")Object.DestroyImmediate(x);
            foreach(var x in target.GetComponents<MonoBehaviour>())if(x&&x.GetType().Name!="ImageTargetPreview"&&!(x is ImageTargetBehaviour))Object.DestroyImmediate(x);
            for(int k=target.transform.childCount-1;k>=0;k--){
                var go=target.transform.GetChild(k).gameObject;
                if(PrefabUtility.IsAnyPrefabInstanceRoot(go))PrefabUtility.UnpackPrefabInstance(go,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
                Object.DestroyImmediate(go);
            }
            target.transform.localScale=Vector3.one;target.SetActive(false);
            ar.GetComponent<Camera>().nearClipPlane=.012f;ar.SetActive(false);
            var host=new GameObject("Lab Procedure Guide");
            var m=host.AddComponent<LabManager>();var relay=host.AddComponent<TargetStatusRelay>();
            m.content=content;m.relay=relay;relay.marker=target.GetComponent<ImageTargetBehaviour>();relay.engine=ar.GetComponent<VuforiaBehaviour>();
            m.liquid=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Shader/LiquidWobble.shader");
            m.targetImage=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Lab/Resources/Art/target.jpg");
            var preview=new GameObject("Bàn 3D").AddComponent<Camera>();preview.clearFlags=CameraClearFlags.SolidColor;
            preview.backgroundColor=new Color(.128f,.229f,.302f);preview.nearClipPlane=.01f;preview.farClipPlane=5;
            preview.allowHDR=false;preview.orthographic=true;preview.transform.position=new Vector3(0,.19f,-.36f);m.preview=preview;
            preview.gameObject.AddComponent<AudioListener>();
            m.prefabs=new GameObject[4];
            if(!AssetDatabase.IsValidFolder("Assets/Lab/Prefabs"))AssetDatabase.CreateFolder("Assets/Lab","Prefabs");
            var names=new[]{"ReactionFlask","LimeBeaker","DeliveryTube","LabHUD"};
            for(int i=0;i<4;i++){
                GameObject g;
                if(i==3)g=new GameObject(names[i],typeof(RectTransform),typeof(Canvas),typeof(GraphicRaycaster),typeof(HUDController));
                else {
                    g=new GameObject(names[i],typeof(Apparatus));
                    g.GetComponent<Apparatus>().offset=LabGeometry.P(i==0?-46:i==1?46:0,0);
                }
                m.prefabs[i]=PrefabUtility.SaveAsPrefabAsset(g,"Assets/Lab/Prefabs/"+names[i]+".prefab");
                Object.DestroyImmediate(g);
            }
            Require(m.liquid&&m.targetImage&&relay.marker&&relay.engine&&m.prefabs.All(x=>x),"Missing lab references");
            Require(EditorSceneManager.SaveScene(scene,Scene),"Scene save failed");
        }
        if(EditorSceneManager.GetActiveScene().path!=Scene)EditorSceneManager.OpenScene(Scene);
        var lab=Object.FindAnyObjectByType<LabManager>();
        Require(lab && lab.content && lab.relay && lab.relay.marker && lab.targetImage && lab.preview && lab.liquid &&
                lab.prefabs.All(x=>x) && lab.prefabs[3].GetComponent<HUDController>() &&
                lab.prefabs.Take(3).All(x=>x.GetComponent<Apparatus>()),"Broken scene or prefab link");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Scene,true)};
        PlayerSettings.companyName="Lab26110";PlayerSettings.productName="CO2 Studio";
        PlayerSettings.bundleVersion="3.0.0"; PlayerSettings.Android.bundleVersionCode=3;
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"vn.lab26110.co2.studio");
        PlayerSettings.Android.minSdkVersion=(AndroidSdkVersions)29;PlayerSettings.Android.targetSdkVersion=(AndroidSdkVersions)36;
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android,ManagedStrippingLevel.Low);
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android,false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{GraphicsDeviceType.OpenGLES3});
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
        PlayerSettings.defaultScreenWidth=1280; PlayerSettings.defaultScreenHeight=760;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.resizableWindow=true;
        PlayerSettings.runInBackground=false;
        var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Lab/Resources/Art/s_logo.png");
        if(icon)PlayerSettings.SetIcons(NamedBuildTarget.Unknown,new[]{icon},IconKind.Any);
        var iTarget=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Lab/Resources/Art/target.jpg");
        Require(iTarget&&iTarget.width>256,"Missing AR marker");
        AssetDatabase.SaveAssets();
        Debug.Log("[LabTest] Scene setup complete, checks passed "+LabChecks.Run(content));
    }
    [MenuItem("Lab 26110/Build Android")]
    public static void Android(){Setup();Build(BuildTarget.Android,"Builds/CO2Studio.apk");}
    [MenuItem("Lab 26110/Build Windows")]
    public static void Windows(){Setup();Build(BuildTarget.StandaloneWindows64,"Builds/Windows/CO2Studio.exe");}
    static void Build(BuildTarget target,string path){
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        EditorUserBuildSettings.buildAppBundle=false;
        var opt=new BuildPlayerOptions{target=target,scenes=new[]{Scene},locationPathName=path,options=BuildOptions.CompressWithLz4};
        var rep=BuildPipeline.BuildPlayer(opt);
        Debug.Log("[LabTest] "+target+" "+rep.summary.result+" errors "+rep.summary.totalErrors);
        Require(rep.summary.result==BuildResult.Succeeded,"Player failed");
    }
}
