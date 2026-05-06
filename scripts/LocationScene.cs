using Godot;
using System.Collections.Generic;

/// Draws procedural 2.5D backgrounds for each location using layered geometric shapes.
public partial class LocationScene : Node2D
{
    private Node2D _far = null!, _mid = null!, _near = null!;
    private string _location = "mira_apartment";
    private Vector2 _parallaxOffset = Vector2.Zero;

    public override void _Ready()
    {
        _far  = GetNode<Node2D>("FarLayer");
        _mid  = GetNode<Node2D>("MidLayer");
        _near = GetNode<Node2D>("NearLayer");
        DrawLocation(_location);
    }

    public void SetLocation(string locationKey)
    {
        _location = locationKey;
        DrawLocation(locationKey);
    }

    public override void _Process(double delta)
    {
        var mouse = GetViewport().GetMousePosition();
        var center = new Vector2(640, 360);
        _parallaxOffset = (mouse - center) * 0.008f;

        _far.Position  = _parallaxOffset * 0.3f;
        _mid.Position  = _parallaxOffset * 0.6f;
        _near.Position = _parallaxOffset * 1.0f;
    }

    private void DrawLocation(string key)
    {
        ClearLayer(_far);
        ClearLayer(_mid);
        ClearLayer(_near);

        switch (key)
        {
            case "mira_apartment": DrawApartment(); break;
            case "carnival_row":   DrawCarnivalRow(); break;
            case "docklands":      DrawDocklands(); break;
            case "black_row":      DrawBlackRow(); break;
            case "underneath":     DrawUnderneath(); break;
            default:               DrawApartment(); break;
        }
    }

    private void ClearLayer(Node2D layer)
    {
        foreach (Node c in layer.GetChildren()) c.QueueFree();
    }

    // ── Apartment: warm interior, amber candlelight ──
    private void DrawApartment()
    {
        // Sky through window (far)
        AddRect(_far, new Rect2(0, 0, 1280, 520), new Color(0.04f, 0.03f, 0.10f));
        // Stars
        var rng = new RandomNumberGenerator(); rng.Seed = 42;
        for (int i = 0; i < 60; i++)
            AddRect(_far, new Rect2(rng.RandiRange(0, 1280), rng.RandiRange(0, 260), 2, 2), new Color(0.85f, 0.80f, 0.70f, rng.Randf() * 0.6f + 0.3f));

        // Distant rooftops (far)
        AddPoly(_far, new[] { new Vector2(0,320), new Vector2(80,270), new Vector2(160,290), new Vector2(240,260), new Vector2(320,280), new Vector2(400,250), new Vector2(480,270), new Vector2(560,240), new Vector2(640,260), new Vector2(720,245), new Vector2(800,265), new Vector2(880,240), new Vector2(960,255), new Vector2(1040,240), new Vector2(1120,260), new Vector2(1200,250), new Vector2(1280,265), new Vector2(1280,520), new Vector2(0,520) }, new Color(0.10f, 0.08f, 0.15f));

        // Room walls (mid)
        AddRect(_mid, new Rect2(0, 0, 1280, 520), new Color(0.18f, 0.12f, 0.08f));
        // Window frame
        AddRect(_mid, new Rect2(900, 30, 280, 400), new Color(0.04f, 0.03f, 0.10f)); // window sky
        AddRect(_mid, new Rect2(895, 25, 8, 410), new Color(0.30f, 0.20f, 0.12f));   // left frame
        AddRect(_mid, new Rect2(1175, 25, 8, 410), new Color(0.30f, 0.20f, 0.12f));  // right frame
        AddRect(_mid, new Rect2(895, 25, 288, 8), new Color(0.30f, 0.20f, 0.12f));   // top frame
        AddRect(_mid, new Rect2(895, 427, 288, 8), new Color(0.30f, 0.20f, 0.12f)); // cross
        AddRect(_mid, new Rect2(1036, 25, 8, 410), new Color(0.25f, 0.16f, 0.10f)); // cross v

        // Bookshelf suggestion (mid)
        AddRect(_mid, new Rect2(20, 80, 200, 360), new Color(0.22f, 0.15f, 0.10f));
        for (int i = 0; i < 12; i++)
        {
            var rng2 = new RandomNumberGenerator(); rng2.Seed = (ulong)(i * 17 + 3);
            var bookColors = new[] { new Color(0.6f,0.2f,0.1f), new Color(0.2f,0.35f,0.5f), new Color(0.5f,0.45f,0.1f), new Color(0.35f,0.20f,0.40f) };
            AddRect(_mid, new Rect2(28 + i * 15, 90 + rng2.RandiRange(0,20), 12, 80 + rng2.RandiRange(0,40)), bookColors[rng2.RandiRange(0,3)]);
        }
        // Second shelf row
        for (int i = 0; i < 12; i++)
        {
            var rng2 = new RandomNumberGenerator(); rng2.Seed = (ulong)(i * 23 + 7);
            var bookColors = new[] { new Color(0.5f,0.3f,0.1f), new Color(0.3f,0.4f,0.2f), new Color(0.4f,0.2f,0.35f), new Color(0.2f,0.2f,0.5f) };
            AddRect(_mid, new Rect2(28 + i * 15, 220 + rng2.RandiRange(0,20), 12, 70 + rng2.RandiRange(0,30)), bookColors[rng2.RandiRange(0,3)]);
        }

        // Writing desk (near)
        AddRect(_near, new Rect2(260, 360, 500, 20), new Color(0.30f, 0.20f, 0.12f)); // desk surface
        AddRect(_near, new Rect2(260, 380, 20, 140), new Color(0.25f, 0.16f, 0.10f)); // left leg
        AddRect(_near, new Rect2(740, 380, 20, 140), new Color(0.25f, 0.16f, 0.10f)); // right leg
        // Maps on desk
        AddRect(_near, new Rect2(300, 340, 200, 24), new Color(0.75f, 0.68f, 0.50f));
        AddRect(_near, new Rect2(440, 330, 180, 24), new Color(0.70f, 0.64f, 0.45f));
        // Candle + amber glow
        AddRect(_near, new Rect2(620, 330, 12, 30), new Color(0.85f, 0.80f, 0.65f));
        AddPoly(_near, new[] { new Vector2(617,330), new Vector2(626,330), new Vector2(640,290), new Vector2(608,290) }, new Color(1f, 0.85f, 0.3f, 0.15f)); // flame glow
        AddPoly(_near, new[] { new Vector2(621,326), new Vector2(625,326), new Vector2(627,318), new Vector2(619,318) }, new Color(1f, 0.9f, 0.5f)); // flame
        // Warm floor glow
        AddRect(_near, new Rect2(0, 440, 1280, 80), new Color(0.12f, 0.08f, 0.05f));
    }

