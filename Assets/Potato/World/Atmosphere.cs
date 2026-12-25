using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static Potato.Models;

namespace Potato
{
    // Sun, sky, fog, lamps and the final look of the picture through the day.
    public sealed partial class Yard
    {
        Material skyPaint, waterPaint;
        VolumeProfile look;
        ColorAdjustments grading;
        Bloom bloom;
        readonly System.Collections.Generic.List<Light> nightLamps=new System.Collections.Generic.List<Light>();
        Camera seenBy;
        // One at midnight and zero from morning to evening.
        float night;

        void BuildAtmosphere()
        {
            var lamp=m.Group(root,"Słońce",Vector3.zero);
            sun=lamp.gameObject.AddComponent<Light>();
            sun.type=LightType.Directional;
            sun.shadows=LightShadows.Soft;
            sun.shadowStrength=.86f;
            RenderSettings.sun=sun;
            RenderSettings.ambientMode=AmbientMode.Trilight;
            RenderSettings.fog=true;
            RenderSettings.fogMode=FogMode.Linear;
            RenderSettings.fogStartDistance=34;
            RenderSettings.fogEndDistance=330;
            skyPaint=m.Special("Sky",null);
            RenderSettings.skybox=skyPaint;

            var volume=m.Group(root,"Obraz",Vector3.zero).gameObject.AddComponent<Volume>();
            volume.isGlobal=true;
            volume.priority=10;
            look=ScriptableObject.CreateInstance<VolumeProfile>();
            volume.sharedProfile=look;
            look.Add<Tonemapping>().mode.Override(TonemappingMode.Neutral);
            bloom=look.Add<Bloom>();
            bloom.threshold.Override(1.05f);
            bloom.intensity.Override(.42f);
            bloom.scatter.Override(.62f);
            grading=look.Add<ColorAdjustments>();
            grading.postExposure.Override(.27f);
            grading.contrast.Override(11);
            grading.saturation.Override(14);
            var edge=look.Add<Vignette>();
            edge.intensity.Override(.2f);
            edge.smoothness.Override(.55f);
        }

        void SetCamera(Camera cam)
        {
            seenBy=cam;
            cam.farClipPlane=430;
            cam.clearFlags=skyPaint?CameraClearFlags.Skybox:CameraClearFlags.SolidColor;
            var extra=cam.GetUniversalAdditionalCameraData();
            extra.renderPostProcessing=detail>0 || light!=0;
            extra.dithering=true;
            cam.allowMSAA=detail>1;
        }
        // Quality and shadows go from 0, the fastest, to 2, the finest. Grass and shadows cost the most.
        int detail=2;
        float light;
        public void Detail(int level,int shadows,bool lawn,float brightness)
        {
            detail=level;
            light=brightness;
            sun.shadows=shadows==0?LightShadows.None:shadows==1?LightShadows.Hard:LightShadows.Soft;
            SetVisible(grass,lawn);
            bloom.active=level>0;
            grading.postExposure.Override(.27f+brightness);
            if(seenBy) SetCamera(seenBy);
        }

        public void Retell() => m.Retell();

        static Color Through(string dark,string dusk,string day,float daylight) => daylight<.5f?
            Color.Lerp(Hex(dark),Hex(dusk),daylight*2):Color.Lerp(Hex(dusk),Hex(day),daylight*2-1);
        static float Ramp(float from,float to,float value)
        {
            float t=Mathf.Clamp01((value-from)/(to-from));
            return t*t*(3-2*t);
        }

        void DayCycle(Camera cam)
        {
            if(seenBy!=cam) SetCamera(cam);
            float phase=(f.time/Farm.Day+.14f)*Mathf.PI*2;
            float daylight=Mathf.Clamp01(.48f+.75f*Mathf.Sin(phase));
            night=1-Ramp(.05f,.42f,daylight);
            sun.transform.rotation=Quaternion.Euler(20+daylight*30,-42+f.time*.23f,0);
            sun.color=Through("86A6F2","FFA765","FFF1D6",daylight);
            sun.intensity=Mathf.Lerp(.34f,1.32f,daylight);
            var horizon=Through("1C2947","EFB48C","BEE3F4",daylight);
            RenderSettings.fogColor=cam.backgroundColor=horizon;
            RenderSettings.ambientSkyColor=Through("42527E","8E93AE","A3BCD6",daylight);
            RenderSettings.ambientEquatorColor=Through("343C5C","9A8880","9AA39C",daylight);
            RenderSettings.ambientGroundColor=Through("23263A","6E5F56","77705C",daylight);
            if(skyPaint)
            {
                skyPaint.SetColor("_Zenith",Through("0A1230","56699F","2C80DC",daylight));
                skyPaint.SetColor("_Horizon",horizon);
                skyPaint.SetColor("_SunColor",Through("FF8A4A","FF9A55","FFE9BE",daylight));
                skyPaint.SetColor("_Cloud",Through("33405F","FFD3B0","FFFFFF",daylight));
                skyPaint.SetColor("_CloudShade",Through("18213C","A98C99","C2D6EC",daylight));
                var towards=-sun.transform.forward;
                skyPaint.SetVector("_SunDirection",new Vector4(towards.x,towards.y,towards.z,0));
                skyPaint.SetFloat("_Night",night);
            }
            if(waterPaint) waterPaint.SetColor("_Sky",Through("22305A","E3B49C","BBDCEC",daylight));
            m.Glow(Lamp,"FFE7A6",.5f+2.6f*night);
            m.Glow(Window,"FFC46B",1.1f*night);
            foreach(var lamp in nightLamps)
            {
                bool lit=night>.02f;
                if(lamp.enabled!=lit) lamp.enabled=lit;
                lamp.intensity=7*night;
            }
        }
        // A lamp that comes on after sunset.
        void NightLamp(float x,float y,float z,float range)
        {
            var light=m.Group(root,"Latarnia",new Vector3(x,y,z)).gameObject.AddComponent<Light>();
            light.type=LightType.Point;
            light.color=Hex("FFD089");
            light.range=range;
            light.shadows=LightShadows.None;
            light.enabled=false;
            nightLamps.Add(light);
        }
        void ClearAtmosphere()
        {
            if(RenderSettings.skybox==skyPaint) RenderSettings.skybox=null;
            if(!look) return;
            foreach(var part in look.components) Object.Destroy(part);
            Object.Destroy(look);
        }
    }
}
