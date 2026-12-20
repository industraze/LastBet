Shader "LastBet/Patina"
{
    Properties { _MainTex ("Frame", 2D) = "white" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 uv=i.uv;
                float2 q=uv-.5;
                float r=dot(q,q);
                float2 shift=q*r*.007;
                float3 c=tex2D(_MainTex,uv).rgb;
                c.r=tex2D(_MainTex,uv+shift).r;
                c.b=tex2D(_MainTex,uv-shift).b;
                float noise=frac(sin(dot(floor(uv*_ScreenParams.xy)+floor(_Time.y*18),float2(12.9898,78.233)))*43758.5453);
                c=pow(saturate(c*1.14-.048),float3(1.13,1.13,1.21));
                c*=1-.8*smoothstep(.04,.46,r);
                c+=(noise-.5)*.043;
                return float4(c,1);
            }
            ENDCG
        }
    }
}
