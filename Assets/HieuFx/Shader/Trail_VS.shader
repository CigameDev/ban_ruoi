Shader "HieuFx/Trail_VS"
{
    Properties
    {
        [Header(Blend Mode)]
        [Space(5)]
        [Enum(UnityEngine.Rendering.BlendMode)]
        _SrcBlend ("Source Factor", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)]
        _DstBlend ("Destination Factor", Float) = 1
        [Space(10)]
        [HDR]_MainCol ("Main Color", color) = (1, 1, 1, 1)
        _MainTex ("Texture", 2D) = "white" {}
        [Toggle] _UseNoise ("Use Noise", float) = 0
        _Noise ("Noise", 2D) = "white" {}
        _OffsetSpeed ("Offset Main/XY Noise/ZW", vector) = (0, 0, 0, 0)
        [Space(5)]
        [Toggle] _UseMask ("Use Mask On/Add Off/Multi", float) = 0
        [NoScaleOffset]_Mask ("Mask", 2D) = "white" {}
        [Space(10)]
        [Toggle] _UseVertexStream ("Use Vertex Stream", float) = 0
        [Toggle] _UseEdgeColor ("Use Edge Color", float) = 0
        [HDR]_EdgeCol ("Edge Color", color) = (1, 1, 1, 1)
        _DisappearAmount ("Disappear Amount", Range(0, 1.01)) = 0
        _EdgeThreshold ("Edge Threshold", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend [_SrcBlend][_DstBlend]
        Zwrite Off
        Cull Off
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature _USENOISE_ON
            #pragma shader_feature _USEMASK_ON
            #pragma shader_feature _USEEDGECOLOR_ON
            #pragma shader_feature _USEVERTEXSTREAM_ON



            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float4 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
                float4 uv_noise_mask : TEXCOORD1;

            };

            sampler2D _MainTex, _Noise, _Mask;
            float4 _MainTex_ST, _Noise_ST, _Mask_ST;
            float _DisappearAmount, _EdgeThreshold;
            float4 _OffsetSpeed, _MainCol, _EdgeCol;


            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv.xy = TRANSFORM_TEX(v.uv.xy, _MainTex);
                o.uv.zw = v.uv.zw;
                o.color = v.color;
                o.uv_noise_mask.xy = TRANSFORM_TEX(v.uv, _Noise);
                o.uv_noise_mask.zw = TRANSFORM_TEX(v.uv, _Mask);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 uv_main = float2 (i.uv.x + _Time.y * _OffsetSpeed.x, i.uv.y + _Time.y * _OffsetSpeed.y);
                float2 uv_noise = float2 (i.uv_noise_mask.x + _Time.y * _OffsetSpeed.z, i.uv_noise_mask.y + _Time.y * _OffsetSpeed.w);

                // sample the texture
                fixed4 col = tex2D(_MainTex, uv_main) * _MainCol * i.color;
                fixed4 noise = tex2D(_Noise, uv_noise);
                fixed4 mask = tex2D(_Mask, i.uv_noise_mask.zw);

                float alpha = col.a;

                #if _USENOISE_ON
                    alpha *= noise.a;
                #endif

                #if _USEMASK_ON
                    alpha = saturate(alpha + mask.a);
                #else
                    alpha = saturate(alpha * mask.a);
                #endif

                // alpha = saturate(alpha * mask.a);
                

                #if _USEVERTEXSTREAM_ON
                float disappear = smoothstep(i.uv.z, i.uv.z + _EdgeThreshold, alpha);
                #else
                float disappear = smoothstep(_DisappearAmount, _DisappearAmount + _EdgeThreshold, alpha);
                #endif
                
                #if _USEEDGECOLOR_ON
                col.rgb = lerp(_EdgeCol.rgb, col.rgb, disappear);
                #endif
                
                
                return col * disappear * mask.a * _MainCol.a;
            }
            ENDCG
        }
    }
}
