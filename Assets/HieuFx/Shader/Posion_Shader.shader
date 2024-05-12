Shader "HieuFx/Posion_Shader"
{
    Properties
    {   
        [Header(BlendMode)]
        [Enum(UnityEngine.Rendering.BlendMode)]
        _SrcBlend ("SrcFactor", float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)]
        _DstBlend ("DstFactor", float) = 1
        [Space(10)]
        _Color1 ("Color 1", color) = (1, 1, 1, 1)
        _Color2 ("Color 2", color) = (1, 1, 1, 1)
        _MainTex ("Texture", 2D) = "white" {}
        [Toggle] _UseNoise ("Use Noise", float) = 0
        _Noise ("Noise", 2D) = "white" {}
        _Offset ("Offset Main/XY Noise/ZW", vector) = (0, 0, 0, 0)
        _Displacement ( "Displacement", float) = 0
        // _DisappearAmount ("Disappear Amont", Range(0, 1)) = 0
        _EdgeFeather ("Edge", Range(0, 1)) = 0

    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Blend [_SrcBlend] [_DstBlend]
        Cull Off
        Zwrite Off
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #pragma shader_feature _USENOISE_ON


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
                float2 uv_noise : TEXCOORD2;
                float4 color : COLOR;

            };

            sampler2D _MainTex, _Noise;
            float4 _MainTex_ST, _Noise_ST;
            float4 _Offset, _Color1, _Color2;
            float _Displacement, _EdgeFeather;

            v2f vert (appdata v)
            {
                v2f o;
                o.uv_noise = TRANSFORM_TEX(v.uv.xy, _Noise);
                o.uv.xy = TRANSFORM_TEX(v.uv.xy, _MainTex);
                o.uv.xy = float2 (o.uv.x + _Time.y * _Offset.x, o.uv.y + _Time.y * _Offset.y);
                float main_tex = tex2Dlod(_MainTex, float4(o.uv.xy, 0, 0)).r;
                
                v.normal = normalize(v.normal);
                v.vertex += v.normal * main_tex * _Displacement;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv.zw = v.uv.zw;
                o.color = v.color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 uv_noise = float2 (i.uv_noise.x + _Time.y * _Offset.z, i.uv_noise.y + _Time.y * _Offset.w);

                fixed4 col = tex2D(_MainTex, i.uv);
                float noise = tex2D(_Noise, uv_noise).r;

                #if _USENOISE_ON
                float disappear_alpha = smoothstep(i.uv.z, i.uv.z + _EdgeFeather, noise);
                #else
                float disappear_alpha = smoothstep(i.uv.z, i.uv.z + _EdgeFeather, col.a);
                #endif


                col = lerp(_Color1, _Color2, col.a) * i.color;

                // col.a = smoothstep(i.uv.z, i.uv.z + _EdgeFeather, col.a);
                // // col.a = step(_EdgeFeather, col.a);

                col.a *= disappear_alpha * i.color.a;

                return col;
            }
            ENDCG
        }
    }
}
