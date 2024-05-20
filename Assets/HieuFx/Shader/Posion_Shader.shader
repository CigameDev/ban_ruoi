Shader "HieuFx/Posion_Shader"
{
    Properties
    {   
        [Enum(Off, 0, On, 1)]
        _Zwrite ("Zwrite", Float) = 0  
        [Header(BlendMode)]
        [Enum(UnityEngine.Rendering.BlendMode)]
        _SrcBlend ("SrcFactor", float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)]
        _DstBlend ("DstFactor", float) = 1
        [Space(10)]
        _Color1 ("Color 1", color) = (1, 1, 1, 1)
        _Color2 ("Color 2", color) = (1, 1, 1, 1)
        _MainTex ("Texture", 2D) = "white" {}
        [Toggle] _UseNoise ("Use Noise for Disappear", float) = 0
        _Noise ("Noise", 2D) = "white" {}
        _Mask ("Mask", 2D) = "white" {}
        _Offset ("Offset Main/XY Noise/ZW", vector) = (0, 0, 0, 0)
        [Space(10)]
        _Displacement ( "Displacement", float) = 0
        [Toggle]_UseCustomVert ("Use Custom Vertex", float) = 0
        _DisappearAmount ("Disappear Amont", Range(0, 1)) = 0
        _EdgeFeather ("Edge", Range(0, 1)) = 0

    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend [_SrcBlend] [_DstBlend]
        Cull Off
        Zwrite [_Zwrite]
        // ZTest Less
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #pragma shader_feature _USENOISE_ON
            #pragma shader_feature _USECUSTOMVERT_ON



            struct appdata
            {
                float4 vertex : POSITION;
                float4 uv : TEXCOORD0;
                float4 normal : NORMAL;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float4 normal : TEXCOORD1;
                float4 uv_noise_mask : TEXCOORD2;
                float4 color : COLOR;

            };

            sampler2D _MainTex, _Noise, _Mask;
            float4 _MainTex_ST, _Noise_ST, _Mask_ST;
            float4 _Offset, _Color1, _Color2;
            float _Displacement, _EdgeFeather, _DisappearAmount;

            v2f vert (appdata v)
            {
                v2f o;
                o.uv_noise_mask.xy = TRANSFORM_TEX(v.uv.xy, _Noise);
                o.uv_noise_mask.zw = TRANSFORM_TEX(v.uv.xy, _Mask);
                o.uv.xy = TRANSFORM_TEX(v.uv.xy, _MainTex);
                float2 uv_displacement = float2 (o.uv_noise_mask.x + _Time.y * _Offset.z, o.uv_noise_mask.y + _Time.y * _Offset.w);
                float noise = tex2Dlod(_Noise, float4(uv_displacement, 0, 0)).r;
                
                v.normal = normalize(v.normal);
                v.vertex += v.normal * noise * _Displacement;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv.zw = v.uv.zw;
                o.color = v.color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 uv_noise = float2 (i.uv_noise_mask.x + _Time.y * _Offset.z, i.uv_noise_mask.y + _Time.y * _Offset.w);
                float2 uv_main = float2 (i.uv.x + _Time.y * _Offset.x, i.uv.y + _Time.y * _Offset.y);
                fixed4 col = tex2D(_MainTex, uv_main);
                float noise = tex2D(_Noise, uv_noise).r;
                float mask = tex2D(_Mask, i.uv_noise_mask.zw).r;
                
                
                #if _USECUSTOMVERT_ON
                float disappear_amount = i.uv.z;
                #else
                float disappear_amount = _DisappearAmount;
                #endif

                #if _USENOISE_ON
                float disappear_alpha = smoothstep(disappear_amount, disappear_amount + _EdgeFeather, noise);
                #else
                float disappear_alpha = smoothstep(disappear_amount, disappear_amount + _EdgeFeather, col.a);
                #endif



                col = lerp(_Color1, _Color2, col.a) * i.color;

                // col.a = smoothstep(i.uv.z, i.uv.z + _EdgeFeather, col.a);
                // // col.a = step(_EdgeFeather, col.a);

                col.a *= disappear_alpha * i.color.a;
                col.a *= mask.r;

                return col;
            }
            ENDCG
        }
    }
}
