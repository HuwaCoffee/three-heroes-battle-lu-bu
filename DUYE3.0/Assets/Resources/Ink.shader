Shader "Dusk/Ink" {
SubShader {
    Pass {
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off ZTest Always Cull Off
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "UnityCG.cginc"
        struct V { float4 p:POSITION; fixed4 c:COLOR; };
        struct F { float4 p:SV_POSITION; fixed4 c:COLOR; };
        F vert(V v){ F f; f.p=UnityObjectToClipPos(v.p); f.c=v.c; return f; }
        fixed4 frag(F f):SV_Target{ return f.c; }
        ENDCG
    }
}
}
