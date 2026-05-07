using Godot;
using System.Collections.Generic;

/// Renders an orthographic 3D view of the room into a SubViewport.
/// Uses simple proven-safe geometry: PlaneMesh floors, BoxMesh walls/props,
/// OmniLight3D sources, no vertex colours (avoids shader-compile crashes).
public partial class RoomBackground3D : Node
{
    private const float T     = 1.0f;   // world units per tile
    private const float WH    = 2.6f;   // wall height
    private const float CAM_H = 14f;    // camera altitude
    private const float TILT  = 10f;    // degrees lean from true top-down

    private SubViewport? _vp;
    private string[]?    _pendingGrid;
    private Color        _pendingFloor, _pendingWall, _pendingAccent;

    public ViewportTexture? GetTexture() => _vp?.GetTexture();

    public void SetPending(string[] grid, Color floor, Color wall, Color accent)
    {
        _pendingGrid   = grid;
        _pendingFloor  = floor;
        _pendingWall   = wall;
        _pendingAccent = accent;
    }

    public override void _Ready()
    {
        if (_pendingGrid != null)
            Build(_pendingGrid, _pendingFloor, _pendingWall, _pendingAccent);
    }

    // ── Build ─────────────────────────────────────────────────────────────────
    private void Build(string[] grid, Color floorCol, Color wallCol, Color accentCol)
    {
        int rows = grid.Length, cols = 0;
        foreach (var r in grid) if (r.Length > cols) cols = r.Length;

        // SubViewport at 2× tile-pixel resolution (matches Camera2D 2× zoom → 1:1 on screen)
        _vp = new SubViewport
        {
            Size = new Vector2I(cols * 64, rows * 64),
            OwnWorld3D = true,
            TransparentBg = false,
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
        };
        AddChild(_vp);

        var root = new Node3D();
        _vp.AddChild(root);

        // ── Camera ─────────────────────────────────────────────────────────
        float cx = cols * T * 0.5f;
        float cz = rows * T * 0.5f;
        float camShift = CAM_H * Mathf.Tan(Mathf.DegToRad(TILT));

        var cam = new Camera3D
        {
            Projection      = Camera3D.ProjectionType.Orthogonal,
            Size            = rows * T,          // exact fit: height = rows, width = cols (via VP ratio)
            Near            = 0.1f,
            Far             = 60f,
            Position        = new Vector3(cx, CAM_H, cz + camShift),
            RotationDegrees = new Vector3(-(90f - TILT), 0f, 0f),
        };
        root.AddChild(cam);

        // ── Environment ────────────────────────────────────────────────────
        var env = new Godot.Environment
        {
            BackgroundMode      = Godot.Environment.BGMode.Color,
            BackgroundColor     = new Color(0.01f, 0.01f, 0.01f),
            AmbientLightSource  = Godot.Environment.AmbientSource.Color,
            AmbientLightColor   = new Color(0.07f, 0.06f, 0.04f),
            AmbientLightEnergy  = 1.0f,
            TonemapMode         = Godot.Environment.ToneMapper.Filmic,
            TonemapExposure     = 1.1f,
        };
        root.AddChild(new WorldEnvironment { Environment = env });

        // Weak directional from above
        root.AddChild(new DirectionalLight3D
        {
            LightColor      = new Color(0.50f, 0.44f, 0.32f),
            LightEnergy     = 0.10f,
            RotationDegrees = new Vector3(-90f, 0f, 0f),
        });

        // ── Geometry ───────────────────────────────────────────────────────
        bool hasLight = false;

        for (int row = 0; row < rows; row++)
        {
            if (row >= grid.Length) break;
            string line = grid[row];
            for (int col = 0; col < line.Length; col++)
            {
                char  tile = line[col];
                float x    = col * T + T * 0.5f;
                float z    = row * T + T * 0.5f;
                PlaceTile(root, tile, x, z, floorCol, wallCol, accentCol, ref hasLight);
            }
        }

        if (!hasLight)
        {
            root.AddChild(new OmniLight3D
            {
                LightColor  = new Color(0.75f, 0.60f, 0.38f),
                LightEnergy = 0.60f,
                OmniRange   = Mathf.Max(cols, rows) * 0.9f,
                Position    = new Vector3(cx, 2.5f, cz),
            });
        }
    }

