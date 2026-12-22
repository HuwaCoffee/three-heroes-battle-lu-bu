Shader "Foundry/Smoke" {
 SubShader { Tags { "Queue"="Transparent" }
 Pass { ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct F{float4 p:SV_POSITION;float4 c:COLOR;float2 uv:TEXCOORD0;};
 F vert(appdata_full v){F f; f.p=UnityObjectToClipPos(v.vertex);f.c=v.color;f.uv=v.texcoord.xy;return f;}
 float4 frag(F f):SV_Target{float w=saturate(1-dot(f.uv,f.uv));return float4(f.c.rgb,f.c.a*w*w);}
 ENDCG
 }
 }
}
