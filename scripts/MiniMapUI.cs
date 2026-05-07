using Godot;

/// Live minimap rendered in the top-right corner of the screen.
/// Redraws every frame — player dot tracks in real-time, NPCs and exits update
/// automatically as their scene-tree nodes change.
public partial class MiniMapUI : Node2D
{
    private const int Ts       = 3;   // minimap pixels per world tile
    private const int Border   = 3;   // panel border thickness
    private const int PadRight = 14;  // screen-edge padding (right)
    private const int PadTop   = 50;  // screen-edge padding (top, below journal button)
    private const int LabelH   = 14;  // height reserved for room label above map

    private string[] _grid    = System.Array.Empty<string>();
    private string   _roomName = "";
    private PlayerCharacter? _player;
    private Node?            _npcs;
    private Node?            _exits;
    private int _maxCols;

    // ── Called by SceneDirector on every room load ────────────
    public void SetRoom(string[] grid, string roomName,
                        PlayerCharacter player, Node npcs, Node exits)
    {
        _grid     = grid;
        _roomName = roomName;
        _player   = player;
        _npcs     = npcs;
        _exits    = exits;
        _maxCols  = 0;
        foreach (var row in grid) if (row.Length > _maxCols) _maxCols = row.Length;
        if (IsInsideTree()) QueueRedraw();
    }

    public override void _Process(double delta) { if (IsInsideTree()) QueueRedraw(); }

    // ── Drawing ───────────────────────────────────────────────
    public override void _Draw()
    {
        if (_grid.Length == 0 || _maxCols == 0) return;

        int mapW = _maxCols      * Ts;
        int mapH = _grid.Length  * Ts;
        int panelW = mapW + Border * 2;
        int panelH = mapH + Border * 2 + LabelH;

        var vp = GetViewport().GetVisibleRect();
        float sx = vp.Size.X - panelW - PadRight;   // left edge of panel
        float sy = PadTop;                            // top edge of panel
        float mx = sx + Border;                       // left edge of tile grid
        float my = sy + Border + LabelH;              // top edge of tile grid

        // ── Panel background ───────────────────────────────────
        DrawRect(new Rect2(sx, sy, panelW, panelH),
                 new Color(0.04f, 0.03f, 0.09f, 0.90f));

        // ── Border ─────────────────────────────────────────────
        var bc = new Color(0.35f, 0.26f, 0.52f);
        DrawRect(new Rect2(sx, sy, panelW, 1), bc);
        DrawRect(new Rect2(sx, sy + panelH - 1, panelW, 1), bc);
        DrawRect(new Rect2(sx, sy, 1, panelH), bc);
        DrawRect(new Rect2(sx + panelW - 1, sy, 1, panelH), bc);

        // ── Room label ─────────────────────────────────────────
        DrawString(ThemeDB.FallbackFont,
                   new Vector2(sx + Border + 2, sy + Border + LabelH - 3),
                   _roomName,
                   HorizontalAlignment.Left, panelW - Border * 2,
                   9, new Color(0.60f, 0.52f, 0.75f));

        // Thin divider under label
        DrawRect(new Rect2(sx + 1, sy + Border + LabelH, panelW - 2, 1),
                 new Color(0.28f, 0.20f, 0.42f));

        // ── Tile grid ──────────────────────────────────────────
        for (int row = 0; row < _grid.Length; row++)
            for (int col = 0; col < _grid[row].Length; col++)
                DrawRect(new Rect2(mx + col * Ts, my + row * Ts, Ts, Ts),
                         MapColor(_grid[row][col]));

        // ── Exit zone markers (small gold squares + destination label) ────
        if (_exits != null)
        {
            foreach (Node child in _exits.GetChildren())
            {
                if (child is not ExitZone ez) continue;
                float ex = mx + ez.Position.X / 32f * Ts;
                float ey = my + ez.Position.Y / 32f * Ts;
                DrawRect(new Rect2(ex - 1, ey - 1, Ts + 2, Ts + 2),
                         new Color(0.90f, 0.70f, 0.18f, 0.85f));
                if (!string.IsNullOrEmpty(ez.ExitLabel))
                {
                    // Place label to the right if room on right side; otherwise left
                    bool onRightHalf = ez.Position.X > _maxCols * 16f;
                    float lx = onRightHalf ? ex - 1 - 50f : ex + Ts + 3f;
                    DrawString(ThemeDB.FallbackFont,
                               new Vector2(lx, ey + Ts),
                               ez.ExitLabel,
                               HorizontalAlignment.Left, 60f,
                               7, new Color(0.85f, 0.72f, 0.30f, 0.90f));
                }
            }
        }

        // ── NPC dots ───────────────────────────────────────────
        if (_npcs != null)
        {
            foreach (Node child in _npcs.GetChildren())
            {
                if (child is not NpcCharacter npc) continue;
                float nx = mx + npc.Position.X / 32f * Ts + Ts * 0.5f;
                float ny = my + npc.Position.Y / 32f * Ts + Ts * 0.5f;
                bool  story = !string.IsNullOrEmpty(npc.DialogueId);
                DrawCircle(new Vector2(nx, ny), story ? 2.2f : 1.5f,
                           story ? new Color(0.45f, 0.80f, 1.00f)
                                 : new Color(0.45f, 0.45f, 0.55f, 0.7f));
            }
        }

        // ── Player dot (blinking) ──────────────────────────────
        if (_player != null)
        {
            float px = mx + _player.GlobalPosition.X / 32f * Ts;
            float py = my + _player.GlobalPosition.Y / 32f * Ts;
            bool  blink = (Time.GetTicksMsec() % 900) < 600;
            // Outer glow
            DrawCircle(new Vector2(px, py), 4f, new Color(1f, 0.90f, 0.35f, 0.25f));
            // Core dot
            if (blink)
                DrawCircle(new Vector2(px, py), 2.5f, new Color(1f, 0.95f, 0.50f));
            else
                DrawCircle(new Vector2(px, py), 2.5f, new Color(0.80f, 0.75f, 0.30f));
        }
    }

    // ── Tile colour mapping ───────────────────────────────────
    private static Color MapColor(char tile) => tile switch
    {
        '#'  => new Color(0.10f, 0.08f, 0.13f),   // wall
        '~'  => new Color(0.08f, 0.15f, 0.36f),   // water
        'q'  => new Color(0.11f, 0.18f, 0.28f),   // dock edge
        'r'  => new Color(0.26f, 0.15f, 0.11f),   // rug — warm tint
        'v'  => new Color(0.17f, 0.14f, 0.20f),   // rubble — floor-ish
        '.'  => new Color(0.17f, 0.14f, 0.21f),   // plain floor
        _    => new Color(0.28f, 0.22f, 0.33f),   // props (all collidable decor)
    };
}