    // ── Tile dispatcher ───────────────────────────────────────────────────────
    private void PlaceTile(Node3D root, char tile, float x, float z,
                           Color floorCol, Color wallCol, Color accentCol,
                           ref bool hasLight)
    {
        // Floor under every non-wall tile
        switch (tile)
        {
            case '#':                                                      break;
            case '~': Box(root, x, -0.04f, z, T, 0.06f, T, new Color(0.04f, 0.09f, 0.18f)); break;
            case 'q': Plane(root, x, -0.02f, z, T, T,   new Color(0.06f, 0.11f, 0.22f));  break;
            case 'r':
                Plane(root, x, 0f, z, T, T, floorCol);
                Plane(root, x, 0.01f, z, T * 0.85f, T * 0.85f,
                      new Color(accentCol.R * 0.42f, accentCol.G * 0.32f, accentCol.B * 0.22f));
                break;
            default:
                // Checkerboard floor variation
                float v = ((col(x) + row(z)) % 2 == 0) ? 1.03f : 0.95f;
                Plane(root, x, 0f, z, T, T,
                      new Color(floorCol.R*v, floorCol.G*v, floorCol.B*v));
                break;
        }

        switch (tile)
        {
            case '#': PlaceWall(root, x, z, wallCol);       break;
            case 'B': PlaceBookcase(root, x, z);             break;
            case 'W': PlaceWindow(root, x, z, ref hasLight); break;
            case 'D': PlaceDesk(root, x, z);                 break;
            case 'T': PlaceTable(root, x, z);                break;
            case 'S': PlaceStall(root, x, z, accentCol, ref hasLight); break;
            case 'L': PlaceLamp(root, x, z, ref hasLight);  break;
            case 'C': PlaceCrate(root, x, z);                break;
            case 'P': PlacePillar(root, x, z, wallCol);      break;
            case 'F': PlaceFountain(root, x, z, ref hasLight); break;
            case 'H': PlaceHearth(root, x, z, ref hasLight); break;
            case 'O': PlaceBrazier(root, x, z, ref hasLight);break;
            case 'M': PlaceMapBoard(root, x, z);              break;
            case 'X': PlaceChest(root, x, z, ref hasLight);  break;
            case 'A': PlaceAnchor(root, x, z);                break;
            case 'G': PlaceFence(root, x, z);                 break;
        }
    }

    // Grid position helpers (convert world-space centre back to col/row)
    private static int col(float x) => (int)((x - T * 0.5f) / T);
    private static int row(float z) => (int)((z - T * 0.5f) / T);

    // ── Props ─────────────────────────────────────────────────────────────────

    private void PlaceWall(Node3D root, float x, float z, Color wallCol)
    {
        Box(root, x, WH * 0.5f, z, T, WH, T, wallCol);
        // Lighter cap
        Box(root, x, WH + 0.025f, z, T, 0.05f, T, Lighten(wallCol, 0.20f));
    }

    private void PlaceBookcase(Node3D root, float x, float z)
    {
        Box(root, x, 1.0f, z + T*0.35f, T*0.88f, 2.0f, T*0.22f,
            new Color(0.14f, 0.08f, 0.03f));
        Color[] books = { new Color(0.52f,0.10f,0.06f), new Color(0.12f,0.28f,0.48f),
                          new Color(0.18f,0.38f,0.12f), new Color(0.42f,0.36f,0.08f) };
        for (int i = 0; i < 4; i++)
            Box(root, x, 0.24f + i*0.46f, z + T*0.27f, T*0.80f, 0.14f, T*0.14f, books[i]);
    }

