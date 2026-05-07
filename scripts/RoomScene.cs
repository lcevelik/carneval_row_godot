using Godot;
using System.Collections.Generic;

/// Builds a walkable tile room from a char-grid definition.
/// Tile size = 32 px. Origin = top-left corner.
public partial class RoomScene : Node2D
{
    public const int TileSize = 32;

    public enum RoomId { Apartment, CarnivalRow, Docklands, BlackRow, Underneath }

    // ── Tile legend ───────────────────────────────────────────
    // COLLIDABLE (block movement):
    //   #  outer wall       B  bookcase       W  window
    //   D  desk             T  table          S  market stall
    //   L  lamp post        C  crate/barrel   P  pillar
    //   F  fountain basin   ~  water          H  hearth/fireplace
    //   O  brazier          M  map board      X  chest/trunk
    //   A  anchor           G  railing/fence
    // NON-COLLIDABLE (decorative floor):
    //   .  plain floor      r  rug            v  rubble/crack
    //   q  shallow water (dock edge, visual only)

    private static readonly Dictionary<RoomId, string[]> Grids = new()
    {
        // ── APARTMENT  24×17 ─────────────────────────────────
        // Cartographer's home: books, maps, warm hearth, scholar's clutter
        [RoomId.Apartment] = new[]
        {
            "########################",
            "#......................#",
            "#.BBBBBBB.......WWWWW..#",
            "#.BBBBBBB..MMMMM....H..#",
            "#..........MMMMM.......#",
            "#..DDDDD...............#",
            "#..DDDDD....rrrrrr.....#",
            "#..DDDDD....rrrrrr.....#",
            "#...........rrrrrr.....#",
            "#........TTTTT.........#",
            "#........TTTTT...rr....#",
            "#......................#",
            "#.BBBBB.......X....BB..#",
            "#.BBBBB................#",
            "#...OO.................#",
            "#......................#",
            "########################",
        },

        // ── CARNIVAL ROW  28×16 ──────────────────────────────
        // Night market: stall rows, lamp posts, central fountain, alley exits
        [RoomId.CarnivalRow] = new[]
        {
            "############################",
            "#..........................#",
            "#.L..SSS...SSS...SSS....L..#",
            "#....SSS...SSS...SSS.......#",
            "#..........................#",
            "#..........................#",
            "#.........FF.FF............#",
            "#.........FF.FF............#",
            "#..........................#",
            "#.L..SSS...SSS...SSS....L..#",
            "#....SSS...SSS...SSS.......#",
            "#..........................#",
            "#..........................#",
            "#..........................#",
            "#..........................#",
            "############################",
        },

        // ── DOCKLANDS  26×16 ─────────────────────────────────
        // Industrial waterfront: heavy crates, anchors, railing, river below
        [RoomId.Docklands] = new[]
        {
            "##########################",
            "#........................#",
            "#..CC.....CC.....CC......#",
            "#..CC..A..CC..A..CC......#",
            "#........GGG.GGG.........#",
            "#........................#",
            "#........................#",
            "#........................#",
            "qqqqqqqqqqqqqqqqqqqqqqqqqq",  // dock edge (visual only, non-blocking)
            "~~~~~~~~~~~~~~~~~~~~~~~~~~",  // river
            "~~~~~~~~~~~~~~~~~~~~~~~~~~",
            "#........................#",
            "#..CC.....P......CC......#",
            "#........................#",
            "#........................#",
            "##########################",
        },

        // ── BLACK ROW  24×16 ─────────────────────────────────
        // Rundown tenements: crumbling pillars, scattered debris, worn paths
        [RoomId.BlackRow] = new[]
        {
            "########################",
            "#......................#",
            "#.PP.....PP.....PP.....#",
            "#.....v................#",
            "#...........v..........#",
            "#.CC...............CC..#",
            "#.....vv...............#",
            "#......................#",
            "#........OO............#",
            "#.CC...............CC..#",
            "#.....v................#",
            "#..............vv......#",
            "#.PP.....PP.....PP.....#",
            "#......................#",
            "#......................#",
            "########################",
        },

        // ── UNDERNEATH  24×16 ────────────────────────────────
        // Ancient tunnel network: stone chambers, glowing braziers, hidden cache
        [RoomId.Underneath] = new[]
        {
            "########################",
            "#......................#",
            "#.####..####...####....#",
            "#.#..#..#..#...#..#....#",
            "#.#..#..#..#...#..#....#",
            "#.####..####...####....#",
            "#......................#",
            "#...O.......O.....O....#",
            "#......................#",
            "#......................#",
            "#.####..####...####....#",
            "#.#..#..#..#...#XXXX...#",
            "#.#..#..#..#...#..#....#",
            "#.####..####...####....#",
            "#......................#",
            "########################",
        },
    };

