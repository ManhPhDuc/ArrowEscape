// A one-shot burst. Every piece is a quad that only knows its launch speed and spin. The path is worked out here.
Shader "ArrowEscape/Confetti"
{
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            static const float Drag = 2.4;
            static const float Gravity = 1.1;

            float _Age;

            struct Input
            {
                float4 corner : POSITION;
                float4 launch : TEXCOORD0;  // xy: speed, z: spin, w: lifetime
                fixed4 color : COLOR;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                fixed4 color : COLOR;
            };

            Varyings vert(Input v)
            {
                float angle = v.launch.z * (_Age + 1);
                float2 corner = v.corner.xy * float2(1, cos(angle * 1.7));
                float2 turned = float2(corner.x * cos(angle) - corner.y * sin(angle), corner.x * sin(angle) + corner.y * cos(angle));
                float2 centre = v.launch.xy * (1 - exp(-Drag * _Age)) / Drag - float2(0, 0.5 * Gravity * _Age * _Age);
                float size = smoothstep(0, 0.05, _Age) * (1 - smoothstep(v.launch.w * 0.7, v.launch.w, _Age));

                Varyings o;
                o.position = UnityObjectToClipPos(float4(centre + turned * size, 0, 1));
                o.color = v.color;
                o.color.rgb *= 0.86 + 0.14 * cos(angle * 1.7);
                return o;
            }

            fixed4 frag(Varyings i) : SV_Target
            {
                return i.color;
            }
            ENDCG
        }
    }
}
