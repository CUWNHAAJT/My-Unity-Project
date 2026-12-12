using UnityEngine;
using Vuforia;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif
namespace Lab26110 {
public sealed class TargetStatusRelay : MonoBehaviour {
    public VuforiaBehaviour engine;
    public ImageTargetBehaviour marker;
    public string Note{get;private set;}="";
    public bool Wanted{get;private set;}
    public System.Action<bool> Changed;
    bool subscribed,opening;
#if UNITY_ANDROID && !UNITY_EDITOR
    PermissionCallbacks callbacks;
#endif
    public void Open(){
        Wanted=true;Note="";
#if UNITY_ANDROID && !UNITY_EDITOR
        if(!Permission.HasUserAuthorizedPermission(Permission.Camera)){
            Note="Cần quyền camera để nhận diện thẻ.";
            callbacks=new PermissionCallbacks();
            callbacks.PermissionGranted+=_=>{ if(Wanted)StartEngine(); };
            callbacks.PermissionDenied+=_=>{Note="Hãy cấp quyền camera trong Cài đặt rồi thử lại.";};
            Permission.RequestUserPermission(Permission.Camera,callbacks);
            return;
        }
#endif
        StartEngine();
    }
    void StartEngine(){
        if(!Wanted)return;
        if(!subscribed){
            VuforiaApplication.Instance.OnVuforiaInitialized+=Ready;
            VuforiaApplication.Instance.OnVuforiaError+=Error;
            marker.OnTargetStatusChanged+=StatusChanged;
            subscribed=true;
        }
        Note="Đang khởi động camera…";
        engine.gameObject.SetActive(true);
        engine.enabled=true;
        marker.gameObject.SetActive(true);
        if(VuforiaApplication.Instance.IsInitialized){Note="";return;}
        if(!opening){opening=true; VuforiaApplication.Instance.Initialize();}
    }
    void Error(VuforiaEngineError e){ Note="Camera AR gặp lỗi. Hãy thử lại."; Debug.LogWarning(e.ToString());Changed?.Invoke(false); }
    void Ready(VuforiaInitError e){
        opening=false;
        Note=e==VuforiaInitError.NONE?"":"Chưa mở được AR. Kiểm tra camera và giấy phép.";
        if(e!=VuforiaInitError.NONE)Debug.LogWarning("Vuforia: "+e);
    }
    void StatusChanged(ObserverBehaviour obj,TargetStatus status){
        if(Wanted)Changed?.Invoke(status.Status==Status.TRACKED);
    }
    public void Close(){
        Wanted=false;
        if(marker.gameObject.activeSelf)marker.gameObject.SetActive(false);
        if(engine.gameObject.activeSelf){engine.enabled=false; engine.gameObject.SetActive(false);}
    }
    void OnDestroy(){
        if(!subscribed)return;
        if(marker)marker.OnTargetStatusChanged-=StatusChanged;
        if(VuforiaApplication.Instance!=null){
            VuforiaApplication.Instance.OnVuforiaInitialized-=Ready;
            VuforiaApplication.Instance.OnVuforiaError-=Error;
        }
    }
}
}