    // ── Carnival Row: night market, gas lamps, stalls ──
    private void DrawCarnivalRow()
    {
        // Dark sky (far)
        AddRect(_far, new Rect2(0, 0, 1280, 520), new Color(0.04f, 0.03f, 0.12f));
        // Moon
        AddEllipse(_far, new Vector2(1050, 80), 40, 40, new Color(0.88f, 0.85f, 0.72f));
        // Distant spires
        AddPoly(_far, new[] { new Vector2(50,200), new Vector2(70,100), new Vector2(90,200), new Vector2(90,350), new Vector2(50,350) }, new Color(0.08f,0.06f,0.14f));
        AddPoly(_far, new[] { new Vector2(200,220), new Vector2(215,130), new Vector2(230,220), new Vector2(230,350), new Vector2(200,350) }, new Color(0.09f,0.07f,0.15f));
        AddPoly(_far, new[] { new Vector2(1100,200), new Vector2(1120,90), new Vector2(1140,200), new Vector2(1140,350), new Vector2(1100,350) }, new Color(0.08f,0.06f,0.13f));

        // Street buildings (mid)
        AddRect(_mid, new Rect2(0, 150, 1280, 370), new Color(0.12f, 0.09f, 0.07f));
        // Building faces
        for (int b = 0; b < 8; b++)
        {
            int bx = b * 160;
            AddRect(_mid, new Rect2(bx, 100 + (b%3)*30, 155, 420), new Color(0.14f + b*0.01f, 0.10f, 0.08f));
            // Window with amber glow
            for (int w = 0; w < 3; w++)
                AddRect(_mid, new Rect2(bx + 20 + w*45, 120 + (b%3)*30, 30, 40), new Color(0.8f, 0.65f, 0.25f, 0.6f + (w%2)*0.2f));
        }

        // Market stalls (near)
        AddRect(_near, new Rect2(0, 370, 1280, 150), new Color(0.08f, 0.06f, 0.04f)); // ground
        var stallColors = new[] { new Color(0.5f,0.15f,0.1f), new Color(0.15f,0.3f,0.5f), new Color(0.4f,0.35f,0.05f), new Color(0.3f,0.15f,0.4f), new Color(0.12f,0.35f,0.20f) };
        for (int s = 0; s < 6; s++)
        {
            int sx = s * 210 + 20;
            AddRect(_near, new Rect2(sx, 270, 180, 110), stallColors[s%5]);
            // Stall awning
            AddPoly(_near, new[] { new Vector2(sx-10,270), new Vector2(sx+190,270), new Vector2(sx+175,250), new Vector2(sx+5,250) }, new Color(stallColors[s%5].R*0.7f, stallColors[s%5].G*0.7f, stallColors[s%5].B*0.7f));
            // Stall contents suggestion
            AddRect(_near, new Rect2(sx+10, 300, 160, 60), new Color(0.15f,0.10f,0.08f));
        }
        // Gas lamps
        for (int l = 0; l < 5; l++)
        {
            int lx = l * 260 + 80;
            AddRect(_near, new Rect2(lx, 200, 8, 170), new Color(0.30f, 0.25f, 0.20f)); // post
            AddEllipse(_near, new Vector2(lx+4, 200), 20, 20, new Color(1f, 0.85f, 0.4f, 0.25f)); // glow
            AddEllipse(_near, new Vector2(lx+4, 200), 8, 8, new Color(1f, 0.90f, 0.5f)); // lamp
        }
    }

