using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab26110
{
    public sealed class StudioView
    {
        readonly Camera camera;
        readonly Material plate;
        readonly GameObject background;
        readonly Texture2D room;
        float yaw, elevation, magnification, previousSpan;
        float desiredYaw, desiredElevation, desiredZoom;
        Vector2 lastPoint;
        bool orbiting,verticalFlip;

        public float Zoom => desiredZoom;
        public bool Pinching { get; private set; }
        public bool InCamera { get; private set; }

        public StudioView(Camera camera)
        {
            this.camera = camera;
            room = Resources.Load<Texture2D>("Art/Atelier");
            plate = new Material(Resources.Load<Shader>("StudioBackground"));
            background = GameObject.CreatePrimitive(PrimitiveType.Quad);
            background.name = "Studio environment";
            Object.Destroy(background.GetComponent<Collider>());
            background.transform.SetParent(camera.transform,false);
            background.transform.localPosition = Vector3.forward * .92f;
            var renderer = background.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = plate;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            Reset(true);
            ShowRoom();
        }

        public void Dispose()
        {
            if (background) Object.Destroy(background);
            if (plate) Object.Destroy(plate);
        }

        public void ShowRoom()
        {
            InCamera = false;
            plate.mainTexture = room;
            plate.SetFloat("_CameraFeed", 0);
            camera.gameObject.SetActive(true);
            Frame();
        }

        public void ShowCamera(Texture texture, bool inverted)
        {
            InCamera = true;
            verticalFlip = inverted;
            camera.gameObject.SetActive(true);
            camera.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
            camera.fieldOfView = 48f;
            plate.mainTexture = texture;
            plate.SetFloat("_CameraFeed",1);
            Frame();
        }

        public void Reset(bool immediate = false)
        {
            desiredYaw = -3f;
            desiredElevation = Screen.width<Screen.height*1.32f ? 30f : 16f;
            desiredZoom = 1;
            if (!immediate) return;
            yaw = desiredYaw;
            elevation = desiredElevation;
            magnification = desiredZoom;
        }

        public void ZoomBy(float factor)
        {
            desiredZoom = Mathf.Clamp(desiredZoom * factor,.70f,1.38f);
        }

        public void BeginDrag(Vector2 p)
        {
            lastPoint = p;
            orbiting = true;
        }

        public void Drag(Vector2 p)
        {
            if (orbiting && !Pinching)
            {
                Vector2 delta = (p-lastPoint) / Mathf.Min(Screen.width,Screen.height);
                desiredYaw = Mathf.Clamp(desiredYaw-delta.x*145, -60,60);
                desiredElevation = Mathf.Clamp(desiredElevation-delta.y*77,8,51);
            }
            lastPoint = p;
        }

        public void EndDrag() { orbiting = false; }

        public void Tick(bool allowInput)
        {
            if (InCamera) return;
            if (allowInput && Mouse.current != null)
            {
                float scroll = Mouse.current.scroll.y.ReadValue();
                if (Mathf.Abs(scroll)>.01f)
                    ZoomBy(scroll>0 ? 1.09f : 1/1.09f);
            }
            var screen = Touchscreen.current;
            Pinching = allowInput && screen != null && screen.touches.Count>=2 &&
                screen.touches[0].press.isPressed && screen.touches[1].press.isPressed;
            if (Pinching)
            {
                float span = Vector2.Distance(screen.touches[0].position.ReadValue(),
                    screen.touches[1].position.ReadValue());
                if (span>25 && previousSpan>25) ZoomBy(span/previousSpan);
                previousSpan=span;
            }
            else previousSpan = 0;
            float blend = 1-Mathf.Exp(-14f*Time.unscaledDeltaTime);
            yaw = Mathf.Lerp(yaw,desiredYaw,blend);
            elevation = Mathf.Lerp(elevation,desiredElevation,blend);
            magnification = Mathf.Lerp(magnification,desiredZoom,blend);
            Frame();
        }

        public void Frame()
        {
            float aspect = Screen.width/(float)Screen.height;
            camera.orthographic = false;
            camera.nearClipPlane = .008f;
            camera.farClipPlane = 5;
            const float distance = .355f;
            if (!InCamera)
            {
                float height = aspect<1.32f ? Mathf.Max(.32f,.299f/aspect) : Mathf.Max(.238f,.399f/aspect);
                float zoom = Mathf.Min(magnification,aspect<.83f ? 1.19f : 1.38f);
                float fov = 2*Mathf.Atan(height/(2*distance*zoom));
                camera.fieldOfView = Mathf.Rad2Deg*fov;
                Vector3 focus = new Vector3(0,aspect<1.32f?.026f:.046f,0);
                var orientation = Quaternion.Euler(elevation,yaw,0);
                camera.transform.SetPositionAndRotation(focus-orientation*Vector3.forward*distance,orientation);
            }
            float full = 2*.92f*Mathf.Tan(camera.fieldOfView*Mathf.Deg2Rad*.5f);
            background.transform.localScale = new Vector3(full*aspect,full,1);
            var tex = plate.mainTexture;
            float textureRatio = tex ? tex.width / (float)tex.height : 1.78f;
            float cropX = Mathf.Min(1,aspect/textureRatio);
            float cropY = Mathf.Min(1,textureRatio/aspect);
            float pan = InCamera ? 0 : Mathf.Clamp(-yaw*.0013f,-(1-cropX)*.5f,(1-cropX)*.5f);
            float tilt = InCamera ? 0 : Mathf.Clamp(.5f-cropY*.5f,0,.14f)*-.44f;
            plate.SetVector("_Crop",new Vector4(cropX,InCamera && verticalFlip?-cropY:cropY,pan,tilt));
        }
    }
}