    public static readonly Dictionary<RoomId, Vector2> PlayerStart = new()
    {
        [RoomId.Apartment]   = new Vector2(9 * TileSize + TileSize / 2f,  8 * TileSize),
        [RoomId.CarnivalRow] = new Vector2(4 * TileSize + TileSize / 2f,  7 * TileSize),
        [RoomId.Docklands]   = new Vector2(4 * TileSize + TileSize / 2f,  6 * TileSize),
        [RoomId.BlackRow]    = new Vector2(4 * TileSize + TileSize / 2f,  7 * TileSize),
        [RoomId.Underneath]  = new Vector2(4 * TileSize + TileSize / 2f,  9 * TileSize),
    };

    // ── Room-specific colours ─────────────────────────────────
    private static readonly Dictionary<RoomId, (Color floor, Color wall, Color accent)> Palette = new()
    {
        [RoomId.Apartment]   = (new Color(0.28f, 0.20f, 0.14f), new Color(0.18f, 0.12f, 0.08f), new Color(0.55f, 0.38f, 0.20f)),
        [RoomId.CarnivalRow] = (new Color(0.12f, 0.10f, 0.18f), new Color(0.08f, 0.06f, 0.12f), new Color(0.60f, 0.42f, 0.10f)),
        [RoomId.Docklands]   = (new Color(0.20f, 0.22f, 0.24f), new Color(0.12f, 0.13f, 0.15f), new Color(0.32f, 0.36f, 0.44f)),
        [RoomId.BlackRow]    = (new Color(0.14f, 0.12f, 0.16f), new Color(0.08f, 0.07f, 0.10f), new Color(0.28f, 0.20f, 0.30f)),
        [RoomId.Underneath]  = (new Color(0.07f, 0.08f, 0.12f), new Color(0.03f, 0.03f, 0.06f), new Color(0.55f, 0.38f, 0.08f)),
    };

    // ── Public state read by SceneDirector ────────────────────
    public int RoomWidthPx  { get; private set; }
    public int RoomHeightPx { get; private set; }
    public string[] GetGrid() => _grid;

    private RoomId _id;
    private string[] _grid = System.Array.Empty<string>();
    private Color _floorColor;
    private Color _wallColor;
    private Color _accentColor;
    private float _animTime;
    private bool _hasAnimatedTiles;