    // ── Docklands: grey river, fog, industrial ──
    private void DrawDocklands()
    {
        // Grey-blue sky (far)
        AddRect(_far, new Rect2(0, 0, 1280, 520), new Color(0.15f, 0.17f, 0.22f));
        // Fog bands
        AddRect(_far, new Rect2(0, 220, 1280, 40), new Color(0.55f, 0.58f, 0.62f, 0.15f));
        AddRect(_far, new Rect2(0, 260, 1280, 30), new Color(0.55f, 0.58f, 0.62f, 0.10f));

        // Ship hulls on horizon (far)
        AddRect(_far, new Rect2(100, 240, 300, 120), new Color(0.12f, 0.10f, 0.09f));
        AddRect(_far, new Rect2(500, 220, 280, 140), new Color(0.11f, 0.09f, 0.08f));
        AddRect(_far, new Rect2(900, 235, 320, 130), new Color(0.13f, 0.10f, 0.09f));
        // Masts
        AddRect(_far, new Rect2(230, 140, 6, 100), new Color(0.20f, 0.18f, 0.16f));
        AddRect(_far, new Rect2(630, 100, 6, 120), new Color(0.20f, 0.18f, 0.16f));
        AddRect(_far, new Rect2(1050, 120, 6, 115), new Color(0.20f, 0.18f, 0.16f));

        // River (mid)
        AddRect(_mid, new Rect2(0, 330, 1280, 190), new Color(0.12f, 0.15f, 0.20f));
        // River ripples
        for (int r = 0; r < 8; r++)
            AddRect(_mid, new Rect2(r * 160, 340 + r%3*15, 120, 3), new Color(0.20f, 0.24f, 0.30f, 0.6f));

        // Dock structures (mid)
        AddRect(_mid, new Rect2(0, 280, 1280, 55), new Color(0.22f, 0.16f, 0.12f)); // dock platform
        for (int p = 0; p < 8; p++) // dock piles
            AddRect(_mid, new Rect2(p * 160 + 20, 310, 16, 210), new Color(0.18f, 0.13f, 0.09f));
        // Warehouse
        AddRect(_mid, new Rect2(600, 100, 450, 185), new Color(0.18f, 0.14f, 0.12f));
        AddRect(_mid, new Rect2(610, 110, 420, 20), new Color(0.22f, 0.18f, 0.15f)); // roof edge
        // Warehouse windows
        for (int w = 0; w < 4; w++)
            AddRect(_mid, new Rect2(620 + w*100, 135, 50, 40), new Color(0.12f, 0.14f, 0.18f));

        // Crane machines (near)
        AddRect(_near, new Rect2(0, 220, 1280, 65), new Color(0.16f, 0.12f, 0.09f)); // quay
        AddPoly(_near, new[] { new Vector2(150,60), new Vector2(165,60), new Vector2(165,220), new Vector2(150,220) }, new Color(0.25f,0.20f,0.18f)); // crane arm
        AddPoly(_near, new[] { new Vector2(165,80), new Vector2(320,80), new Vector2(310,95), new Vector2(165,95) }, new Color(0.25f,0.20f,0.18f));
        AddRect(_near, new Rect2(310, 80, 8, 140), new Color(0.22f, 0.18f, 0.16f)); // hanging cable
        // Barrels and crates
        for (int b = 0; b < 5; b++)
            AddRect(_near, new Rect2(500 + b*80, 195, 50, 30), new Color(0.30f, 0.20f, 0.12f));
        for (int c = 0; c < 3; c++)
            AddRect(_near, new Rect2(650 + c*90, 170, 40, 30), new Color(0.25f, 0.18f, 0.10f));
    }

