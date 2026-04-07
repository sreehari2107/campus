Shader "Custom/GlowPulse"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        [HDR] _GlowColor ("Glow Color", Color) = (0, 0.9, 1.0, 1.0)
        _GlowIntensity ("Glow Intensity", Float) = 2.0
        _PulseSpeed ("Pulse Speed", Float) = 2.0
        _MinIntensity ("Minimum Intensity", Float) = 0.4
        _Alpha ("Alpha", Range(0,1)) = 1.0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 100
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 vertex      : SV_POSITION;
                float2 uv          : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 viewDir     : TEXCOORD2;
            };

            sampler2D _MainTex;
            float4    _MainTex_ST;
            float4    _GlowColor;
            float     _GlowIntensity;
            float     _PulseSpeed;
            float     _MinIntensity;
            float     _Alpha;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex      = UnityObjectToClipPos(v.vertex);
                o.uv          = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.viewDir     = WorldSpaceViewDir(v.vertex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float pulse = _MinIntensity + (1.0 - _MinIntensity)
                    * (0.5 + 0.5 * sin(_Time.y * _PulseSpeed));

                fixed4 texColor = tex2D(_MainTex, i.uv);

                float3 viewDir  = normalize(i.viewDir);
                float  rim      = 1.0 - saturate(
                    dot(viewDir, normalize(i.worldNormal)));
                float  rimPower = smoothstep(0.5, 1.0, rim);

                float3 finalColor = _GlowColor.rgb
                    * _GlowIntensity * pulse
                    * (1.0 + rimPower * 0.5);

                return fixed4(
                    finalColor * texColor.rgb,
                    texColor.a * _Alpha * pulse);
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}