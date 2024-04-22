Shader "HieuFx/FlameShader"
{
    Properties
    {
        [Header(Blend Mode)]
        [Enum(UnityEngine.Rendering.BlendMode)]
          _SrcBlend ("SrcFactor", float) = 1
           [Enum(UnityEngine.Rendering.BlendMode)]
        _DstBlend ("DstFactor", float) = 1

        [Space(10)]
        _MainTex ("Texture", 2D) = "white" {}
        [Toggle] _UseNoise ("Use Noise", float) = 0
        _Noise ("Noise", 2D) = "white" {}
        [Toggle] _SoftParticle ("Soft Particle", float) = 0
        _FadeNear ("Fade Amount", Range(0, 1)) = 1
        [Space(10)]
        _Edge ("Edge", Range(0,1)) = 0
        [Toggle] _EdgeColorUse ("Use edge color", float) = 0
        [HDR]_EdgeCol ("Edge Color", color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend [_SrcBlend][_DstBlend]
        Zwrite Off
        Ztest Off
        Cull Off
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #pragma shader_feature _SOFTPARTICLE_ON
            #pragma shader_feature _USENOISE_ON
            #pragma shader_feature _EDGECOLORUSE_ON



            struct appdata
            {
                float4 vertex : POSITION;
                float3 uv : TEXCOORD0;
                float4 color : COLOR;
            };

              struct v2f
            {
                float3 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float4 screenPos : TEXCOORD1;
                float4 color : COLOR;
                float2 uv_noise : TEXCOORD2;


            };

            sampler2D _MainTex, _Noise;
            float4 _MainTex_ST, _Noise_ST;
            sampler2D _CameraDepthTexture;
            float _FadeNear, _Edge;
            float4 _EdgeCol;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);

                o.uv.xy = TRANSFORM_TEX(v.uv.xy, _MainTex);
                o.uv_noise = TRANSFORM_TEX(v.uv.xy, _Noise);

                o.screenPos = ComputeScreenPos(o.vertex);
                o.color = v.color;
                o.uv.z = v.uv.z;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 screenPosUV = i.screenPos.xy / i.screenPos.w;
                float sceneDepth = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, screenPosUV));
                float fade =  saturate(sceneDepth - _FadeNear - i.screenPos.w);

                fixed4 col = tex2D(_MainTex, i.uv);
                col.rgb *= i.color.rgb;

                fixed4 noise = tex2D(_Noise, i.uv_noise);

                #if _USENOISE_ON
                noise.a = smoothstep(i.uv.z, i.uv.z + _Edge, noise.a * col.a);
                #else
                noise.a = smoothstep(i.uv.z, i.uv.z + _Edge, col.a);
                #endif

                #if _SOFTPARTICLE_ON
                col.a *= fade;
                #endif
                //Edge color 
                #if _EDGECOLORUSE_ON
                col.rgb = lerp(col.rgb, _EdgeCol.rgb, 1 - noise.a);
                #endif

                noise.a *= i.color.a;
                
                return col * noise.a;
            }
            ENDCG
        }
    }
}
