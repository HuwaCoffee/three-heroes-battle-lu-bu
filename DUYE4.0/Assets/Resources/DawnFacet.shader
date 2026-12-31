Shader "Mistbell/DawnFacet" {
  Properties { _Prism ("Prism", Color)=(1,1,1,1) }
  SubShader {
    Tags { "RenderType"="Opaque" "Queue"="Geometry-18" }
    Cull Off ZWrite On
    Pass {
      CGPROGRAM
      #pragma target 3.0
      #pragma vertex vert
      #pragma fragment frag
      #include "UnityCG.cginc"
      struct app {float4 vertex:POSITION;float4 color:COLOR;};
      struct v2f {float4 pos:SV_POSITION;float3 world:TEXCOORD0;float4 color:COLOR;};
      float4 _Prism;
      v2f vert(app i){
        v2f o;
        o.pos=UnityObjectToClipPos(i.vertex);
        o.world=mul(unity_ObjectToWorld,i.vertex).xyz;
        o.color=i.color;
        return o;
      }
      float4 frag(v2f f):SV_Target{
        float3 v=normalize(_WorldSpaceCameraPos.xyz-f.world);
        float3 n=normalize(cross(ddx(f.world),ddy(f.world)));
        if(dot(n,v)<0)n=-n;
        float3 k=normalize(float3(-.55,.88,-.37));
        float ndl=saturate(dot(n,k)),rim=1-saturate(dot(n,v));
        float shine=pow(saturate(dot(n,normalize(k+v))),19);
        float crystal=step(f.color.a,.3);
        float metal=step(f.color.a,.7);
        float3 c=f.color.rgb*lerp(1,_Prism.rgb,crystal);
        c*=.54+.52*ndl+metal*.1+crystal*.2;
        c+=metal*(shine*.64+.14*pow(rim,3))+.035*max(0,n.y);
        return float4(c,1);
      }
      ENDCG
    }
  }
}
