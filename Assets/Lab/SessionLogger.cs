using System;
using System.IO;
using System.Text;
using System.Globalization;
using UnityEngine;

namespace Lab26110 {
public sealed class SessionLogger {
    public string Id {get; private set;}
    public string PathName {get; private set;}
    public bool Failed {get; private set;}
    readonly string mode;
    public static string Folder => Path.Combine(Application.persistentDataPath,"Lab26110");
    public SessionLogger(LabMode m,bool ar,string folder=null){
        mode=m+"-"+(ar?"AR":"3D");
        Id=DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff")+"_"+Guid.NewGuid().ToString("N").Substring(0,4);
        string dir=folder??Folder;
        PathName=Path.Combine(dir,Id+".csv");
        try{
            Directory.CreateDirectory(dir);
            File.WriteAllText(PathName,"session,utc,mode,event,step,detail,active_s,step_s,mistakes,wrong_checks,escaped,absorbed\r\n",new UTF8Encoding(true));
        }catch(Exception ex){Fail(ex);}
    }
    void Fail(Exception ex){ Failed=true;Debug.LogWarning("CSV: "+ex.Message); }
    public void Write(LabRun s,string evt,string detail=""){
        if(Failed)return;
        try{
            string data=string.Format(CultureInfo.InvariantCulture,
                "{0},{1:O},{2},{3},{4},\"{5}\",{6:F3},{7:F3},{8},{9},{10:F3},{11:F3}\r\n",
                Id,DateTime.UtcNow,mode,evt,s.Step,detail.Replace("\"","\"\""),s.Seconds,s.Seconds-s.StepStart,s.Errors,s.WrongChecks,s.V.gas.escaped,s.V.gas.absorbed);
            File.AppendAllText(PathName,data);
        }catch(Exception ex){Fail(ex);}
    }
    public static bool Export(string file){
        if(!File.Exists(file))return false;
#if UNITY_ANDROID && !UNITY_EDITOR
        try {
            using(var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using(var activity = unity.GetStatic<AndroidJavaObject>("currentActivity"))
            using(var resolver = activity.Call<AndroidJavaObject>("getContentResolver"))
            using(var values = new AndroidJavaObject("android.content.ContentValues"))
            using(var downloads = new AndroidJavaClass("android.provider.MediaStore$Downloads"))
            using(var collection = downloads.GetStatic<AndroidJavaObject>("EXTERNAL_CONTENT_URI")){
                values.Call("put","_display_name","Lab_"+Path.GetFileName(file));
                values.Call("put","mime_type","text/csv");
                values.Call("put","relative_path","Download/Lab26110");
                using(var uri=resolver.Call<AndroidJavaObject>("insert",collection,values)){
                    if(uri==null)return false;
                    using(var output=resolver.Call<AndroidJavaObject>("openOutputStream",uri)){
                        try{ output.Call("write",(object)Array.ConvertAll(File.ReadAllBytes(file),b=>unchecked((sbyte)b))); }
                        finally{output.Call("close");}
                    }
                }
            }
            return true;
        }catch(Exception ex){Debug.LogWarning(ex.Message);return false;}
#else
        Application.OpenURL(new Uri(Path.GetDirectoryName(file)+Path.DirectorySeparatorChar).AbsoluteUri);
        return true;
#endif
    }
}
}
