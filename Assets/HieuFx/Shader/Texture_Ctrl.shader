Shader "HieuFx/Texture_Ctrl"
{
    Properties
    {
        [Header(BlendMode)]
        [Space(10)]
        [Enum(UnityEngine.Rendering.BlendMode)]
        _SrcBlend("Source Factor", float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)]
        _DstBlend("Destination Factor", float) = 1
        [Space(10)]
        _MainTex ("Texture", 2D) = "white" {}
        _TextureOffset ("Offset Main/XY Noise/ZW", vector) = (0, 0, 0, 0)
        [Space(10)]
        [Toggle] _UseNoise ("Use Noise", float) = 0
        _Noise ("Noise", 2D) = "white" {}
        _Edge ("Edge", Range(0, 1)) = 0 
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
            #pragma shader_feature _USENOISE_ON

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
                float2 uv_noise : TEXCOORD1;

            };

            sampler2D _MainTex, _Noise;
            float4 _MainTex_ST, _Noise_ST;
            float4 _TextureOffset;
            float _Edge;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv.xy  = TRANSFORM_TEX(v.uv.xy, _MainTex);
                o.uv.zw = v.uv.zw;
                o.uv_noise = TRANSFORM_TEX(v.uv.xy, _Noise);
                o.color = v.color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                //UV Offset
                i.uv.xy = float2(i.uv.x + _Time.y * _TextureOffset.x, i.uv.y + _Time.y * _TextureOffset.y);
                i.uv_noise = float2(i.uv_noise.x + _Time.y * _TextureOffset.z, i.uv_noise.y + _Time.y * _TextureOffset.w);

                //Texuture 
                fixed4 col = tex2D(_MainTex, i.uv) * i.color ;
                fixed4 noise = tex2D(_Noise, i.uv_noise);
                
                #if _USENOISE_ON
                float alpha = smoothstep(i.uv.z, i.uv.z + _Edge, col.a * noise.a);
                #else
                float alpha = smoothstep(i.uv.z, i.uv.z + _Edge, col.a);
                #endif

                col.a = alpha * i.color.a;

                return col;
            }
            ENDCG
        }
    }
}
