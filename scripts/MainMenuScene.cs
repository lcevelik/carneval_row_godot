using Godot;
using System.IO;

/// Atmospheric main menu — dark rooftops, gas lamps, animated rain. CanvasLayer 200.
public partial class MainMenuScene : Node2D
{
    [Signal] public delegate void NewGameRequestedEventHandler();
    [Signal] public delegate void ContinueRequestedEventHandler();

    private float _vw, _vh;
    private float _time;

    // Pre-computed geometry
    private struct Building { public float X, Y, W, H; public bool HasChimney; public float ChimneyX; }
    private struct RainDrop  { public float X, Y, Speed; }

    private Building[] _layer0 = System.Array.Empty<Building>();
    private Building[] _layer1 = System.Array.Empty<Building>();
    private Building[] _layer2 = System.Array.Empty<Building>();
    private RainDrop[] _drops  = new RainDrop[55];

    private readonly Color _col0 = new(0.06f, 0.04f, 0.03f);
    private readonly Color _col1 = new(0.04f, 0.03f, 0.02f);
    private readonly Color _col2 = new(0.02f, 0.02f, 0.02f);

    private struct Lamp { public float X, Y, Phase; }
    private readonly Lamp[] _lamps = {
        new() { X=0.18f, Y=0.64f, Phase=0.0f },
        new() { X=0.50f, Y=0.66f, Phase=1.2f },
        new() { X=0.82f, Y=0.62f, Phase=0.7f },
    };

    public override void _Ready()
    {
        var vp = GetViewport()?.GetVisibleRect().Size ?? new Vector2(1280, 720);
        _vw = vp.X;
        _vh = vp.Y;

        PrecomputeBuildings();
        PrecomputeRain();
        BuildUI();
    }

    // ── Pre-computation ───────────────────────────────────────

    private void PrecomputeBuildings()
    {
        _layer0 = BuildLayer(0.55f, 0.72f, 12, 900);
        _layer1 = BuildLayer(0.60f, 0.78f, 9,  777);
        _layer2 = BuildLayer(0.68f, 0.86f, 7,  555);
    }

    private Building[] BuildLayer(float horizFrac, float groundFrac, int count, int seed)
    {
        var rng   = new System.Random(seed);
        var list  = new System.Collections.Generic.List<Building>();
        float x   = -20f;
        float ground = _vh * groundFrac;
        float maxH   = _vh * (groundFrac - horizFrac);
        while (x < _vw + 60f)
        {
            float w   = (float)(rng.NextDouble() * 80 + 40);
            float h   = (float)(rng.NextDouble() * maxH + 18);
            float top = ground - h;
            bool  ch  = rng.NextDouble() > 0.45;
            float cx  = x + (float)(rng.NextDouble() * (w - 10) + 2);
            list.Add(new Building { X=x, Y=top, W=w, H=h+8, HasChimney=ch, ChimneyX=cx });
            x += w + (float)(rng.NextDouble() * 3 - 1.5f);
        }
        return list.ToArray();
    }

    private void PrecomputeRain()
    {
        var rng = new System.Random(1337);
        for (int i = 0; i < _drops.Length; i++)
            _drops[i] = new RainDrop {
                X     = (float)(rng.NextDouble() * _vw),
                Y     = (float)(rng.NextDouble() * _vh * 0.90f),
                Speed = (float)(rng.NextDouble() * 0.45f + 0.30f),
            };
    }

    // ── UI construction ───────────────────────────────────────

    private void BuildUI()
    {
        float cx = _vw * 0.5f;

        // Title
        var title = new Label();
        title.Text = "CARNIVAL ROW";
        title.AddThemeColorOverride("font_color", new Color(0.96f, 0.74f, 0.18f));
        title.AddThemeFontSizeOverride("font_size", 58);
        title.HorizontalAlignment = HorizontalAlignment.Center;
        title.Size     = new Vector2(_vw, 70f);
        title.Position = new Vector2(0f, _vh * 0.22f);
        AddChild(title);

        var sub = new Label();
        sub.Text = "A Story of The Burgue";
        sub.AddThemeColorOverride("font_color", new Color(0.68f, 0.52f, 0.32f));
        sub.AddThemeFontSizeOverride("font_size", 18);
        sub.HorizontalAlignment = HorizontalAlignment.Center;
        sub.Size     = new Vector2(_vw, 26f);
        sub.Position = new Vector2(0f, _vh * 0.22f + 74f);
        AddChild(sub);

        bool hasSave = File.Exists(ProjectSettings.GlobalizePath("user://save.json"));

        float btnW = 210f;
        float btnH = 50f;
        float btnX = cx - btnW * 0.5f;
        float btnY = _vh * 0.50f;
        float gap  = 62f;

        var newBtn = MakeMenuButton("NEW GAME", new Vector2(btnX, btnY), btnW, btnH);
        newBtn.Pressed += () => EmitSignal(SignalName.NewGameRequested);
        AddChild(newBtn);

        var contBtn = MakeMenuButton("CONTINUE", new Vector2(btnX, btnY + gap), btnW, btnH);
        if (!hasSave)
        {
            contBtn.Disabled = true;
            contBtn.Modulate = new Color(0.5f, 0.5f, 0.5f, 0.55f);
        }
        contBtn.Pressed += () => EmitSignal(SignalName.ContinueRequested);
        AddChild(contBtn);

        var quitBtn = MakeMenuButton("QUIT", new Vector2(btnX, btnY + gap * 2), btnW, btnH);
        quitBtn.Pressed += () => GetTree().Quit();
        AddChild(quitBtn);

        // Version tag
        var ver = new Label();
        ver.Text = "Early Access";
        ver.AddThemeColorOverride("font_color", new Color(0.40f, 0.32f, 0.22f, 0.80f));
        ver.AddThemeFontSizeOverride("font_size", 11);
        ver.Position = new Vector2(_vw - 90f, _vh - 22f);
        AddChild(ver);
    }

