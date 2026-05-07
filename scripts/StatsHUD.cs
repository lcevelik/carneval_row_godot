using Godot;

/// Top-left HUD: Might / Speed / Intellect bars + race/archetype label. CanvasLayer 11.
public partial class StatsHUD : Node2D
{
    private const float BarW     = 130f;
    private const float BarH     = 10f;
    private const float BarX     = 42f;
    private const float StartY   = 14f;
    private const float RowGap   = 22f;

    private readonly Color _mightCol     = new(0.85f, 0.22f, 0.18f);
    private readonly Color _speedCol     = new(0.28f, 0.78f, 0.35f);
    private readonly Color _intellectCol = new(0.30f, 0.52f, 0.90f);
    private readonly Color _bgCol        = new(0.06f, 0.04f, 0.02f, 0.72f);
    private readonly Color _borderCol    = new(0.40f, 0.30f, 0.12f, 0.80f);

    private Label _mightLbl     = null!;
    private Label _speedLbl     = null!;
    private Label _intellectLbl = null!;
    private Label _identityLbl  = null!;

    // Cached for _Draw
    private float _mightPct;
    private float _speedPct;
    private float _intellectPct;

    public override void _Ready()
    {
        _mightLbl     = MakeLabel(new Vector2(BarX + BarW + 6f, StartY - 1f),           new Color(0.90f, 0.35f, 0.28f));
        _speedLbl     = MakeLabel(new Vector2(BarX + BarW + 6f, StartY + RowGap - 1f),  new Color(0.35f, 0.88f, 0.42f));
        _intellectLbl = MakeLabel(new Vector2(BarX + BarW + 6f, StartY + RowGap * 2 - 1f), new Color(0.40f, 0.62f, 0.95f));

        _identityLbl = new Label();
        _identityLbl.AddThemeColorOverride("font_color", new Color(0.72f, 0.58f, 0.32f));
        _identityLbl.AddThemeFontSizeOverride("font_size", 10);
        _identityLbl.Position = new Vector2(BarX, StartY + RowGap * 3 + 2f);
        AddChild(_identityLbl);
    }

    private Label MakeLabel(Vector2 pos, Color color)
    {
        var l = new Label();
        l.AddThemeColorOverride("font_color", color);
        l.AddThemeFontSizeOverride("font_size", 10);
        l.Position = pos;
        AddChild(l);
        return l;
    }

    public override void _Process(double _delta)
    {
        if (!IsInsideTree()) return;
        var s = GameState.Instance.Stats;

        _mightPct     = s.MightMax     > 0 ? (float)s.MightCurrent     / s.MightMax     : 0f;
        _speedPct     = s.SpeedMax     > 0 ? (float)s.SpeedCurrent     / s.SpeedMax     : 0f;
        _intellectPct = s.IntellectMax > 0 ? (float)s.IntellectCurrent / s.IntellectMax : 0f;

        _mightLbl.Text     = $"{s.MightCurrent}/{s.MightMax}";
        _speedLbl.Text     = $"{s.SpeedCurrent}/{s.SpeedMax}";
        _intellectLbl.Text = $"{s.IntellectCurrent}/{s.IntellectMax}";

        _identityLbl.Text = $"Lv.{s.Level}  {s.Race} {s.Archetype}";

        QueueRedraw();
    }

    public override void _Draw()
    {
        // Panel background
        float panelW = BarX + BarW + 50f;
        float panelH = StartY + RowGap * 3 + 18f;
        DrawRect(new Rect2(6f, 6f, panelW, panelH), _bgCol);
        DrawRect(new Rect2(6f, 6f, panelW, panelH), _borderCol, false, 1f);

        DrawBar(StartY,           "M", _mightPct,     _mightCol);
        DrawBar(StartY + RowGap,  "S", _speedPct,     _speedCol);
        DrawBar(StartY + RowGap * 2, "I", _intellectPct, _intellectCol);
    }

    private void DrawBar(float y, string letter, float pct, Color fill)
    {
        // Letter
        DrawString(ThemeDB.FallbackFont, new Vector2(10f, y + 9f), letter,
                   HorizontalAlignment.Left, -1, 11,
                   new Color(0.80f, 0.72f, 0.50f));

        // Background track
        DrawRect(new Rect2(BarX, y, BarW, BarH), new Color(0.10f, 0.08f, 0.05f));

        // Fill
        float fillW = Mathf.Max(0f, BarW * Mathf.Clamp(pct, 0f, 1f));
        if (fillW > 0f)
            DrawRect(new Rect2(BarX, y, fillW, BarH), fill);

        // Border
        DrawRect(new Rect2(BarX, y, BarW, BarH), new Color(0.30f, 0.22f, 0.08f), false, 1f);
    }
}
