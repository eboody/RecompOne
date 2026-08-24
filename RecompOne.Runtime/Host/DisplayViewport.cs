namespace RecompOne.Runtime.Host;

/// <summary>OpenGL viewport rectangle plus its top-origin screen position.</summary>
public readonly record struct DisplayViewport(int X, int Y, int Width, int Height)
{
    public int Top { get; init; }
    public int Bottom => Top + Height;

    public static DisplayViewport Calculate(int screenW, int screenH, float contentAspect,
                                            bool stretch, float portraitTopFraction = 0.08f)
    {
        if (screenW <= 0 || screenH <= 0)
            return default;

        if (stretch)
            return new DisplayViewport(0, 0, screenW, screenH) { Top = 0 };

        float content = contentAspect > 0f ? contentAspect : 4f / 3f;
        int vx, vy, vw, vh, top;

        if (screenW < screenH)
        {
            vw = screenW;
            vh = (int)(vw / content);
            int maxH = (int)(screenH * 0.55f);
            if (vh > maxH)
            {
                vh = maxH;
                vw = (int)(vh * content);
            }

            vx = (screenW - vw) / 2;
            float requestedTop = Math.Clamp(portraitTopFraction, 0f, 1f);
            top = Math.Clamp((int)(screenH * requestedTop), 0, screenH - vh);
            vy = screenH - top - vh; // OpenGL's origin is bottom-left.
        }
        else
        {
            float screenRatio = (float)screenW / screenH;
            if (screenRatio > content)
            {
                vh = screenH;
                vw = (int)(vh * content);
            }
            else
            {
                vw = screenW;
                vh = (int)(vw / content);
            }

            vx = (screenW - vw) / 2;
            vy = (screenH - vh) / 2;
            top = screenH - vy - vh;
        }

        return new DisplayViewport(vx, vy, vw, vh) { Top = top };
    }
}
