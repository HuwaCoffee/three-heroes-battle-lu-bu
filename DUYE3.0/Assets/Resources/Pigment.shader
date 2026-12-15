Shader "Dusk/Pigment" {
Properties { _MainTex("Pigment",2D)="white"{} }
SubShader {
    Pass {
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off ZTest Always Cull Off
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "UnityCG.cginc"
        sampler2D _MainTex;
        struct V {float4 p:POSITION;fixed4 c:COLOR;float2 uv:TEXCOORD0;};
        struct F {float4 p:SV_POSITION;fixed4 c:COLOR;float2 uv:TEXCOORD0;};
        F vert(V v){F f; f.p=UnityObjectToClipPos(v.p);f.c=v.c;f.uv=v.uv;return f;}
        fixed4 frag(F f):SV_Target{
            fixed4 col=tex2D(_MainTex,f.uv);
            clip(col.a-.07);
            if(f.c.g<.01 && f.c.r>.99)return fixed4(1,.94,.8,col.a);
            return col*min(1,f.c);
        }
        ENDCG
    }
}
}