    private void PlaceWindow(Node3D root, float x, float z, ref bool hasLight)
    {
        Box(root, x, WH*0.5f, z, T, WH, T*0.10f, new Color(0.18f, 0.14f, 0.08f));
        Box(root, x, WH*0.55f, z+0.01f, T*0.68f, WH*0.58f, 0.03f,
            new Color(0.30f, 0.48f, 0.72f));
        root.AddChild(new OmniLight3D {
            LightColor = new Color(0.50f, 0.60f, 0.88f), LightEnergy = 0.30f,
            OmniRange  = 2.0f, Position = new Vector3(x, 1.2f, z + 0.35f) });
        hasLight = true;
    }

    private void PlaceDesk(Node3D root, float x, float z)
    {
        Box(root, x, 0.55f, z, T*0.86f, 0.08f, T*0.64f, new Color(0.30f,0.19f,0.08f));
        Box(root, x-T*0.30f, 0.28f, z+T*0.24f, 0.07f, 0.55f, 0.07f, new Color(0.18f,0.11f,0.05f));
        Box(root, x+T*0.30f, 0.28f, z+T*0.24f, 0.07f, 0.55f, 0.07f, new Color(0.18f,0.11f,0.05f));
        Box(root, x-0.10f,  0.59f, z-0.04f,  0.22f, 0.01f, 0.16f, new Color(0.70f,0.65f,0.50f));
    }

    private void PlaceTable(Node3D root, float x, float z)
    {
        Box(root, x, 0.50f, z, T*0.86f, 0.08f, T*0.68f, new Color(0.30f,0.19f,0.08f));
        foreach (var (dx, dz) in new[]{(-1,-1),(1,-1),(-1,1),(1,1)})
            Box(root, x+dx*T*0.32f, 0.25f, z+dz*T*0.28f, 0.06f, 0.50f, 0.06f,
                new Color(0.18f,0.11f,0.05f));
    }

    private void PlaceStall(Node3D root, float x, float z, Color accentCol, ref bool hasLight)
    {
        Box(root, x, 0.44f, z+0.05f, T*0.90f, 0.88f, T*0.70f, new Color(0.24f,0.14f,0.05f));
        Box(root, x, 0.94f, z-0.08f, T*1.02f, 0.06f, T*0.32f, new Color(0.48f,0.10f,0.06f));
        Box(root, x, 0.96f, z-0.08f, T*0.50f, 0.02f, T*0.32f,
            new Color(accentCol.R, accentCol.G*0.85f, 0.08f));
        root.AddChild(new OmniLight3D {
            LightColor = new Color(0.88f,0.68f,0.24f), LightEnergy = 0.28f,
            OmniRange  = 1.4f, Position = new Vector3(x, 1.2f, z) });
        hasLight = true;
    }

    private void PlaceLamp(Node3D root, float x, float z, ref bool hasLight)
    {
        Cyl(root, x, WH*0.5f, z, 0.04f, WH, 8, new Color(0.08f,0.07f,0.06f));
        Box(root, x-0.22f, WH*0.88f, z, 0.44f, 0.04f, 0.04f, new Color(0.10f,0.09f,0.07f));
        Box(root, x-0.30f, WH*0.78f, z, 0.20f, 0.22f, 0.16f, new Color(0.10f,0.09f,0.07f));
        Box(root, x-0.30f, WH*0.78f, z, 0.15f, 0.17f, 0.11f, new Color(0.94f,0.78f,0.30f));
        root.AddChild(new OmniLight3D {
            LightColor = new Color(0.96f,0.68f,0.22f), LightEnergy = 2.0f,
            OmniRange  = 3.5f, Position = new Vector3(x-0.30f, WH*0.78f, z) });
        hasLight = true;
    }

    private void PlaceCrate(Node3D root, float x, float z)
    {
        float h = 0.48f;
        Box(root, x, h*0.5f, z, T*0.72f, h, T*0.72f, new Color(0.26f,0.16f,0.07f));
        Box(root, x, h*0.25f, z, T*0.74f, 0.04f, T*0.74f, new Color(0.28f,0.26f,0.24f));
        Box(root, x, h*0.75f, z, T*0.74f, 0.04f, T*0.74f, new Color(0.28f,0.26f,0.24f));
    }

