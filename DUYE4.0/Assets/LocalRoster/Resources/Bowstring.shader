Shader "Foundry/Bowstring"{
 SubShader{ Tags{"Queue"="Transparent"}
 Pass{Cull Off Blend SrcAlpha OneMinusSrcAlpha ZWrite Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float4 vert(float4 p:POSITION):SV_POSITION{return UnityObjectToClipPos(p);}
 float4 frag():SV_Target{return float4(.69,.88,1,.73);}
 ENDCG
 }
 }
}