    // ── Black Row: cramped tenements, mud, dim lanterns ──
    private void DrawBlackRow()
    {
        // Oppressive dark sky (far)
        AddRect(_far, new Rect2(0, 0, 1280, 520), new Color(0.06f, 0.05f, 0.08f));
        // Smoke haze
        AddRect(_far, new Rect2(0, 150, 1280, 80), new Color(0.12f, 0.10f, 0.12f, 0.3f));

        // Crowded buildings (far + mid)
        var wallColors = new[] { new Color(0.18f,0.13f,0.10f), new Color(0.16f,0.12f,0.09f), new Color(0.20f,0.14f,0.11f), new Color(0.15f,0.11f,0.09f) };
        for (int b = 0; b < 10; b++)
        {
            int bx = b * 130;
            int bh = 120 + (b % 4) * 40;
            AddRect(_far, new Rect2(bx, 200 - bh, 125, bh + 200), wallColors[b%4]);
            // Faint, dim window lights
            AddRect(_far, new Rect2(bx+15, 215 - bh, 25, 25), new Color(0.4f, 0.3f, 0.1f, 0.3f));
            AddRect(_far, new Rect2(bx+65, 225 - bh, 25, 25), new Color(0.35f, 0.25f, 0.08f, 0.25f));
        }

        // Clotheslines (mid) — laundry as subtle strips of color
        for (int cl = 0; cl < 4; cl++)
        {
            int cy = 160 + cl * 30;
            AddRect(_mid, new Rect2(cl*300+50, cy, 250, 1), new Color(0.30f,0.22f,0.16f)); // line
            for (int g = 0; g < 5; g++)
            {
                var clothColors = new[] { new Color(0.5f,0.4f,0.35f), new Color(0.3f,0.3f,0.5f), new Color(0.4f,0.25f,0.2f) };
                AddRect(_mid, new Rect2(cl*300+60 + g*45, cy+2, 20, 35), clothColors[g%3]);
            }
        }

        // Mud street (near)
        AddRect(_near, new Rect2(0, 380, 1280, 140), new Color(0.14f, 0.10f, 0.07f));
        // Puddle reflections
        AddEllipse(_near, new Vector2(200, 420), 60, 12, new Color(0.18f, 0.15f, 0.20f, 0.5f));
        AddEllipse(_near, new Vector2(700, 435), 80, 15, new Color(0.18f, 0.15f, 0.20f, 0.4f));

        // Dim lanterns
        for (int l = 0; l < 4; l++)
        {
            int lx = l * 320 + 60;
            AddRect(_near, new Rect2(lx, 300, 5, 90), new Color(0.22f,0.16f,0.10f));
            AddEllipse(_near, new Vector2(lx+2, 298), 14, 14, new Color(0.9f, 0.7f, 0.3f, 0.12f));
            AddEllipse(_near, new Vector2(lx+2, 298), 6, 6, new Color(0.9f, 0.75f, 0.35f, 0.7f));
        }

        // Huddled shape suggestions (near) — non-specific silhouettes
        AddEllipse(_near, new Vector2(420, 388), 20, 18, new Color(0.10f, 0.08f, 0.06f));
        AddEllipse(_near, new Vector2(440, 375), 15, 14, new Color(0.10f, 0.08f, 0.06f));
        AddEllipse(_near, new Vector2(860, 385), 18, 17, new Color(0.10f, 0.08f, 0.06f));
    }

