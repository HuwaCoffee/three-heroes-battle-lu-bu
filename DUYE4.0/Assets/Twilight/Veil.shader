Shader "Foundry/Veil"
{
    Properties
    {
        _Gossamer ("Ivory tulle", 2D) = "white" {}
        _Opacity ("Opacity", Range(0,1)) = 0.54
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _Gossamer;
            float _Opacity;
            struct In { float4 p:POSITION; float3 n:NORMAL; float3 tile:TEXCOORD1; };
            struct Out { float4 p:SV_POSITION; float3 n:TEXCOORD0; float3 world:TEXCOORD1; float2 uv:TEXCOORD2; };
            Out vert(In i)
            {
                Out o;
                o.p=UnityObjectToClipPos(i.p);
                o.n=UnityObjectToWorldNormal(i.n);
                o.world=mul(unity_ObjectToWorld,i.p).xyz;
                o.uv=float2(i.tile.y,1-i.tile.z)*.5;
                return o;
            }
            float4 frag(Out i):SV_Target
            {
                float3 n=normalize(i.n);
                float3 v=normalize(lerp(UnityWorldSpaceViewDir(i.world),UNITY_MATRIX_V[2].xyz,unity_OrthoParams.w));
                float rim=pow(1-saturate(abs(dot(n,v))),2);
                float light=abs(dot(n,normalize(float3(.72,.82,.4))));
                float2 xy=i.uv;
                float lod=clamp(log2(max(length(ddx(xy)),length(ddy(xy)))*1254),0,4);
                float3 gauze=tex2Dlod(_Gossamer,float4(xy,0,lod)).rgb;
                float embroidery=smoothstep(.133,.324,gauze.r-gauze.b);
                float3 c=gauze*(.69+.39*light+.22*rim)*float3(1.11,1.15,1.22);
                c=lerp(c,float3(1,.67,.29)*(.72+.61*light),embroidery*.81);
                return float4(c,saturate(_Opacity+.23*rim+.37*embroidery));
            }
            ENDCG
        }
    }
}
