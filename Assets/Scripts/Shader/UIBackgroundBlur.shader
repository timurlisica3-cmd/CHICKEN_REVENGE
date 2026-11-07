Shader "Custom/UIBackgroundBlur"
{
    Properties
    {
        _BlurSize ("Blur Size", Range(0, 20)) = 5
        _TintColor ("Tint Color", Color) = (1, 1, 1, 0.2)
        
        // Обязательные свойства для Unity UI (Mask / Sliced / ScrollRect)
        _MainTex ("Sprite Texture", 2D) = "white" {}
        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
        
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }
    SubShader
    {
        Tags 
        { 
            "Queue"="Transparent" 
            "IgnoreProjector"="True" 
            "RenderType"="Transparent" 
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }
        
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        ColorMask [_ColorMask]

        // Используем стандартный UI блендинг для прозрачности закруглений
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]

        GrabPass { "_BackgroundTexture" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            #pragma shader_feature UNITY_UI_ALPHACLIP

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0; 
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float4 grabPos : TEXCOORD0;
                float2 texcoord : TEXCOORD1;
                fixed4 color : COLOR;
            };

            sampler2D _BackgroundTexture;
            float4 _BackgroundTexture_TexelSize;
            float _BlurSize;
            fixed4 _TintColor;
            
            sampler2D _MainTex; 
            float4 _MainTex_ST;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.grabPos = ComputeGrabScreenPos(o.vertex);
                o.texcoord = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.color = v.color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 1. Получаем точную альфу спрайта с учетом Sliced/Tiled режимов
                fixed4 spriteTex = tex2D(_MainTex, i.texcoord);

                // 2. Размываем задний фон экрана
                float2 texel = _BackgroundTexture_TexelSize.xy * _BlurSize;
                float4 screenPos = i.grabPos / i.grabPos.w;
                
                fixed4 blurCol = fixed4(0, 0, 0, 0);
                blurCol += tex2D(_BackgroundTexture, screenPos.xy + float2(-1, -1) * texel);
                blurCol += tex2D(_BackgroundTexture, screenPos.xy + float2( 0, -1) * texel);
                blurCol += tex2D(_BackgroundTexture, screenPos.xy + float2( 1, -1) * texel);
                blurCol += tex2D(_BackgroundTexture, screenPos.xy + float2(-1,  0) * texel);
                blurCol += tex2D(_BackgroundTexture, screenPos.xy + float2( 0,  0) * texel);
                blurCol += tex2D(_BackgroundTexture, screenPos.xy + float2( 1,  0) * texel);
                blurCol += tex2D(_BackgroundTexture, screenPos.xy + float2(-1,  1) * texel);
                blurCol += tex2D(_BackgroundTexture, screenPos.xy + float2( 0,  1) * texel);
                blurCol += tex2D(_BackgroundTexture, screenPos.xy + float2( 1,  1) * texel);
                blurCol /= 9.0;

                // 3. Формируем финальный цвет панели
                fixed4 finalColor = lerp(blurCol, _TintColor, _TintColor.a);
                
                // Применяем цвет вершины UI (альфу и тинт из компонента Image)
                finalColor.rgb *= i.color.rgb;
                
                // Перемножаем альфу размытия на альфу маски самого спрайта
                finalColor.a = spriteTex.a * i.color.a;

                #if UNITY_UI_ALPHACLIP
                clip(finalColor.a - 0.001);
                #endif

                return finalColor;
            }
            ENDCG
        }
    }
}