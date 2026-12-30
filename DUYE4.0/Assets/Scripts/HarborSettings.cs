using System;
using System.IO;
using UnityEngine;

public partial class Ash
{
    // WhiteSail.json is read once when the game starts. All times are seconds.
    // The host settles combat. A guest only reads windows and effects in frames.
    [Serializable] sealed class PortSettings {
        public int flaskHalfPercent,echoEnergy,returnPercent;
        public float flaskWindow,claspSeconds,echoWindow,echoCooldown;
        public float lanternLife,lanternLeaveMetres,lanternReturnMetres;
        public bool Valid()=>flaskHalfPercent>=1&&flaskHalfPercent<=50&&flaskWindow>0&&flaskWindow<=30&&
            claspSeconds>0&&claspSeconds<=20&&echoWindow>0&&echoWindow<=20&&
            echoCooldown>=.25f&&echoCooldown<=60&&echoEnergy>0&&echoEnergy<=100&&
            lanternLife>0&&lanternLife<=60&&lanternReturnMetres>=1&&lanternLeaveMetres<=10&&
            lanternLeaveMetres-lanternReturnMetres>=.2f&&returnPercent>0&&returnPercent<=100;
        public static PortSettings Read(){
            try{
                string file=Path.Combine(Application.streamingAssetsPath,"WhiteSail.json");
                var settings=JsonUtility.FromJson<PortSettings>(File.ReadAllText(file));
                if(settings!=null&&settings.Valid())return settings;
            }catch(Exception ex){Debug.LogWarning("信物配置无法读取 "+ex.GetType().Name);}
            Debug.LogWarning("白帆渡已使用备用信物配置。");
            return new PortSettings{
                flaskHalfPercent=30,flaskWindow=6,claspSeconds=4,
                echoWindow=3,echoCooldown=8,echoEnergy=10,
                lanternLife=9,lanternLeaveMetres=2.75f,lanternReturnMetres=2.1f,returnPercent=18
            };
        }
    }
    static PortSettings _portSettings;
    static float PortSip=>_portSettings.flaskHalfPercent*.01f;
    static float PortSipWindow=>_portSettings.flaskWindow;
    static float PortClaspSeconds=>_portSettings.claspSeconds;
    static float PortEchoWindow=>_portSettings.echoWindow;
    static float PortEchoCooldown=>_portSettings.echoCooldown;
    static float PortEchoPower=>_portSettings.echoEnergy;
    static float PortGlowWindow=>_portSettings.lanternLife;
    static float PortLeaveRadius=>_portSettings.lanternLeaveMetres;
    static float PortReturnRadius=>_portSettings.lanternReturnMetres;
    static float PortReturnHeal=>_portSettings.returnPercent*.01f;
}