    private static Button MakeMenuButton(string text, Vector2 pos, float w, float h)
    {
        var btn = new Button();
        btn.Text     = text;
        btn.Position = pos;
        btn.Size     = new Vector2(w, h);
        btn.AddThemeColorOverride("font_color",         new Color(0.95f, 0.85f, 0.55f));
        btn.AddThemeColorOverride("font_hover_color",   new Color(1.00f, 0.92f, 0.62f));
        btn.AddThemeColorOverride("font_pressed_color", new Color(1.00f, 0.92f, 0.62f));
        btn.AddThemeFontSizeOverride("font_size", 18);

        btn.AddThemeStyleboxOverride("normal",  MenuStyle(0.08f, 0.05f, 0.02f, 0.82f,  0.55f, 0.38f, 0.12f, 0.85f));
        btn.AddThemeStyleboxOverride("hover",   MenuStyle(0.16f, 0.09f, 0.03f, 0.92f,  0.88f, 0.63f, 0.18f, 1.00f));
        btn.AddThemeStyleboxOverride("pressed", MenuStyle(0.06f, 0.04f, 0.01f, 0.95f,  0.88f, 0.63f, 0.18f, 1.00f));
        btn.AddThemeStyleboxOverride("disabled", MenuStyle(0.05f, 0.04f, 0.03f, 0.60f, 0.30f, 0.25f, 0.18f, 0.40f));
        return btn;
    }

    private static StyleBoxFlat MenuStyle(float r, float g, float b, float a, float br, float bg, float bb, float ba)
    {
        var s = new StyleBoxFlat();
        s.BgColor = new Color(r, g, b, a);
        s.BorderColor = new Color(br, bg, bb, ba);
        s.SetBorderWidthAll(2);
        s.SetCornerRadiusAll(5);
        s.ContentMarginLeft = s.ContentMarginRight = 12f;
        return s;
    }

    // ── Frame update ──────────────────────────────────────────

    public override void _Process(double delta)
    {
        _time += (float)delta;
        if (IsInsideTree()) QueueRedraw();
    }

    public override void _Draw()
    {
        // Sky
        DrawRect(new Rect2(0, 0, _vw, _vh), new Color(0.035f, 0.025f, 0.055f));

        // Subtle horizon glow
        for (int i = 0; i < 5; i++)
        {
            float ty = _vh * 0.55f + i * _vh * 0.07f;
            DrawRect(new Rect2(0, ty, _vw, _vh * 0.07f + 2),
                     new Color(0.14f, 0.06f, 0.02f, 0.04f + i * 0.012f));
        }

        // Building layers (back → front)
        DrawBuildings(_layer0, _col0);
        DrawBuildings(_layer1, _col1);
        DrawBuildings(_layer2, _col2);

        // Gas-lamp halos
        foreach (var lp in _lamps)
        {
            float fl = 0.88f
                + Mathf.Sin(_time * 3.9f  + lp.Phase) * 0.07f
                + Mathf.Sin(_time * 13.1f + lp.Phase * 2.1f) * 0.03f;
            float lx = _vw * lp.X;
            float ly = _vh * lp.Y;
            DrawCircle(new Vector2(lx, ly), 72f * fl, new Color(0.82f, 0.55f, 0.08f, 0.05f));
            DrawCircle(new Vector2(lx, ly), 32f * fl, new Color(0.90f, 0.65f, 0.14f, 0.10f));
            DrawCircle(new Vector2(lx, ly), 12f * fl, new Color(0.98f, 0.84f, 0.28f, 0.36f));
            DrawCircle(new Vector2(lx, ly), 4.5f,     new Color(1.00f, 0.96f, 0.72f, 0.92f));
        }

        // Animated rain streaks
        var rc = new Color(0.42f, 0.52f, 0.66f, 0.07f);
        float rainH = _vh * 0.92f;
        for (int di = 0; di < _drops.Length; di++)
        {
            float fy = (_drops[di].Y + _time * _drops[di].Speed * 130f) % rainH;
            float fx = _drops[di].X + fy * 0.22f;
            DrawLine(new Vector2(fx, fy), new Vector2(fx + 2.5f, fy + 11f), rc, 0.8f);
        }

        // Edge vignette
        for (int i = 0; i < 5; i++)
        {
            float a = 0.05f + i * 0.04f;
            DrawRect(new Rect2(0, _vh - 25 - i * 22, _vw, 22), new Color(0, 0, 0, a));
            DrawRect(new Rect2(0, i * 18, _vw, 18),             new Color(0, 0, 0, a));
        }
    }

    private void DrawBuildings(Building[] layer, Color color)
    {
        for (int bi = 0; bi < layer.Length; bi++)
        {
            DrawRect(new Rect2(layer[bi].X, layer[bi].Y, layer[bi].W, layer[bi].H), color);
            if (layer[bi].HasChimney)
                DrawRect(new Rect2(layer[bi].ChimneyX, layer[bi].Y - 13f, 8f, 13f), color);
        }
    }
}