    public void LoadRoom(RoomId id)
    {
        _id = id;
        _grid = Grids[id];
        (_floorColor, _wallColor, _accentColor) = Palette[id];

        RoomHeightPx = _grid.Length * TileSize;
        int maxWidth = 0;
        foreach (var row in _grid) if (row.Length > maxWidth) maxWidth = row.Length;
        RoomWidthPx = maxWidth * TileSize;

        _hasAnimatedTiles = false;
        foreach (var r in _grid)
            foreach (var c in r)
                if (c == 'H' || c == 'O' || c == '~') { _hasAnimatedTiles = true; break; }

        foreach (Node c in GetChildren()) c.QueueFree();
        BuildCollision();
        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        if (!_hasAnimatedTiles || !IsInsideTree()) return;
        _animTime += (float)delta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_grid.Length == 0) return;
        for (int row = 0; row < _grid.Length; row++)
            for (int col = 0; col < _grid[row].Length; col++)
                DrawTile(new Rect2(col * TileSize, row * TileSize, TileSize, TileSize),
                         _grid[row][col], row, col);
    }

    private void DrawTile(Rect2 rect, char tile, int row, int col)
    {
        var pos = rect.Position;
        float cx = pos.X + TileSize / 2f;
        float cy = pos.Y + TileSize / 2f;

        switch (tile)
        {
            // ── Structural ─────────────────────────────────
            case '#':
                DrawRect(rect, _wallColor);
                DrawRect(new Rect2(pos.X, pos.Y, TileSize, 2), _wallColor * 1.5f);
                DrawRect(new Rect2(pos.X, pos.Y, 2, TileSize), _wallColor * 1.3f);
                break;

            case '.':
                DrawRect(rect, _floorColor);
                DrawRect(new Rect2(pos.X, pos.Y, TileSize, 1), _floorColor * 0.72f);
                DrawRect(new Rect2(pos.X, pos.Y, 1, TileSize), _floorColor * 0.72f);
                break;

            case '~':
                DrawRect(rect, new Color(0.10f, 0.18f, 0.34f));
                float wPhase  = _animTime * 1.4f + col * 0.45f + row * 0.3f;
                float wOff1   = Mathf.Sin(wPhase) * 2.2f;
                float wOff2   = Mathf.Sin(wPhase + 1.9f) * 2.0f;
                float wAlpha  = Mathf.Sin(_animTime * 2.0f + col * 0.8f) * 0.12f + 0.48f;
                DrawLine(new Vector2(pos.X + 4,  cy - 4 + wOff1), new Vector2(pos.X + 22, cy - 4 + wOff1),
                         new Color(0.30f, 0.50f, 0.68f, wAlpha), 1f);
                DrawLine(new Vector2(pos.X + 8,  cy + 4 + wOff2), new Vector2(pos.X + 26, cy + 4 + wOff2),
                         new Color(0.25f, 0.44f, 0.62f, wAlpha * 0.75f), 1f);
                break;

            case 'q': // dock edge — shallow water visual, not blocking
                DrawRect(rect, new Color(0.14f, 0.22f, 0.30f));
                DrawLine(new Vector2(pos.X + 2, cy), new Vector2(pos.X + 28, cy),
                         new Color(0.30f, 0.50f, 0.65f, 0.4f), 1.5f);
                break;

            // ── Furniture / props ──────────────────────────
            case 'B': // Bookcase
                DrawRect(rect, _floorColor);
                DrawRect(new Rect2(pos.X + 2, pos.Y + 2, TileSize - 4, TileSize - 4),
                         new Color(0.32f, 0.20f, 0.09f));
                for (int i = 0; i < 5; i++)
                    DrawRect(new Rect2(pos.X + 3 + i * 5, pos.Y + 5, 3, TileSize - 12),
                             new Color(0.35f + i * 0.12f, 0.18f + i * 0.05f, 0.05f + i * 0.03f));
                DrawRect(new Rect2(pos.X + 2, pos.Y + TileSize - 8, TileSize - 4, 3),
                         new Color(0.22f, 0.14f, 0.06f));
                break;

            case 'W': // Window
                DrawRect(rect, _wallColor);
                DrawRect(new Rect2(pos.X + 4, pos.Y + 4, TileSize - 8, TileSize - 8),
                         new Color(0.15f, 0.18f, 0.28f));
                DrawRect(new Rect2(pos.X + 4, pos.Y + TileSize / 2 - 1, TileSize - 8, 2),
                         new Color(0.50f, 0.44f, 0.32f));
                DrawRect(new Rect2(pos.X + TileSize / 2 - 1, pos.Y + 4, 2, TileSize - 8),
                         new Color(0.50f, 0.44f, 0.32f));
                // Moonlight tint
                DrawRect(new Rect2(pos.X + 5, pos.Y + 5, TileSize - 10, TileSize / 2 - 4),
                         new Color(0.60f, 0.65f, 0.80f, 0.15f));
                break;

            case 'D': // Desk
                DrawRect(rect, _floorColor);
                DrawRect(new Rect2(pos.X + 2, pos.Y + 6, TileSize - 4, TileSize - 10),
                         new Color(0.42f, 0.28f, 0.12f));
                // Paper on desk
                DrawRect(new Rect2(pos.X + 5, pos.Y + 8, 10, 8),
                         new Color(0.88f, 0.84f, 0.72f));
                DrawLine(new Vector2(pos.X + 6, pos.Y + 10), new Vector2(pos.X + 13, pos.Y + 10),
                         new Color(0.40f, 0.30f, 0.15f), 0.7f);
                DrawLine(new Vector2(pos.X + 6, pos.Y + 12), new Vector2(pos.X + 13, pos.Y + 12),
                         new Color(0.40f, 0.30f, 0.15f), 0.7f);
                break;

            case 'T': // Table
                DrawRect(rect, _floorColor);
                DrawRect(new Rect2(pos.X + 3, pos.Y + 10, TileSize - 6, TileSize - 14),
                         new Color(0.40f, 0.26f, 0.12f));
                // Legs
                DrawRect(new Rect2(pos.X + 3,          pos.Y + TileSize - 6, 3, 6), new Color(0.28f, 0.18f, 0.08f));
                DrawRect(new Rect2(pos.X + TileSize - 6, pos.Y + TileSize - 6, 3, 6), new Color(0.28f, 0.18f, 0.08f));
                break;

            case 'S': // Market stall
                DrawRect(rect, _floorColor);
                DrawRect(new Rect2(pos.X + 2, pos.Y + 4, TileSize - 4, TileSize - 8),
                         new Color(0.50f, 0.32f, 0.12f));
                // Striped awning
                DrawRect(new Rect2(pos.X, pos.Y, TileSize, 7), new Color(0.65f, 0.14f, 0.10f));
                DrawRect(new Rect2(pos.X + 5, pos.Y, 5, 7), new Color(0.80f, 0.68f, 0.10f));
                DrawRect(new Rect2(pos.X + 16, pos.Y, 5, 7), new Color(0.80f, 0.68f, 0.10f));
                break;

            case 'L': // Lamp post
                DrawRect(rect, _floorColor);
                DrawRect(new Rect2(cx - 2, pos.Y + 8, 4, TileSize - 8), new Color(0.28f, 0.24f, 0.16f));
                DrawCircle(new Vector2(cx, pos.Y + 8), 7f, new Color(0.88f, 0.75f, 0.28f, 0.95f));
                DrawCircle(new Vector2(cx, pos.Y + 8), 13f, new Color(0.85f, 0.68f, 0.18f, 0.18f));
                DrawCircle(new Vector2(cx, pos.Y + 8), 20f, new Color(0.80f, 0.60f, 0.10f, 0.07f));
                break;

            case 'C': // Crate / barrel
                DrawRect(rect, _floorColor);
                DrawRect(new Rect2(pos.X + 4, pos.Y + 4, TileSize - 8, TileSize - 8),
                         new Color(0.44f, 0.30f, 0.14f));
                DrawRect(new Rect2(pos.X + 4, pos.Y + TileSize / 2 - 1, TileSize - 8, 2),
                         new Color(0.24f, 0.16f, 0.06f));
                DrawRect(new Rect2(pos.X + TileSize / 2 - 1, pos.Y + 4, 2, TileSize - 8),
                         new Color(0.24f, 0.16f, 0.06f));
                break;

            case 'P': // Pillar
                DrawRect(rect, _floorColor);
                DrawCircle(new Vector2(cx, cy), TileSize / 2f - 2f, _wallColor * 1.5f);
                DrawCircle(new Vector2(cx, cy), TileSize / 2f - 5f, _wallColor * 1.2f);
                // Capital line at top
                DrawRect(new Rect2(pos.X + 2, pos.Y + 2, TileSize - 4, 3), _wallColor * 1.8f);
                break;

            case 'F': // Fountain basin
                DrawRect(rect, _floorColor);
                DrawCircle(new Vector2(cx, cy), TileSize / 2f - 2f, new Color(0.10f, 0.16f, 0.30f));
                DrawCircle(new Vector2(cx, cy), TileSize / 4f, new Color(0.22f, 0.40f, 0.65f, 0.8f));
                DrawCircle(new Vector2(cx, cy), 4f, new Color(0.55f, 0.75f, 0.95f, 0.7f));
                break;

            // ── New decorative & structural tiles ──────────
            case 'H': // Hearth / fireplace
                DrawRect(rect, _wallColor);
                DrawRect(new Rect2(pos.X + 2, pos.Y + 2, TileSize - 4, TileSize - 4),
                         new Color(0.30f, 0.24f, 0.18f));
                DrawRect(new Rect2(pos.X + 7, pos.Y + 10, TileSize - 14, TileSize - 14),
                         new Color(0.10f, 0.06f, 0.04f));
                {   // animated flames
                    float hf1 = Mathf.Sin(_animTime * 7.3f) * 0.5f + 0.5f;
                    float hf2 = Mathf.Sin(_animTime * 9.1f + 1.6f) * 0.5f + 0.5f;
                    float hf3 = Mathf.Sin(_animTime * 6.7f + 3.1f) * 0.5f + 0.5f;
                    DrawCircle(new Vector2(cx - 4, pos.Y + 20 - hf1 * 3f),
                               4f + hf2 * 2f, new Color(0.95f, 0.52f + hf1 * 0.22f, 0.05f, 0.72f + hf3 * 0.2f));
                    DrawCircle(new Vector2(cx + 4, pos.Y + 22 - hf2 * 2.5f),
                               3f + hf1 * 2f, new Color(0.95f, 0.28f + hf2 * 0.28f, 0.05f, 0.72f + hf1 * 0.2f));
                    DrawCircle(new Vector2(cx, pos.Y + 18 - hf3 * 4f),
                               3f + hf3 * 2.5f, new Color(1.0f, 0.78f + hf2 * 0.14f, 0.10f + hf1 * 0.2f, 0.82f + hf2 * 0.12f));
                    DrawCircle(new Vector2(cx, pos.Y + TileSize + 8),
                               15f + hf1 * 5f, new Color(0.85f, 0.45f, 0.05f, 0.05f + hf2 * 0.04f));
                }
                break;

            case 'O': // Brazier / standing lamp
                DrawRect(rect, _floorColor);
                DrawLine(new Vector2(cx, pos.Y + 14), new Vector2(pos.X + 6, pos.Y + TileSize - 2),
                         new Color(0.28f, 0.22f, 0.14f), 1.5f);
                DrawLine(new Vector2(cx, pos.Y + 14), new Vector2(pos.X + TileSize - 6, pos.Y + TileSize - 2),
                         new Color(0.28f, 0.22f, 0.14f), 1.5f);
                DrawLine(new Vector2(cx, pos.Y + 14), new Vector2(cx, pos.Y + TileSize - 2),
                         new Color(0.28f, 0.22f, 0.14f), 1.5f);
                DrawRect(new Rect2(pos.X + 8, pos.Y + 8, TileSize - 16, 8),
                         new Color(0.32f, 0.26f, 0.18f));
                {   // animated flame — offset each brazier by col so they flicker independently
                    float of1 = Mathf.Sin(_animTime * 8.2f + col * 1.3f) * 0.5f + 0.5f;
                    float of2 = Mathf.Sin(_animTime * 10.5f + col * 2.1f + 2.0f) * 0.5f + 0.5f;
                    DrawCircle(new Vector2(cx + of1 * 2f - 1f, pos.Y + 8 - of2 * 2f),
                               5f + of1 * 1.5f, new Color(0.95f, 0.60f + of2 * 0.22f, 0.08f, 0.82f + of1 * 0.12f));
                    DrawCircle(new Vector2(cx, pos.Y + 6 - of2 * 3f),
                               3f + of2 * 1.5f, new Color(1.0f, 0.86f + of1 * 0.10f, 0.28f, 0.78f + of2 * 0.15f));
                    DrawCircle(new Vector2(cx, pos.Y + 8),
                               14f + of1 * 4f, new Color(0.90f, 0.55f, 0.05f, 0.08f + of2 * 0.05f));
                }
                break;

            case 'M': // Map board / notice board
                DrawRect(rect, _floorColor);
                // Frame
                DrawRect(new Rect2(pos.X + 3, pos.Y + 2, TileSize - 6, TileSize - 6),
                         new Color(0.38f, 0.24f, 0.10f));
                // Paper surface
                DrawRect(new Rect2(pos.X + 5, pos.Y + 4, TileSize - 10, TileSize - 10),
                         new Color(0.82f, 0.76f, 0.62f));
                // Map lines
                DrawLine(new Vector2(pos.X + 7, pos.Y + 8),  new Vector2(pos.X + 25, pos.Y + 14),
                         new Color(0.30f, 0.22f, 0.10f), 0.8f);
                DrawLine(new Vector2(pos.X + 7, pos.Y + 14), new Vector2(pos.X + 18, pos.Y + 20),
                         new Color(0.30f, 0.22f, 0.10f), 0.8f);
                DrawLine(new Vector2(pos.X + 18, pos.Y + 8), new Vector2(pos.X + 25, pos.Y + 22),
                         new Color(0.30f, 0.22f, 0.10f), 0.8f);
                DrawCircle(new Vector2(pos.X + 14, pos.Y + 16), 2.5f,
                           new Color(0.75f, 0.15f, 0.10f));  // pin
                break;

            case 'X': // Chest / trunk
                DrawRect(rect, _floorColor);
                // Body
                DrawRect(new Rect2(pos.X + 3, pos.Y + 8, TileSize - 6, TileSize - 12),
                         new Color(0.38f, 0.24f, 0.10f));
                // Lid
                DrawRect(new Rect2(pos.X + 3, pos.Y + 4, TileSize - 6, 6),
                         new Color(0.48f, 0.32f, 0.14f));
                // Metal bands
                DrawRect(new Rect2(pos.X + 3, pos.Y + 8, TileSize - 6, 2),
                         new Color(0.48f, 0.38f, 0.20f));
                DrawRect(new Rect2(pos.X + 3, pos.Y + TileSize - 6, TileSize - 6, 2),
                         new Color(0.48f, 0.38f, 0.20f));
                // Latch
                DrawRect(new Rect2(cx - 3, pos.Y + 6, 6, 4), new Color(0.60f, 0.50f, 0.25f));
                break;

            case 'A': // Anchor (docklands)
                DrawRect(rect, _floorColor);
                // Ring
                DrawCircle(new Vector2(cx, pos.Y + 6), 5f, new Color(0.48f, 0.50f, 0.52f));
                DrawCircle(new Vector2(cx, pos.Y + 6), 3f, _floorColor);
                // Shaft
                DrawRect(new Rect2(cx - 2, pos.Y + 6, 4, TileSize - 12), new Color(0.42f, 0.44f, 0.46f));
                // Flukes
                DrawLine(new Vector2(cx, pos.Y + TileSize - 8),
                         new Vector2(pos.X + 6, pos.Y + TileSize - 3),
                         new Color(0.42f, 0.44f, 0.46f), 3f);
                DrawLine(new Vector2(cx, pos.Y + TileSize - 8),
                         new Vector2(pos.X + TileSize - 6, pos.Y + TileSize - 3),
                         new Color(0.42f, 0.44f, 0.46f), 3f);
                // Stock (crossbar)
                DrawRect(new Rect2(pos.X + 5, pos.Y + 10, TileSize - 10, 3), new Color(0.42f, 0.44f, 0.46f));
                break;

            case 'G': // Railing / fence
                DrawRect(rect, _floorColor);
                DrawRect(new Rect2(pos.X, pos.Y + TileSize / 2 - 2, TileSize, 4),
                         new Color(0.32f, 0.28f, 0.20f));
                for (int i = 0; i < 4; i++)
                    DrawRect(new Rect2(pos.X + 3 + i * 8, pos.Y + 4, 3, TileSize - 8),
                             new Color(0.28f, 0.24f, 0.16f));
                break;

            case 'r': // Rug (non-collidable floor)
                DrawRect(rect, _floorColor);
                var rugBase = _accentColor * 0.55f;
                rugBase.A = 1f;
                DrawRect(new Rect2(pos.X + 2, pos.Y + 2, TileSize - 4, TileSize - 4), rugBase);
                // Border
                DrawRect(new Rect2(pos.X + 2, pos.Y + 2, TileSize - 4, 2), _accentColor * 0.80f);
                DrawRect(new Rect2(pos.X + 2, pos.Y + TileSize - 4, TileSize - 4, 2), _accentColor * 0.80f);
                DrawRect(new Rect2(pos.X + 2, pos.Y + 2, 2, TileSize - 4), _accentColor * 0.80f);
                DrawRect(new Rect2(pos.X + TileSize - 4, pos.Y + 2, 2, TileSize - 4), _accentColor * 0.80f);
                // Inner diamond
                DrawCircle(new Vector2(cx, cy), 4f, _accentColor * 0.90f);
                break;

            case 'v': // Rubble / crack (non-collidable)
                DrawRect(rect, _floorColor);
                DrawLine(new Vector2(pos.X + 6,  pos.Y + 12), new Vector2(pos.X + 14, pos.Y + 22),
                         new Color(0.06f, 0.05f, 0.08f, 0.7f), 1.2f);
                DrawLine(new Vector2(pos.X + 14, pos.Y + 22), new Vector2(pos.X + 22, pos.Y + 18),
                         new Color(0.06f, 0.05f, 0.08f, 0.7f), 1.2f);
                DrawLine(new Vector2(pos.X + 10, pos.Y + 8),  new Vector2(pos.X + 18, pos.Y + 16),
                         new Color(0.06f, 0.05f, 0.08f, 0.5f), 0.8f);
                break;

            default:
                DrawRect(rect, _floorColor);
                break;
        }
    }

    // ── Collision ─────────────────────────────────────────────
    private static readonly HashSet<char> CollidableTiles = new()
        { '#', 'B', 'W', 'D', 'T', 'S', 'L', 'C', 'P', 'F', '~',
          'H', 'O', 'M', 'X', 'A', 'G' };

    private void BuildCollision()
    {
        for (int row = 0; row < _grid.Length; row++)
        {
            int col = 0;
            while (col < _grid[row].Length)
            {
                char tile = _grid[row][col];
                if (CollidableTiles.Contains(tile))
                {
                    int start = col;
                    while (col < _grid[row].Length && CollidableTiles.Contains(_grid[row][col])) col++;
                    int width = col - start;

                    var body  = new StaticBody2D();
                    var shape = new CollisionShape2D();
                    var box   = new RectangleShape2D();
                    box.Size  = new Vector2(width * TileSize, TileSize);
                    shape.Shape    = box;
                    shape.Position = new Vector2(start * TileSize + width * TileSize / 2f,
                                                  row   * TileSize + TileSize / 2f);
                    body.AddChild(shape);
                    AddChild(body);
                }
                else col++;
            }
        }
    }
}