    private void PlacePillar(Node3D root, float x, float z, Color wallCol)
    {
        Cyl(root, x, WH*0.5f, z, 0.26f, WH, 16, Lighten(wallCol, 0.18f));
        Box(root, x, WH,    z, 0.62f, 0.12f, 0.62f, Lighten(wallCol, 0.28f));
        Box(root, x, 0.06f, z, 0.58f, 0.12f, 0.58f, Lighten(wallCol, 0.22f));
    }

    private void PlaceFountain(Node3D root, float x, float z, ref bool hasLight)
    {
        Cyl(root, x, 0.22f, z, 0.42f, 0.44f, 20, new Color(0.38f,0.36f,0.32f));
        Cyl(root, x, 0.40f, z, 0.34f, 0.02f, 20, new Color(0.12f,0.32f,0.62f));
        Cyl(root, x, 0.55f, z, 0.04f, 0.30f,  8, new Color(0.35f,0.34f,0.30f));
        root.AddChild(new OmniLight3D {
            LightColor = new Color(0.28f,0.50f,0.88f), LightEnergy = 0.45f,
            OmniRange  = 1.8f, Position = new Vector3(x, 0.60f, z) });
        hasLight = true;
    }

    private void PlaceHearth(Node3D root, float x, float z, ref bool hasLight)
    {
        Box(root, x, 0.30f, z+T*0.32f, T*0.90f, 0.60f, T*0.28f, new Color(0.28f,0.24f,0.20f));
        Box(root, x, 0.12f, z+T*0.28f, T*0.50f, 0.24f, T*0.14f, new Color(0.88f,0.40f,0.06f));
        root.AddChild(new OmniLight3D {
            LightColor = new Color(1f,0.48f,0.08f), LightEnergy = 2.2f,
            OmniRange  = 3.0f, Position = new Vector3(x, 0.5f, z+0.20f) });
        hasLight = true;
    }

    private void PlaceBrazier(Node3D root, float x, float z, ref bool hasLight)
    {
        for (int k = 0; k < 3; k++)
        {
            float a = k * 2.094f;
            Box(root, x+Mathf.Cos(a)*0.22f, 0.55f, z+Mathf.Sin(a)*0.22f,
                0.05f, 1.10f, 0.05f, new Color(0.18f,0.16f,0.14f));
        }
        Cyl(root, x, 1.18f, z, 0.22f, 0.12f, 16, new Color(0.22f,0.20f,0.18f));
        Box(root, x, 1.38f, z, 0.30f, 0.30f, 0.30f, new Color(1.0f,0.56f,0.10f));
        root.AddChild(new OmniLight3D {
            LightColor = new Color(1f,0.52f,0.10f), LightEnergy = 2.0f,
            OmniRange  = 2.8f, Position = new Vector3(x, 1.6f, z) });
        hasLight = true;
    }

    private void PlaceMapBoard(Node3D root, float x, float z)
    {
        Box(root, x, 1.0f, z+T*0.38f, T*0.84f, 1.40f, 0.08f, new Color(0.22f,0.14f,0.06f));
        Box(root, x, 1.0f, z+T*0.35f, T*0.70f, 1.20f, 0.04f, new Color(0.68f,0.60f,0.44f));
        Box(root, x-0.10f, 1.10f, z+T*0.33f, T*0.20f, 0.03f, 0.02f, new Color(0.22f,0.16f,0.08f));
        Box(root, x+0.12f, 0.85f, z+T*0.33f, T*0.16f, 0.03f, 0.02f, new Color(0.22f,0.16f,0.08f));
        Sph(root, x+0.05f, 1.08f, z+T*0.32f, 0.04f, new Color(0.80f,0.10f,0.08f));
    }

