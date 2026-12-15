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
        float _Matte;
        struct V {float4 p:POSITION;fixed4 c:COLOR;float2 uv:TEXCOORD0;};
        struct F {float4 p:SV_POSITION;fixed4 c:COLOR;float2 uv:TEXCOORD0;};
        F vert(V v){F f; f.p=UnityObjectToClipPos(v.p);f.c=v.c;f.uv=v.uv;return f;}
        fixed4 frag(F f):SV_Target{
            fixed4 col=tex2D(_MainTex,f.uv);
            col.a=lerp(col.a,smoothstep(.50,.91,col.a),_Matte);
            clip(col.a-.07);
            if(f.c.g<.01 && f.c.r>.99)return fixed4(lerp(col.rgb,fixed3(1,.94,.8),.7),col.a);
            return col*min(1,f.c);
        }
        ENDCG
    }
}
}
