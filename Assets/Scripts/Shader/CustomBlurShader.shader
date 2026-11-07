Shader "Hidden/CustomBlurShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Offset ("Blur Offset", Float) = 1.0
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _Offset;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Ѕыстрое и м€гкое размытие по 4 диагональным точкам
                float2 res = _MainTex_TexelSize.xy * _Offset;
                
                fixed4 col = 0;
                col += tex2D(_MainTex, i.uv + float2(-1, -1) * res);
                col += tex2D(_MainTex, i.uv + float2( 1, -1) * res);
                col += tex2D(_MainTex, i.uv + float2(-1,  1) * res);
                col += tex2D(_MainTex, i.uv + float2( 1,  1) * res);
                
                return col * 0.25;
            }
            ENDCG
        }
    }
}