    private void PlaceChest(Node3D root, float x, float z, ref bool hasLight)
    {
        Box(root, x, 0.22f, z,      T*0.70f, 0.44f, T*0.50f, new Color(0.24f,0.15f,0.06f));
        Box(root, x, 0.47f, z-0.04f, T*0.70f, 0.10f, T*0.52f, new Color(0.30f,0.19f,0.08f));
        Box(root, x, 0.44f, z-T*0.26f, 0.10f, 0.06f, 0.04f,  new Color(0.72f,0.58f,0.14f));
        root.AddChild(new OmniLight3D {
            LightColor = new Color(0.85f,0.72f,0.22f), LightEnergy = 0.22f,
            OmniRange  = 1.0f, Position = new Vector3(x, 0.55f, z-T*0.10f) });
        hasLight = true;
    }

    private void PlaceAnchor(Node3D root, float x, float z)
    {
        Cyl(root, x, 0.24f, z, 0.12f, 0.06f, 12, new Color(0.30f,0.30f,0.32f));
        Box(root, x, 0.35f, z,  0.07f, 0.70f, 0.07f, new Color(0.28f,0.28f,0.30f));
        Box(root, x, 0.55f, z,  T*0.60f, 0.06f, 0.07f, new Color(0.28f,0.28f,0.30f));
    }

    private void PlaceFence(Node3D root, float x, float z)
    {
        Box(root, x, 0.55f, z, T, 0.06f, 0.06f, new Color(0.20f,0.14f,0.08f));
        for (int p = 0; p < 3; p++)
            Box(root, x-T*0.32f+p*T*0.32f, 0.35f, z, 0.06f, 0.70f, 0.06f,
                new Color(0.18f,0.12f,0.07f));
    }

    // ── Mesh helpers ──────────────────────────────────────────────────────────

    private static void Plane(Node3D root, float x, float y, float z, float w, float d, Color col)
    {
        var mi = new MeshInstance3D
        {
            Mesh     = new PlaneMesh { Size = new Vector2(w, d) },
            Position = new Vector3(x, y, z),
        };
        mi.SetSurfaceOverrideMaterial(0, Mat(col));
        root.AddChild(mi);
    }

    private static void Box(Node3D root, float x, float y, float z,
                             float w, float h, float d, Color col)
    {
        var mi = new MeshInstance3D
        {
            Mesh     = new BoxMesh { Size = new Vector3(w, h, d) },
            Position = new Vector3(x, y, z),
        };
        mi.SetSurfaceOverrideMaterial(0, Mat(col));
        root.AddChild(mi);
    }

    private static void Cyl(Node3D root, float x, float y, float z,
                              float r, float h, int sides, Color col)
    {
        var mi = new MeshInstance3D
        {
            Mesh = new CylinderMesh { BottomRadius = r, TopRadius = r,
                                      Height = h, RadialSegments = sides },
            Position = new Vector3(x, y, z),
        };
        mi.SetSurfaceOverrideMaterial(0, Mat(col));
        root.AddChild(mi);
    }

    private static void Sph(Node3D root, float x, float y, float z, float r, Color col)
    {
        var mi = new MeshInstance3D
        {
            Mesh = new SphereMesh { Radius = r, Height = r * 2f,
                                    RadialSegments = 10, Rings = 5 },
            Position = new Vector3(x, y, z),
        };
        mi.SetSurfaceOverrideMaterial(0, Mat(col));
        root.AddChild(mi);
    }

    // ── Material cache (plain albedo only) ────────────────────────────────────
    private static readonly Dictionary<uint, StandardMaterial3D> _matCache = new();

    private static StandardMaterial3D Mat(Color col, float rough = 0.85f)
    {
        uint key = col.ToRgba32() ^ (uint)(rough * 1000);
        if (_matCache.TryGetValue(key, out var m)) return m;
        var mat = new StandardMaterial3D { AlbedoColor = col, Roughness = rough };
        _matCache[key] = mat;
        return mat;
    }

    private static Color Lighten(Color c, float a) =>
        new Color(Mathf.Min(c.R+a,1f), Mathf.Min(c.G+a,1f), Mathf.Min(c.B+a,1f));
}