    // ── Underneath: black tunnels, amber veins, purple glow ──
    private void DrawUnderneath()
    {
        // Deep black (far)
        AddRect(_far, new Rect2(0, 0, 1280, 520), new Color(0.02f, 0.01f, 0.04f));
        // Distant purple glow from a far tunnel mouth
        AddEllipse(_far, new Vector2(640, 260), 200, 100, new Color(0.25f, 0.05f, 0.40f, 0.08f));
        AddEllipse(_far, new Vector2(640, 260), 80, 40, new Color(0.30f, 0.06f, 0.45f, 0.12f));

        // Tunnel arch (mid) — the walls curving to a vault
        var archL = new Vector2[] { new(0,0), new(0,520), new(200,520), new(200,350), new(180,280), new(140,200), new(80,120), new(0,80) };
        var archR = new Vector2[] { new(1280,0), new(1280,520), new(1080,520), new(1080,350), new(1100,280), new(1140,200), new(1200,120), new(1280,80) };
        AddPoly(_mid, archL, new Color(0.08f, 0.06f, 0.10f));
        AddPoly(_mid, archR, new Color(0.08f, 0.06f, 0.10f));

        // Brick texture suggestion — horizontal bands on walls
        for (int row = 0; row < 8; row++)
        {
            AddRect(_mid, new Rect2(0, 60 + row * 58, 200, 2), new Color(0.12f, 0.10f, 0.15f));
            AddRect(_mid, new Rect2(1080, 60 + row * 58, 200, 2), new Color(0.12f, 0.10f, 0.15f));
        }

        // Floor (mid)
        AddRect(_mid, new Rect2(0, 400, 1280, 120), new Color(0.05f, 0.04f, 0.08f));
        // Floor stones
        for (int fs = 0; fs < 12; fs++)
            AddRect(_mid, new Rect2(fs * 107, 402, 105, 2), new Color(0.09f, 0.08f, 0.12f));

        // Amber lantern veins — the light sources (near)
        var lampPositions = new[] { new Vector2(240,240), new Vector2(640,220), new Vector2(1040,240) };
        foreach (var lp in lampPositions)
        {
            AddEllipse(_near, lp, 50, 50, new Color(1f, 0.75f, 0.2f, 0.07f));
            AddEllipse(_near, lp, 20, 20, new Color(1f, 0.80f, 0.3f, 0.12f));
            AddEllipse(_near, lp, 8, 8, new Color(1f, 0.85f, 0.4f, 0.9f));
            // Lantern bracket
            AddRect(_near, new Vector2(lp.X - 2, lp.Y - 40).ToRect2(new Vector2(4, 40)), new Color(0.30f, 0.25f, 0.20f));
        }

        // Central fountain suggestion (near)
        AddEllipse(_near, new Vector2(640, 380), 120, 30, new Color(0.10f, 0.08f, 0.14f));
        AddEllipse(_near, new Vector2(640, 365), 80, 20, new Color(0.14f, 0.11f, 0.18f));
        AddRect(_near, new Rect2(634, 310, 12, 60), new Color(0.18f, 0.14f, 0.22f)); // center pillar
        // Carved faces suggestion (very abstract)
        for (int f = 0; f < 5; f++)
        {
            float angle = f * Mathf.Tau / 5;
            var fp = new Vector2(640 + Mathf.Cos(angle) * 70, 370 + Mathf.Sin(angle) * 18);
            AddEllipse(_near, fp, 8, 8, new Color(0.25f, 0.18f, 0.30f));
        }

        // Tunnel mouths at edges (near)
        AddEllipse(_near, new Vector2(60, 300), 50, 80, new Color(0.01f, 0.01f, 0.02f));
        AddEllipse(_near, new Vector2(1220, 300), 50, 80, new Color(0.01f, 0.01f, 0.02f));
    }

    // ── Helpers ──
    private static void AddRect(Node2D layer, Rect2 r, Color c)
    {
        var cr = new ColorRect();
        cr.Position = r.Position;
        cr.Size = r.Size;
        cr.Color = c;
        layer.AddChild(cr);
    }

    private static void AddPoly(Node2D layer, Vector2[] pts, Color c)
    {
        var p = new Polygon2D();
        p.Polygon = pts;
        p.Color = c;
        layer.AddChild(p);
    }

    private static void AddEllipse(Node2D layer, Vector2 center, float rx, float ry, Color c)
    {
        int steps = 24;
        var pts = new Vector2[steps];
        for (int i = 0; i < steps; i++)
        {
            float a = i * Mathf.Tau / steps;
            pts[i] = new Vector2(center.X + Mathf.Cos(a) * rx, center.Y + Mathf.Sin(a) * ry);
        }
        AddPoly(layer, pts, c);
    }
}

public static class Vector2Ext
{
    public static Rect2 ToRect2(this Vector2 pos, Vector2 size) => new Rect2(pos, size);
}
