Shader "Unlit/ColorBlindnessShader2"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma shader_feature _Protanopia _Protanomaly _Deuteranopia _Deuteranomaly _Tritanopia _Tritanomaly _Achromatopsia _Achromatomaly

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {

                fixed4 col = tex2D(_MainTex, i.uv);

                #ifdef _Protanopia
                       col.rgb = mul(float3x3(
                        0.567, 0.433, 0,
                        0.558, 0.442, 0,
                        0,  0.242, 0.758), col.rgb);  
                #endif
                #ifdef _Protanomaly
                       col.rgb = mul(float3x3(
                        0.817, 0.183, 0,
                        0.333, 0.667, 0,
                        0,  0.125, 0.875), col.rgb);   
                #endif
                #ifdef _Deuteranopia
                        col.rgb = mul(float3x3(
                        0.625, 0.375, 0,
                        0.7, 0.3, 0,
                        0,  0.3, 0.7), col.rgb);                 
                #endif
                #ifdef _Deuteranomaly
                        col.rgb = mul(float3x3(
                        0.8, 0.2, 0,
                        0, 0.258, 0.742,
                        0,  0.142, 0.858), col.rgb);                 
                #endif
                #ifdef _Tritanopia
                       col.rgb = mul(float3x3(
                        0.95, 0.05, 0,
                        0, 0.433, 0.567,
                        0,  0.475, 0.525), col.rgb);                 
                #endif
                #ifdef _Tritanomaly
                        col.rgb = mul(float3x3(
                        0.967, 0.033, 0,
                        0, 0.733, 0.267,
                        0,  0.183, 0.817), col.rgb);                   
                #endif
                #ifdef _Achromatopsia
                       col.rgb = mul(float3x3(
                        0.299, 0.587, 0.114,
                        0.299, 0.587, 0.114,
                        0.299,  0.587, 0.114), col.rgb);                  
                #endif
                #ifdef _Achromatomaly
                         col.rgb = mul(float3x3(
                        0.618, 0.32, 0.62,
                        0.163, 0.775, 0.62,
                        0.163,  0.32, 0.516), col.rgb);                
                #endif

                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
}
