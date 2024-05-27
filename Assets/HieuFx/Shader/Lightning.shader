Shader "HieuFx/Lightning"
{
    Properties
    {
        [Enum(UnityEngine.Rendering.BlendMode)]
        _SrcBlend ("Src Factor", float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)]
        _DstBlend ("Dst Factor", float) = 1
        [Header(MainTex)]
        [HDR]_Color ("Color", color) = (1, 1, 1, 1)
        _MainTex1 ("Texture1", 2D) = "white" {}
        [NoScaleOffset]_MainTex2 ("Texture2", 2D) = "white" {}
        _MainOffset ("Offset MainXY/SecondZW", vector) = (0, 0, 0, 0)
        [Space(10)]
        [HDR]_ColorSecond ("Color Second", color) = (1, 1, 1, 1)
        _SecondTex ("SecondTex", 2D) = "white" {}
        _SecondTexDistance ("Distance", Range(0, 0.5)) = 0
        _Frequency ("Frequency", Range(0, 1)) = 0
        [Space(10)]
        _Mask ("Mask", 2D) = "white"{}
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
            #include "UnityCG.cginc"
            #pragma multi_compile_instancing

            struct appdata
            {
                float4 vertex : POSITION;
                float4 uv : TEXCOORD0;
                float4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float2 uv_mask : TEXCOORD1;
                float4 color : COLOR;

                UNITY_VERTEX_INPUT_INSTANCE_ID // use this to access instanced properties in the fragment shader.

            };

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
            UNITY_INSTANCING_BUFFER_END(Props)

            sampler2D _MainTex1, _MainTex2,  _SecondTex, _Mask;
            float4 _MainTex1_ST, _SecondTex_ST, _Mask_ST;
            float4 _MainOffset, _ColorSecond;
            float _Frequency, _SecondTexDistance;

            float2 Unity_Remap_float2(float2 In, float2 InMinMax, float2 OutMinMax)
            {
                return OutMinMax.x + (In - InMinMax.x) * (OutMinMax.y - OutMinMax.x) / (InMinMax.y - InMinMax.x);
            }

            v2f vert (appdata v)
            {
                v2f o;

                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv.xy = TRANSFORM_TEX(v.uv.xy, _MainTex1);
                o.uv.zw = TRANSFORM_TEX(v.uv.xy, _SecondTex);
                o.uv_mask = TRANSFORM_TEX(v.uv.xy, _Mask);
                o.color = v.color;

                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {   
                UNITY_SETUP_INSTANCE_ID(i);
                float4 main_color = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);

                //feather mask
                float feather_mask = smoothstep(0, 0.1, i.uv.x) * smoothstep(0, 0.1, 1 - i.uv.x);
                //sin time
                float2 uv_noise = float2(i.uv.z + _Time.y * _Frequency, i.uv.w + _Time.y * _Frequency);   
                float sin_time = sin(_Time.y * _Frequency * 100);
                sin_time = Unity_Remap_float2(sin_time, float2(-1, 1), float2(0, 1));
                sin_time = step(0.5, sin_time);

                //UV maintex, secondTex
                float2 uv_mainTex = float2 (i.uv.x + _Time.y * -_MainOffset.x, i.uv.y + _Time.y * -_MainOffset.y);
                float2 uv_secondTex = float2 (i.uv.z + _Time.y * -_MainOffset.z, i.uv.w + _Time.y * -_MainOffset.w);

                //Maintex, secondtex
                fixed4 mainTex1 = tex2D(_MainTex1, uv_mainTex);
                fixed4 mainTex2 = tex2D(_MainTex2, uv_mainTex);
                fixed4 second_tex1 = tex2D(_SecondTex, float2 (uv_secondTex.x, uv_secondTex.y + _SecondTexDistance));
                fixed4 second_tex2 = tex2D(_SecondTex, float2 (uv_secondTex.x, uv_secondTex.y + 1 - _SecondTexDistance));
                fixed4 mask = tex2D(_Mask, i.uv_mask);
                


                float4 col = lerp(mainTex1, mainTex2, sin_time);
                float4 second_col   = lerp(second_tex1.r, second_tex1.g, sin_time);
                float4 second_col_2 = lerp(second_tex2.g, second_tex2.r, sin_time);
                // float4 second_col_3 = lerp(second_tex1.b, second_tex1.a, sin_time);
                // float4 second_col_4 = lerp(second_tex2.a, second_tex2.b, sin_time);



                // float4 second_all = (second_col + second_col_2 + second_col_3 + second_col_4) * _ColorSecond * mask.g;
                float4 second_all = (second_col + second_col_2) * _ColorSecond * mask.g;




                col *= main_color;

                col += second_all;

                col *= mask.r;

                return col * i.color;
            }
            ENDCG
        }
    }
}
