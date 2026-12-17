// Solid arrows with edges smoothed over exactly one pixel. uv.xy is the position inside the shape in cells,
// uv.z picks the shape (0 body, 1 head) and uv.w grows it, with a pulse, for the hint outline.
Shader "ArrowEscape/Arrow"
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

            // Keep in step with ArrowMesh.cs.
            static const float HalfWidth = 0.18;
            static const float HeadTip = 0.45;
            static const float HeadBack = 0.17;
            static const float HeadHalfWidth = 0.40;
            static const float HeadRounding = 0.055;

            struct Input
            {
                float4 vertex : POSITION;
                float4 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float4 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            Varyings vert(Input v)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            float toSegment(float2 p, float2 a, float2 b)
            {
                float2 ab = b - a;
                return length(p - a - ab * saturate(dot(p - a, ab) / dot(ab, ab)));
            }

            float body(float2 p)
            {
                return length(float2(p.x, min(p.y, 0))) - HalfWidth;
            }

            // A triangle pulled in by the rounding and then grown back by it.
            float head(float2 p)
            {
                float2 slope = normalize(float2(HeadTip + HeadBack, HeadHalfWidth));
                float back = -HeadBack + HeadRounding;
                float tip = HeadTip - HeadRounding / slope.y;
                float2 corner = float2((tip - back) * slope.y / slope.x, back);
                p.x = abs(p.x);
                float outside = max(dot(p - float2(0, tip), slope), back - p.y);
                float edge = min(toSegment(p, float2(0, tip), corner), toSegment(p, float2(0, back), corner));
                return (outside > 0 ? edge : -edge) - HeadRounding;
            }

            fixed4 frag(Varyings i) : SV_Target
            {
                float d = i.uv.z > 0.5 ? head(i.uv.xy) : body(i.uv.xy);
                d -= i.uv.w * (0.65 + 0.35 * sin(_Time.y * 8));
                float pixel = max(length(float2(ddx(d), ddy(d))), 1e-5);
                fixed4 color = i.color;
                color.a *= saturate(0.5 - d / pixel);
                return color;
            }
            ENDCG
        }
    }
}
