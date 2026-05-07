using Godot;
using System.Collections.Generic;

/// Builds a walkable tile room from a char-grid definition.
/// Tile size = 32 px. Origin = top-left corner.
/// Three-pass rendering: (1) floor base + texture, (2) light halos, (3) props.
public partial class RoomScene : Node2D
{
    public const int TileSize = 32;

    public enum RoomId { Apartment, CarnivalRow, Docklands, BlackRow, Underneath,
                         Apothecary, TetterbyHotel, FinistereCrossing, Precinct6 }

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
            "qqqqqqqqqqqqqqqqqqqqqqqqqq",
            "~~~~~~~~~~~~~~~~~~~~~~~~~~",
            "~~~~~~~~~~~~~~~~~~~~~~~~~~",
            "#........................#",
            "#..CC.....P......CC......#",
            "#........................#",
            "#........................#",
            "##########################",
        },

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

        // ── New rooms ─────────────────────────────────────────

        [RoomId.Apothecary] = new[]
        {
            "##################",
            "#................#",
            "#.CCCCCCCCCCCCC..#",
            "#.CCCCCCCCCCCCC..#",
            "#................#",
            "#....TTTTTT......#",
            "#....TTTTTT.OO...#",
            "#....TTTTTT......#",
            "#................#",
            "#...rrrrrrrr.....#",
            "#...rrrrrrrr.....#",
            "#...H............#",
            "#...DDDDD........#",
            "#...DDDDD........#",
            "#................#",
            "##################",
        },

        [RoomId.TetterbyHotel] = new[]
        {
            "##############################",
            "#............................#",
            "#.PP...............PP........#",
            "#....rrrrrrrrrrrrr...........#",
            "#....rrrrrrrrrrrrr...........#",
            "#....rrrrrrrrrrrrr...........#",
            "#............................#",
            "#.L..TTTTTT.....TTTTTT...L..#",
            "#....TTTTTT.....TTTTTT.......#",
            "#............................#",
            "#............................#",
            "#.PP...............PP........#",
            "#............................#",
            "#............................#",
            "##############################",
        },

        [RoomId.FinistereCrossing] = new[]
        {
            "##############################",
            "#............................#",
            "#.PP....PP....PP....PP.......#",
            "#............................#",
            "#.........FFFFF..............#",
            "#.........FFFFF..............#",
            "#............................#",
            "#.L.......................L..#",
            "#............................#",
            "#.CC....CC....CC....CC.......#",
            "#............................#",
            "#............................#",
            "#............................#",
            "##############################",
        },

        [RoomId.Precinct6] = new[]
        {
            "######################",
            "#....................#",
            "#.MMMMM....MMMMM.....#",
            "#....................#",
            "#.DDDDD....DDDDD.....#",
            "#.DDDDD....DDDDD.....#",
            "#....................#",
            "#....GGGGGGGGG.......#",
            "#....................#",
            "#.BBBBB....BBBBB.....#",
            "#....................#",
            "#.XXXXX....XXXXX.....#",
            "#....................#",
            "######################",
        },
    };

    public static readonly Dictionary<RoomId, Vector2> PlayerStart = new()
    {
        [RoomId.Apartment]          = new Vector2(9 * TileSize + TileSize / 2f,  8 * TileSize),
        [RoomId.CarnivalRow]        = new Vector2(4 * TileSize + TileSize / 2f,  7 * TileSize),
        [RoomId.Docklands]          = new Vector2(4 * TileSize + TileSize / 2f,  6 * TileSize),
        [RoomId.BlackRow]           = new Vector2(4 * TileSize + TileSize / 2f,  7 * TileSize),
        [RoomId.Underneath]         = new Vector2(4 * TileSize + TileSize / 2f,  9 * TileSize),
        [RoomId.Apothecary]         = new Vector2(8 * TileSize + TileSize / 2f, 10 * TileSize),
        [RoomId.TetterbyHotel]      = new Vector2(8 * TileSize + TileSize / 2f,  7 * TileSize),
        [RoomId.FinistereCrossing]  = new Vector2(8 * TileSize + TileSize / 2f,  7 * TileSize),
        [RoomId.Precinct6]          = new Vector2(8 * TileSize + TileSize / 2f,  7 * TileSize),
    };

    // ── Reference-accurate palettes ───────────────────────────
    // floor = dark wet cobblestone, wall = reddish-brown brick, accent = glow colour
    private static readonly Dictionary<RoomId, (Color floor, Color wall, Color accent)> Palette = new()
    {
        [RoomId.Apartment]          = (new Color(0.08f, 0.06f, 0.04f), new Color(0.18f, 0.10f, 0.06f), new Color(0.75f, 0.50f, 0.22f)),
        [RoomId.CarnivalRow]        = (new Color(0.06f, 0.07f, 0.10f), new Color(0.20f, 0.11f, 0.06f), new Color(0.78f, 0.60f, 0.22f)),
        [RoomId.Docklands]          = (new Color(0.07f, 0.08f, 0.10f), new Color(0.12f, 0.10f, 0.08f), new Color(0.28f, 0.35f, 0.48f)),
        [RoomId.BlackRow]           = (new Color(0.05f, 0.04f, 0.06f), new Color(0.14f, 0.07f, 0.04f), new Color(0.22f, 0.16f, 0.28f)),
        [RoomId.Underneath]         = (new Color(0.03f, 0.04f, 0.06f), new Color(0.10f, 0.08f, 0.06f), new Color(0.60f, 0.38f, 0.08f)),
        // New rooms
        [RoomId.Apothecary]         = (new Color(0.06f, 0.05f, 0.03f), new Color(0.16f, 0.09f, 0.05f), new Color(0.50f, 0.72f, 0.30f)),
        [RoomId.TetterbyHotel]      = (new Color(0.07f, 0.04f, 0.04f), new Color(0.18f, 0.08f, 0.05f), new Color(0.80f, 0.22f, 0.18f)),
        [RoomId.FinistereCrossing]  = (new Color(0.10f, 0.09f, 0.08f), new Color(0.22f, 0.20f, 0.18f), new Color(0.70f, 0.65f, 0.48f)),
        [RoomId.Precinct6]          = (new Color(0.06f, 0.07f, 0.08f), new Color(0.12f, 0.12f, 0.15f), new Color(0.32f, 0.40f, 0.55f)),
    };

    public int RoomWidthPx  { get; private set; }
    public int RoomHeightPx { get; private set; }
    public string[] GetGrid() => _grid;

    private static readonly Dictionary<RoomId, string> BgAsset = new()
    {
        [RoomId.Apartment]         = "room_apartment",
        [RoomId.CarnivalRow]       = "room_market",
        [RoomId.Docklands]         = "room_docks",
        [RoomId.BlackRow]          = "room_blackrow",
        [RoomId.Underneath]        = "room_underneath",
        [RoomId.Apothecary]        = "room_apothecary",
        [RoomId.TetterbyHotel]     = "room_tetterby",
        [RoomId.FinistereCrossing] = "room_finistere",
        [RoomId.Precinct6]         = "room_precinct6",
    };

    private RoomId      _id;
    private string[]    _grid = System.Array.Empty<string>();
    private Color       _floorColor;
    private Color       _wallColor;
    private Color       _accentColor;
    private float       _animTime;
    private bool        _hasAnimatedTiles;
    private Texture2D?  _bgTexture;

    private static Texture2D? TryLoadTexture(string assetName)
    {
        // GlobalizePath converts res:// → absolute path, bypassing Godot's import cache
        var absPath = ProjectSettings.GlobalizePath($"res://assets/generated/{assetName}.png");
        try
        {
            var img = Image.LoadFromFile(absPath);
            if (img != null) return ImageTexture.CreateFromImage(img);
        }
        catch { }
        return null;
    }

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

        _bgTexture = BgAsset.TryGetValue(id, out var assetName) ? TryLoadTexture(assetName) : null;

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

    // ── Three-pass draw ───────────────────────────────────────
    public override void _Draw()
    {
        if (_grid.Length == 0) return;

        if (_bgTexture != null)
        {
            // Image background: stretch generated art to fill the room
            DrawTextureRect(_bgTexture, new Rect2(0, 0, RoomWidthPx, RoomHeightPx), false);
            // Dark overlay to keep text/UI readable and preserve atmosphere
            DrawRect(new Rect2(0, 0, RoomWidthPx, RoomHeightPx), new Color(0f, 0f, 0f, 0.28f));
        }
        else
        {
            // Pass 1: flat base + stone texture for every tile (procedural fallback)
            for (int row = 0; row < _grid.Length; row++)
                for (int col = 0; col < _grid[row].Length; col++)
                    DrawFloorBase(col, row, _grid[row][col]);
        }

        // Pass 2: light halos bleed across adjacent tiles (always rendered)
        for (int row = 0; row < _grid.Length; row++)
            for (int col = 0; col < _grid[row].Length; col++)
                DrawLightHalo(col, row, _grid[row][col]);

        // Pass 3: prop details on top (always rendered — collision objects, animated elements)
        for (int row = 0; row < _grid.Length; row++)
            for (int col = 0; col < _grid[row].Length; col++)
                DrawProp(new Rect2(col * TileSize, row * TileSize, TileSize, TileSize),
                         _grid[row][col], row, col);
    }

    // ── Pass 1: floor / wall base + texture ──────────────────
    private void DrawFloorBase(int col, int row, char tile)
    {
        float x = col * TileSize, y = row * TileSize;
        var rect = new Rect2(x, y, TileSize, TileSize);

        if (tile == '#')
        {
            DrawRect(rect, _wallColor);
            // Darker mortar grooves between bricks (reference shows dark lines, not lighter)
            var mortar = new Color(_wallColor.R * 0.55f, _wallColor.G * 0.55f, _wallColor.B * 0.55f, 0.65f);
            for (int i = 8; i < TileSize; i += 8)
                DrawLine(new Vector2(x, y + i), new Vector2(x + TileSize, y + i), mortar, 0.7f);
            // Staggered vertical mortar (running-bond brick pattern)
            int stagger = (row % 2 == 0) ? 0 : 16;
            if (stagger + 16 <= TileSize)
                DrawLine(new Vector2(x + stagger + 16, y), new Vector2(x + stagger + 16, y + 8), mortar, 0.7f);
            // Top-edge lit highlight (light source from above)
            DrawRect(new Rect2(x, y, TileSize, 1.5f),
                     new Color(_wallColor.R * 1.5f, _wallColor.G * 1.5f, _wallColor.B * 1.5f, 0.60f));
        }
        else if (tile == '~')
        {
            DrawRect(rect, new Color(0.05f, 0.10f, 0.20f));
        }
        else if (tile == 'q')
        {
            DrawRect(rect, new Color(0.07f, 0.12f, 0.20f));
        }
        else
        {
            // Regular floor — cobblestone grid
            DrawRect(rect, _floorColor);
            var joint = new Color(_floorColor.R * 0.48f, _floorColor.G * 0.48f, _floorColor.B * 0.48f, 0.55f);
            DrawLine(new Vector2(x + 16, y), new Vector2(x + 16, y + TileSize), joint, 0.6f);
            DrawLine(new Vector2(x, y + 16), new Vector2(x + TileSize, y + 16), joint, 0.6f);
        }
    }

    // ── Pass 2: atmospheric light halos ───────────────────────
    private void DrawLightHalo(int col, int row, char tile)
    {
        float cx = col * TileSize + TileSize * 0.5f;
        float cy = row * TileSize + TileSize * 0.5f;

        switch (tile)
        {
            case 'L': // Gas lamp — large warm amber pool
                DrawCircle(new Vector2(cx, cy + 12f), 135f, new Color(0.75f, 0.50f, 0.08f, 0.033f));
                DrawCircle(new Vector2(cx, cy + 12f),  82f, new Color(0.82f, 0.58f, 0.12f, 0.058f));
                DrawCircle(new Vector2(cx, cy + 12f),  46f, new Color(0.88f, 0.65f, 0.18f, 0.105f));
                DrawCircle(new Vector2(cx, cy + 12f),  22f, new Color(0.94f, 0.76f, 0.28f, 0.175f));
                break;

            case 'O': // Brazier — flickering warm halo
            {
                float of1 = Mathf.Sin(_animTime * 8.2f  + col * 1.3f) * 0.5f + 0.5f;
                float of2 = Mathf.Sin(_animTime * 10.5f + col * 2.1f + 2.0f) * 0.5f + 0.5f;
                DrawCircle(new Vector2(cx, cy - 10f), 55f + of1 * 8f, new Color(0.82f, 0.45f, 0.06f, 0.048f + of2 * 0.022f));
                DrawCircle(new Vector2(cx, cy - 10f), 28f + of2 * 5f, new Color(0.90f, 0.55f, 0.10f, 0.088f + of1 * 0.038f));
                break;
            }

            case 'H': // Hearth — pulsing orange glow
            {
                float hf = Mathf.Sin(_animTime * 7.3f) * 0.5f + 0.5f;
                DrawCircle(new Vector2(cx, cy - 2f), 50f + hf * 12f, new Color(0.88f, 0.40f, 0.05f, 0.052f + hf * 0.032f));
                break;
            }

            case 'F': // Fountain — cool magical blue
                DrawCircle(new Vector2(cx, cy), 38f, new Color(0.18f, 0.38f, 0.70f, 0.058f));
                break;

            case 'S': // Market stall with glowing potions
            {
                Color[] stallGlow = {
                    new Color(0.10f, 0.80f, 0.90f, 0.040f),
                    new Color(0.15f, 0.85f, 0.25f, 0.040f),
                    new Color(0.85f, 0.10f, 0.80f, 0.040f),
                };
                int sg = col % 3;
                DrawCircle(new Vector2(cx, cy), 28f, stallGlow[sg]);
                break;
            }
        }
    }

    // ── Pass 3: prop / detail layer ───────────────────────────
    private void DrawProp(Rect2 rect, char tile, int row, int col)
    {
        var pos = rect.Position;
        float cx = pos.X + TileSize / 2f;
        float cy = pos.Y + TileSize / 2f;

        switch (tile)
        {
            case '#':
            {
                // Left-edge subtle depth highlight
                DrawRect(new Rect2(pos.X, pos.Y, 2f, TileSize),
                         new Color(
                             Mathf.Min(_wallColor.R * 2.2f, 0.38f),
                             Mathf.Min(_wallColor.G * 2.2f, 0.38f),
                             Mathf.Min(_wallColor.B * 2.2f, 0.38f), 0.50f));
                // Steam pipes — seeded by position, appear on ~25% of wall tiles
                int pipeSeed = (row * 31 + col * 17) % 100;
                if (pipeSeed < 18)
                {
                    // Horizontal copper steam pipe across the wall
                    float pipeY = pos.Y + 6 + (pipeSeed % 3) * 7f;
                    var pipeColor = new Color(0.52f, 0.30f, 0.12f); // copper/rust
                    DrawRect(new Rect2(pos.X, pipeY, TileSize, 5f), pipeColor);
                    DrawRect(new Rect2(pos.X, pipeY + 1, TileSize, 2f),
                             new Color(0.65f, 0.42f, 0.18f)); // highlight sheen
                    // Pipe coupling band at col boundary
                    if (pipeSeed % 2 == 0)
                        DrawRect(new Rect2(pos.X, pipeY - 1, 4f, 7f), new Color(0.38f, 0.22f, 0.08f));
                }
                else if (pipeSeed < 26)
                {
                    // Vertical pipe segment
                    float pipeX = pos.X + 4 + (pipeSeed % 4) * 6f;
                    DrawRect(new Rect2(pipeX, pos.Y, 4f, TileSize), new Color(0.45f, 0.26f, 0.10f));
                    DrawRect(new Rect2(pipeX + 1, pos.Y, 2f, TileSize), new Color(0.60f, 0.38f, 0.16f));
                }
                break;
            }

            case '.': case 'q':
                break; // all done in pass 1

            case '~':
                // Animated ripple lines over dark-water base
                float wPhase = _animTime * 1.4f + col * 0.45f + row * 0.3f;
                float wOff1  = Mathf.Sin(wPhase) * 2.2f;
                float wOff2  = Mathf.Sin(wPhase + 1.9f) * 2.0f;
                float wAlpha = Mathf.Sin(_animTime * 2.0f + col * 0.8f) * 0.12f + 0.45f;
                DrawLine(new Vector2(pos.X + 4,  cy - 4 + wOff1), new Vector2(pos.X + 22, cy - 4 + wOff1),
                         new Color(0.26f, 0.48f, 0.70f, wAlpha), 1f);
                DrawLine(new Vector2(pos.X + 8,  cy + 4 + wOff2), new Vector2(pos.X + 26, cy + 4 + wOff2),
                         new Color(0.20f, 0.40f, 0.62f, wAlpha * 0.68f), 1f);
                break;

            case 'B': // Bookcase
                DrawRect(new Rect2(pos.X + 2, pos.Y + 2, TileSize - 4, TileSize - 4), new Color(0.18f, 0.12f, 0.06f));
                for (int i = 0; i < 5; i++)
                    DrawRect(new Rect2(pos.X + 3 + i * 5, pos.Y + 5, 3, TileSize - 12),
                             new Color(0.24f + i * 0.08f, 0.10f + i * 0.03f, 0.04f + i * 0.02f));
                DrawRect(new Rect2(pos.X + 2, pos.Y + TileSize - 8, TileSize - 4, 3), new Color(0.12f, 0.08f, 0.04f));
                break;

            case 'W': // Window
                DrawRect(new Rect2(pos.X + 4, pos.Y + 4, TileSize - 8, TileSize - 8), new Color(0.08f, 0.11f, 0.20f));
                DrawRect(new Rect2(pos.X + 4, pos.Y + TileSize / 2 - 1, TileSize - 8, 2), new Color(0.32f, 0.28f, 0.20f));
                DrawRect(new Rect2(pos.X + TileSize / 2 - 1, pos.Y + 4, 2, TileSize - 8), new Color(0.32f, 0.28f, 0.20f));
                // Cool moonlight tint
                DrawRect(new Rect2(pos.X + 5, pos.Y + 5, TileSize - 10, TileSize / 2 - 4),
                         new Color(0.40f, 0.52f, 0.78f, 0.10f));
                break;

            case 'D': // Desk
                DrawRect(new Rect2(pos.X + 2, pos.Y + 6, TileSize - 4, TileSize - 10), new Color(0.28f, 0.18f, 0.08f));
                DrawRect(new Rect2(pos.X + 5, pos.Y + 8, 10, 8), new Color(0.72f, 0.67f, 0.54f));
                DrawLine(new Vector2(pos.X + 6, pos.Y + 10), new Vector2(pos.X + 13, pos.Y + 10),
                         new Color(0.28f, 0.20f, 0.09f), 0.7f);
                DrawLine(new Vector2(pos.X + 6, pos.Y + 12), new Vector2(pos.X + 13, pos.Y + 12),
                         new Color(0.28f, 0.20f, 0.09f), 0.7f);
                break;

            case 'T': // Table
                DrawRect(new Rect2(pos.X + 3, pos.Y + 10, TileSize - 6, TileSize - 14), new Color(0.28f, 0.18f, 0.08f));
                DrawRect(new Rect2(pos.X + 3,          pos.Y + TileSize - 6, 3, 6), new Color(0.18f, 0.11f, 0.05f));
                DrawRect(new Rect2(pos.X + TileSize - 6, pos.Y + TileSize - 6, 3, 6), new Color(0.18f, 0.11f, 0.05f));
                break;

            case 'S': // Market stall
            {
                // Stall body (dark wood)
                DrawRect(new Rect2(pos.X + 2, pos.Y + 4, TileSize - 4, TileSize - 8), new Color(0.28f, 0.17f, 0.07f));
                // Striped canvas awning
                DrawRect(new Rect2(pos.X, pos.Y, TileSize, 7), new Color(0.48f, 0.10f, 0.07f));
                DrawRect(new Rect2(pos.X + 5,  pos.Y, 5, 7), new Color(0.62f, 0.52f, 0.08f));
                DrawRect(new Rect2(pos.X + 16, pos.Y, 5, 7), new Color(0.62f, 0.52f, 0.08f));
                // Magical potion bottles — cycle colors by col to vary each stall
                int stallVariant = col % 3;
                Color[] potionColors = {
                    new Color(0.10f, 0.82f, 0.92f, 0.90f), // cyan
                    new Color(0.18f, 0.88f, 0.30f, 0.88f), // green
                    new Color(0.88f, 0.15f, 0.82f, 0.90f), // magenta
                };
                Color[] glowColors = {
                    new Color(0.10f, 0.75f, 0.88f, 0.28f),
                    new Color(0.15f, 0.80f, 0.25f, 0.28f),
                    new Color(0.82f, 0.10f, 0.78f, 0.28f),
                };
                for (int b = 0; b < 3; b++)
                {
                    float bx = pos.X + 5 + b * 7f;
                    float by = pos.Y + 12;
                    int ci = (stallVariant + b) % 3;
                    DrawCircle(new Vector2(bx, by), 5f, glowColors[ci]);       // glow
                    DrawRect(new Rect2(bx - 2f, by - 5f, 4f, 9f), potionColors[ci]); // bottle
                    DrawRect(new Rect2(bx - 1f, by - 7f, 2f, 2f),
                             new Color(0.25f, 0.18f, 0.08f)); // cork
                }
                break;
            }

            case 'L': // Victorian gas lamp post
                // Thin iron pole
                DrawRect(new Rect2(cx - 1.5f, pos.Y + 14, 3f, TileSize - 14), new Color(0.10f, 0.09f, 0.07f));
                // Horizontal bracket arm
                DrawRect(new Rect2(cx - 8f, pos.Y + 10, 9f, 2f), new Color(0.12f, 0.10f, 0.08f));
                // Lantern housing (dark metal)
                DrawRect(new Rect2(cx - 10f, pos.Y + 2, 12f, 10f), new Color(0.12f, 0.10f, 0.08f));
                // Warm amber glass panel
                DrawRect(new Rect2(cx - 9f, pos.Y + 3, 10f, 8f), new Color(0.92f, 0.78f, 0.35f, 0.88f));
                // Bright flame core
                DrawCircle(new Vector2(cx - 4f, pos.Y + 7f), 3f, new Color(1.0f, 0.96f, 0.68f, 0.95f));
                break;

            case 'C': // Crate / barrel
                DrawRect(new Rect2(pos.X + 4, pos.Y + 4, TileSize - 8, TileSize - 8), new Color(0.28f, 0.18f, 0.08f));
                DrawRect(new Rect2(pos.X + 4, pos.Y + TileSize / 2 - 1, TileSize - 8, 2), new Color(0.16f, 0.10f, 0.04f));
                DrawRect(new Rect2(pos.X + TileSize / 2 - 1, pos.Y + 4, 2, TileSize - 8), new Color(0.16f, 0.10f, 0.04f));
                break;

            case 'P': // Pillar
                DrawCircle(new Vector2(cx, cy), TileSize / 2f - 2f, _wallColor * 1.7f);
                DrawCircle(new Vector2(cx, cy), TileSize / 2f - 5f, _wallColor * 1.3f);
                DrawRect(new Rect2(pos.X + 2, pos.Y + 2, TileSize - 4, 3), _wallColor * 2.2f);
                break;

            case 'F': // Fountain basin
                DrawCircle(new Vector2(cx, cy), TileSize / 2f - 2f, new Color(0.07f, 0.11f, 0.24f));
                DrawCircle(new Vector2(cx, cy), TileSize / 4f, new Color(0.16f, 0.33f, 0.60f, 0.80f));
                DrawCircle(new Vector2(cx, cy), 4f, new Color(0.48f, 0.70f, 0.92f, 0.70f));
                break;

            case 'H': // Hearth / fireplace
                DrawRect(new Rect2(pos.X + 2, pos.Y + 2, TileSize - 4, TileSize - 4), new Color(0.18f, 0.14f, 0.10f));
                DrawRect(new Rect2(pos.X + 7, pos.Y + 10, TileSize - 14, TileSize - 14), new Color(0.05f, 0.03f, 0.02f));
                {
                    float hf1 = Mathf.Sin(_animTime * 7.3f) * 0.5f + 0.5f;
                    float hf2 = Mathf.Sin(_animTime * 9.1f + 1.6f) * 0.5f + 0.5f;
                    float hf3 = Mathf.Sin(_animTime * 6.7f + 3.1f) * 0.5f + 0.5f;
                    DrawCircle(new Vector2(cx - 4, pos.Y + 20 - hf1 * 3f),
                               4f + hf2 * 2f, new Color(0.95f, 0.52f + hf1 * 0.22f, 0.05f, 0.72f + hf3 * 0.2f));
                    DrawCircle(new Vector2(cx + 4, pos.Y + 22 - hf2 * 2.5f),
                               3f + hf1 * 2f, new Color(0.95f, 0.28f + hf2 * 0.28f, 0.05f, 0.72f + hf1 * 0.2f));
                    DrawCircle(new Vector2(cx, pos.Y + 18 - hf3 * 4f),
                               3f + hf3 * 2.5f, new Color(1.0f, 0.78f + hf2 * 0.14f, 0.10f + hf1 * 0.2f, 0.82f + hf2 * 0.12f));
                }
                break;

            case 'O': // Brazier / standing lamp
                DrawLine(new Vector2(cx, pos.Y + 14), new Vector2(pos.X + 6,          pos.Y + TileSize - 2),
                         new Color(0.18f, 0.14f, 0.09f), 1.5f);
                DrawLine(new Vector2(cx, pos.Y + 14), new Vector2(pos.X + TileSize - 6, pos.Y + TileSize - 2),
                         new Color(0.18f, 0.14f, 0.09f), 1.5f);
                DrawLine(new Vector2(cx, pos.Y + 14), new Vector2(cx,                  pos.Y + TileSize - 2),
                         new Color(0.18f, 0.14f, 0.09f), 1.5f);
                DrawRect(new Rect2(pos.X + 8, pos.Y + 8, TileSize - 16, 8), new Color(0.20f, 0.16f, 0.10f));
                {
                    float of1 = Mathf.Sin(_animTime * 8.2f  + col * 1.3f) * 0.5f + 0.5f;
                    float of2 = Mathf.Sin(_animTime * 10.5f + col * 2.1f + 2.0f) * 0.5f + 0.5f;
                    DrawCircle(new Vector2(cx + of1 * 2f - 1f, pos.Y + 8 - of2 * 2f),
                               5f + of1 * 1.5f, new Color(0.95f, 0.60f + of2 * 0.22f, 0.08f, 0.82f + of1 * 0.12f));
                    DrawCircle(new Vector2(cx, pos.Y + 6 - of2 * 3f),
                               3f + of2 * 1.5f, new Color(1.0f, 0.86f + of1 * 0.10f, 0.28f, 0.78f + of2 * 0.15f));
                }
                break;

            case 'M': // Map board / notice board
                DrawRect(new Rect2(pos.X + 3, pos.Y + 2, TileSize - 6, TileSize - 6), new Color(0.24f, 0.15f, 0.06f));
                DrawRect(new Rect2(pos.X + 5, pos.Y + 4, TileSize - 10, TileSize - 10), new Color(0.65f, 0.60f, 0.46f));
                DrawLine(new Vector2(pos.X + 7,  pos.Y + 8),  new Vector2(pos.X + 25, pos.Y + 14),
                         new Color(0.20f, 0.14f, 0.06f), 0.8f);
                DrawLine(new Vector2(pos.X + 7,  pos.Y + 14), new Vector2(pos.X + 18, pos.Y + 20),
                         new Color(0.20f, 0.14f, 0.06f), 0.8f);
                DrawLine(new Vector2(pos.X + 18, pos.Y + 8),  new Vector2(pos.X + 25, pos.Y + 22),
                         new Color(0.20f, 0.14f, 0.06f), 0.8f);
                DrawCircle(new Vector2(pos.X + 14, pos.Y + 16), 2.5f, new Color(0.68f, 0.10f, 0.08f));
                break;

            case 'X': // Chest / trunk
                DrawRect(new Rect2(pos.X + 3, pos.Y + 8,  TileSize - 6, TileSize - 12), new Color(0.25f, 0.16f, 0.07f));
                DrawRect(new Rect2(pos.X + 3, pos.Y + 4,  TileSize - 6, 6),             new Color(0.34f, 0.22f, 0.09f));
                DrawRect(new Rect2(pos.X + 3, pos.Y + 8,  TileSize - 6, 2),             new Color(0.36f, 0.28f, 0.14f));
                DrawRect(new Rect2(pos.X + 3, pos.Y + TileSize - 6, TileSize - 6, 2),   new Color(0.36f, 0.28f, 0.14f));
                DrawRect(new Rect2(cx - 3, pos.Y + 6, 6, 4),                             new Color(0.48f, 0.40f, 0.18f));
                break;

            case 'A': // Anchor
                DrawCircle(new Vector2(cx, pos.Y + 6), 5f, new Color(0.35f, 0.37f, 0.39f));
                DrawCircle(new Vector2(cx, pos.Y + 6), 3f, _floorColor);
                DrawRect(new Rect2(cx - 2, pos.Y + 6, 4, TileSize - 12), new Color(0.32f, 0.34f, 0.36f));
                DrawLine(new Vector2(cx, pos.Y + TileSize - 8),
                         new Vector2(pos.X + 6, pos.Y + TileSize - 3),
                         new Color(0.32f, 0.34f, 0.36f), 3f);
                DrawLine(new Vector2(cx, pos.Y + TileSize - 8),
                         new Vector2(pos.X + TileSize - 6, pos.Y + TileSize - 3),
                         new Color(0.32f, 0.34f, 0.36f), 3f);
                DrawRect(new Rect2(pos.X + 5, pos.Y + 10, TileSize - 10, 3), new Color(0.32f, 0.34f, 0.36f));
                break;

            case 'G': // Railing / fence
                DrawRect(new Rect2(pos.X, pos.Y + TileSize / 2 - 2, TileSize, 4), new Color(0.22f, 0.18f, 0.12f));
                for (int i = 0; i < 4; i++)
                    DrawRect(new Rect2(pos.X + 3 + i * 8, pos.Y + 4, 3, TileSize - 8), new Color(0.18f, 0.15f, 0.10f));
                break;

            case 'r': // Rug
            {
                var rb = new Color(_accentColor.R * 0.38f, _accentColor.G * 0.28f, _accentColor.B * 0.20f, 1f);
                DrawRect(new Rect2(pos.X + 2, pos.Y + 2, TileSize - 4, TileSize - 4), rb);
                var rborder = new Color(_accentColor.R * 0.60f, _accentColor.G * 0.45f, _accentColor.B * 0.28f, 1f);
                DrawRect(new Rect2(pos.X + 2, pos.Y + 2,           TileSize - 4, 2),  rborder);
                DrawRect(new Rect2(pos.X + 2, pos.Y + TileSize - 4, TileSize - 4, 2), rborder);
                DrawRect(new Rect2(pos.X + 2, pos.Y + 2, 2, TileSize - 4),              rborder);
                DrawRect(new Rect2(pos.X + TileSize - 4, pos.Y + 2, 2, TileSize - 4),  rborder);
                DrawCircle(new Vector2(cx, cy), 4f, rborder);
                break;
            }

            case 'v': // Rubble / crack
                DrawLine(new Vector2(pos.X + 6,  pos.Y + 12), new Vector2(pos.X + 14, pos.Y + 22),
                         new Color(0.03f, 0.02f, 0.04f, 0.78f), 1.2f);
                DrawLine(new Vector2(pos.X + 14, pos.Y + 22), new Vector2(pos.X + 22, pos.Y + 18),
                         new Color(0.03f, 0.02f, 0.04f, 0.78f), 1.2f);
                DrawLine(new Vector2(pos.X + 10, pos.Y + 8),  new Vector2(pos.X + 18, pos.Y + 16),
                         new Color(0.03f, 0.02f, 0.04f, 0.50f), 0.8f);
                break;

            default:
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
