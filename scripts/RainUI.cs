using Godot;

/// Screen-space rain overlay for outdoor rooms.
/// Add on CanvasLayer 6 (above AtmosphereUI at 5, below GameUI at 10).
public partial class RainUI : Node2D
{
    // ── Raindrop ─────────────────────────────────────────────
    private struct Drop
    {
        public float X, Y;
        public float Speed;   // px/s vertical
        public float Alpha;
        public float Length;  // streak length px
    }

    private const int DropCount    = 220;
    private const int SplashCount  = 24;
    private const float AngleX     = 0.28f; // horizontal drift per vertical px

    private Drop[]  _drops   = new Drop[DropCount];
    private float[] _splashR = new float[SplashCount]; // current radius (0 = inactive)
    private float[] _splashX = new float[SplashCount];
    private float[] _splashY = new float[SplashCount];
    private System.Random _rng = new();

    public bool Active { get; set; }
    public float Intensity { get; set; } = 1.0f; // 0.0 – 1.0

    private float _vw, _vh;

    public override void _Ready()
    {
        var vp = GetViewport()?.GetVisibleRect().Size ?? new Vector2(1280, 720);
        _vw = vp.X;
        _vh = vp.Y;
        for (int i = 0; i < DropCount; i++)  SpawnDrop(ref _drops[i], true);
        for (int i = 0; i < SplashCount; i++) _splashR[i] = 0f;
    }

    public override void _Process(double delta)
    {
        if (!Active || !IsInsideTree()) return;
        float dt = (float)delta;

        // Update drops
        for (int i = 0; i < DropCount; i++)
        {
            _drops[i].Y += _drops[i].Speed * dt;
            _drops[i].X += _drops[i].Speed * AngleX * dt;

            if (_drops[i].Y > _vh + 12f)
            {
                // When a drop hits the bottom, maybe create a splash
                if (_rng.NextDouble() < 0.25f)
                {
                    int si = _rng.Next(SplashCount);
                    _splashR[si] = 0.5f;
                    _splashX[si] = _drops[i].X;
                    _splashY[si] = _vh - 2f;
                }
                SpawnDrop(ref _drops[i], false);
            }
        }

        // Update splashes
        for (int i = 0; i < SplashCount; i++)
        {
            if (_splashR[i] > 0f)
            {
                _splashR[i] += dt * 22f;
                if (_splashR[i] > 9f) _splashR[i] = 0f; // done
            }
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        if (!Active) return;
        float alpha = Intensity;

        // Raindrops — short angled streaks
        var dropColor = new Color(0.55f, 0.65f, 0.78f, 0.38f * alpha);
        for (int i = 0; i < DropCount; i++)
        {
            ref Drop d = ref _drops[i];
            float x0 = d.X,              y0 = d.Y;
            float x1 = d.X - d.Length * AngleX, y1 = d.Y - d.Length;
            var c = new Color(dropColor.R, dropColor.G, dropColor.B, d.Alpha * alpha);
            DrawLine(new Vector2(x0, y0), new Vector2(x1, y1), c, 0.9f);
        }

        // Puddle splashes — expanding ellipses near ground level
        for (int i = 0; i < SplashCount; i++)
        {
            if (_splashR[i] <= 0f) continue;
            float r   = _splashR[i];
            float a   = Mathf.Max(0f, 0.40f - r * 0.045f) * alpha;
            DrawArc(new Vector2(_splashX[i], _splashY[i]),
                    r, 0f, Mathf.Pi,
                    8, new Color(0.50f, 0.62f, 0.76f, a), 0.8f);
        }

        // Subtle wet-sheen at the very bottom of the screen
        DrawRect(new Rect2(0, _vh - 14, _vw, 14),
                 new Color(0.30f, 0.42f, 0.58f, 0.06f * alpha));
    }

    // ── Helpers ───────────────────────────────────────────────
    private void SpawnDrop(ref Drop d, bool randomY)
    {
        d.X      = (float)(_rng.NextDouble() * (_vw + 120) - 60);
        d.Y      = randomY ? (float)(_rng.NextDouble() * _vh) : -12f;
        d.Speed  = (float)(_rng.NextDouble() * 180 + 120); // 120–300 px/s
        d.Alpha  = (float)(_rng.NextDouble() * 0.28 + 0.14);
        d.Length = (float)(_rng.NextDouble() * 10 + 6);
    }
}
