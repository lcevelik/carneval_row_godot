using Godot;
using System.Collections.Generic;

/// Bottom-right world map showing all 9 rooms, connections, visited state, and current location.
public partial class WorldMapUI : Node2D
{
    // ── Layout constants ──────────────────────────────────────
    private const float PanelW  = 148f;
    private const float PanelH  = 148f;
    private const float BoxW    = 32f;
    private const float BoxH    = 13f;
    private const float PadL    = 8f;   // left padding inside panel
    private const float PadT    = 16f;  // top padding (below "MAP" title)

    // ── Colors ────────────────────────────────────────────────
    private readonly Color _bgCol      = new(0.04f, 0.03f, 0.01f, 0.88f);
    private readonly Color _borderCol  = new(0.40f, 0.30f, 0.12f, 0.80f);
    private readonly Color _visitedFill= new(0.18f, 0.14f, 0.08f);
    private readonly Color _visitedBdr = new(0.45f, 0.35f, 0.18f);
    private readonly Color _currentFill= new(0.30f, 0.22f, 0.06f);
    private readonly Color _currentBdr = new(0.85f, 0.65f, 0.18f);
    private readonly Color _unknownFill= new(0.08f, 0.07f, 0.05f);
    private readonly Color _unknownBdr = new(0.20f, 0.16f, 0.08f);
    private readonly Color _lineCol    = new(0.30f, 0.24f, 0.10f, 0.60f);
    private readonly Color _visitedTxt = new(0.80f, 0.70f, 0.44f);
    private readonly Color _unknownTxt = new(0.28f, 0.23f, 0.14f);
    private readonly Color _currentTxt = new(1.00f, 0.88f, 0.50f);

    // ── Room node layout within the panel ────────────────────
    // Each entry: (RoomId, localX, localY, short label, visit flag)
    private record RoomNode(RoomScene.RoomId Id, float X, float Y, string Label, string VisitFlag);

    private static readonly RoomNode[] Nodes = new[]
    {
        new RoomNode(RoomScene.RoomId.Apartment,         PadL,          PadT,           "Apt",    "visited_Apartment"),
        new RoomNode(RoomScene.RoomId.CarnivalRow,       PadL + 42f,    PadT,           "Row",    "at_carnival_row"),
        new RoomNode(RoomScene.RoomId.Docklands,         PadL + 96f,    PadT,           "Dock",   "at_docklands"),
        new RoomNode(RoomScene.RoomId.Apothecary,        PadL + 42f,    PadT + 30f,     "Apo",    "at_apothecary"),
        new RoomNode(RoomScene.RoomId.BlackRow,          PadL + 42f,    PadT + 58f,     "BlkR",   "at_black_row"),
        new RoomNode(RoomScene.RoomId.Underneath,        PadL + 96f,    PadT + 58f,     "Und",    "at_underneath"),
        new RoomNode(RoomScene.RoomId.TetterbyHotel,     PadL + 42f,    PadT + 86f,     "Tet",    "at_tetterby"),
        new RoomNode(RoomScene.RoomId.FinistereCrossing, PadL + 42f,    PadT + 114f,    "Fin",    "at_finistere"),
        new RoomNode(RoomScene.RoomId.Precinct6,         PadL + 96f,    PadT + 114f,    "P6",     "at_precinct6"),
    };

    // Connections: pairs of RoomId indices into Nodes[]
    private static readonly (int A, int B)[] Edges = new[]
    {
        (0, 1), // Apartment ↔ CarnivalRow
        (1, 2), // CarnivalRow ↔ Docklands
        (1, 3), // CarnivalRow ↔ Apothecary
        (1, 4), // CarnivalRow ↔ BlackRow
        (1, 6), // CarnivalRow ↔ TetterbyHotel
        (4, 5), // BlackRow ↔ Underneath
        (6, 7), // TetterbyHotel ↔ FinistereCrossing
        (7, 8), // FinistereCrossing ↔ Precinct6
    };

    private static readonly Dictionary<RoomScene.RoomId, int> IdToIndex;

    static WorldMapUI()
    {
        IdToIndex = new Dictionary<RoomScene.RoomId, int>();
        for (int i = 0; i < Nodes.Length; i++)
            IdToIndex[Nodes[i].Id] = i;
    }

    private float _pollTimer;

    public override void _Process(double delta)
    {
        _pollTimer += (float)delta;
        if (_pollTimer >= 0.5f)
        {
            _pollTimer = 0f;
            QueueRedraw();
        }
    }

    public override void _Draw()
    {
        // Anchor to bottom-right: panel starts at (viewport_width - PanelW - 10, viewport_height - PanelH - 10)
        var vp   = GetViewport();
        if (vp == null) return;
        var size = vp.GetVisibleRect().Size;
        float ox = size.X - PanelW - 10f;
        float oy = size.Y - PanelH - 10f;

        // Background
        DrawRect(new Rect2(ox, oy, PanelW, PanelH), _bgCol);
        DrawRect(new Rect2(ox, oy, PanelW, PanelH), _borderCol, false, 1f);

        // Title
        DrawString(ThemeDB.FallbackFont, new Vector2(ox + 6f, oy + 11f),
                   "MAP", HorizontalAlignment.Left, -1, 9,
                   new Color(0.65f, 0.52f, 0.24f));

        var gs = GameState.Instance;
        var sd = SceneDirector.Instance;
        if (gs == null) return;

        RoomScene.RoomId current = sd != null ? sd.CurrentRoom : RoomScene.RoomId.Apartment;

        // Draw edges first (behind boxes)
        foreach (var (ai, bi) in Edges)
        {
            var na = Nodes[ai];
            var nb = Nodes[bi];
            bool aVis = gs.HasFlag(na.VisitFlag);
            bool bVis = gs.HasFlag(nb.VisitFlag);
            var col = (aVis || bVis) ? _lineCol : _unknownBdr;
            DrawLine(
                new Vector2(ox + na.X + BoxW / 2f, oy + na.Y + BoxH / 2f),
                new Vector2(ox + nb.X + BoxW / 2f, oy + nb.Y + BoxH / 2f),
                col, 1f
            );
        }

        // Draw room boxes
        foreach (var node in Nodes)
        {
            bool visited = gs.HasFlag(node.VisitFlag);
            bool isCurrent = node.Id == current;

            Color fill   = isCurrent ? _currentFill : (visited ? _visitedFill : _unknownFill);
            Color border = isCurrent ? _currentBdr  : (visited ? _visitedBdr  : _unknownBdr);
            Color txt    = isCurrent ? _currentTxt  : (visited ? _visitedTxt  : _unknownTxt);

            var rect = new Rect2(ox + node.X, oy + node.Y, BoxW, BoxH);
            DrawRect(rect, fill);
            DrawRect(rect, border, false, isCurrent ? 1.5f : 1f);

            // Current room pulsing dot
            if (isCurrent)
                DrawCircle(new Vector2(ox + node.X + 4f, oy + node.Y + BoxH / 2f), 2.5f, _currentBdr);

            float textX = isCurrent ? ox + node.X + 8f : ox + node.X + 4f;
            DrawString(ThemeDB.FallbackFont,
                       new Vector2(textX, oy + node.Y + 10f),
                       node.Label, HorizontalAlignment.Left, BoxW - 6f, 8, txt);
        }
    }
}
