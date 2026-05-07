using Godot;

/// Screen-space atmospheric overlay: dark vignette edges + animated coal-smoke fog.
/// Add as a child of a CanvasLayer at layer 5 so it floats above the world, below UI.
public partial class AtmosphereUI : Node2D
{
    private float _time;

    public override void _Process(double delta)
    {
        if (!IsInsideTree()) return;
        _time += (float)delta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        var vp = GetViewport();
        if (vp == null) return;
        float w = vp.GetVisibleRect().Size.X;
        float h = vp.GetVisibleRect().Size.Y;

        // Animated fog wisps — slow drifting smog clouds
        for (int i = 0; i < 5; i++)
        {
            float phase  = _time * 0.055f + i * 1.26f;
            float fx     = Mathf.Sin(phase * 1.1f) * w * 0.38f + w * 0.5f;
            float fy     = Mathf.Cos(phase * 0.72f) * h * 0.28f + h * 0.5f;
            float alpha  = (Mathf.Sin(_time * 0.10f + i * 1.3f) * 0.5f + 0.5f) * 0.030f;
            float radius = 150f + i * 65f;
            DrawCircle(new Vector2(fx, fy), radius, new Color(0.38f, 0.48f, 0.62f, alpha));
        }

        // Vignette: darken the four edges and corners
        const float V = 0.52f;
        DrawRect(new Rect2(0,       0,       w,  52), new Color(0.02f, 0.02f, 0.04f, V * 0.72f));
        DrawRect(new Rect2(0,       h - 52,  w,  52), new Color(0.02f, 0.02f, 0.04f, V * 0.72f));
        DrawRect(new Rect2(0,       0,       52,  h), new Color(0.02f, 0.02f, 0.04f, V * 0.55f));
        DrawRect(new Rect2(w - 52,  0,       52,  h), new Color(0.02f, 0.02f, 0.04f, V * 0.55f));
        // Corners get extra darkness
        DrawRect(new Rect2(0,       0,       88, 88), new Color(0.02f, 0.02f, 0.04f, V * 0.82f));
        DrawRect(new Rect2(w - 88,  0,       88, 88), new Color(0.02f, 0.02f, 0.04f, V * 0.82f));
        DrawRect(new Rect2(0,       h - 88,  88, 88), new Color(0.02f, 0.02f, 0.04f, V * 0.82f));
        DrawRect(new Rect2(w - 88,  h - 88,  88, 88), new Color(0.02f, 0.02f, 0.04f, V * 0.82f));
    }
}
