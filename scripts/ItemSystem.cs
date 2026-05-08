using Godot;
using System.Collections.Generic;

/// Cypher items the player can carry (max 3) and use from the hotkey I menu.
public class CypherItem
{
    public string Name        { get; set; } = "";
    public string Description { get; set; } = "";
    public string EffectType  { get; set; } = ""; // "might" | "speed" | "intellect" | "skill"
    public int    EffectValue { get; set; }         // amount to restore
    public string TempSkill   { get; set; } = "";   // temporary skill name (for "skill" type)

    // ── Item catalogue ────────────────────────────────────────
    public static readonly CypherItem RestorativeDraught = new()
    {
        Name = "Restorative Draught",
        Description = "Moonbloom and iron-root. Restores 8 Might.",
        EffectType  = "might",
        EffectValue = 8,
    };

    public static readonly CypherItem PixDust = new()
    {
        Name = "Pix Dust",
        Description = "Iridescent fae dust — sharpens reflexes. Restores 6 Speed.",
        EffectType  = "speed",
        EffectValue = 6,
    };

    public static readonly CypherItem HaruspexCharm = new()
    {
        Name = "Haruspex Charm",
        Description = "Aofie's charm. Grants temporary Persuasion for one scene.",
        EffectType  = "skill",
        TempSkill   = "Persuasion",
        EffectValue = 1,
    };

    public static readonly CypherItem CoalSmokeBomb = new()
    {
        Name = "Coal Smoke Bomb",
        Description = "Iron-cased smoke charge. Stuns all nearby enemies for 3 seconds.",
        EffectType  = "smoke",
        EffectValue = 3,
    };

    public static CypherItem Clone(CypherItem src) => new()
    {
        Name = src.Name, Description = src.Description,
        EffectType = src.EffectType, EffectValue = src.EffectValue, TempSkill = src.TempSkill,
    };
}

/// Inventory canvas layer — shown/hidden with I key. Max 3 items.
public partial class InventoryUI : Node2D
{
    public const int MaxItems = 3;

    private const float PanelW    = 420f;
    private const float SlotH     = 74f;
    private const float IconSize  = 52f;
    private const float HeaderH   = 36f;
    private const float FooterH   = 24f;
    private const float SlotPad   = 10f;

    private float _vw, _vh;
    private int   _hoverSlot = -1;

    // Populated each _Draw so _Input can hit-test
    private readonly List<Rect2> _slotRects = new();

    public override void _Ready()
    {
        var vp = GetViewport()?.GetVisibleRect().Size ?? new Vector2(1280, 720);
        _vw = vp.X;
        _vh = vp.Y;
    }

    public override void _Process(double _delta)
    {
        if (IsInsideTree()) QueueRedraw();
    }

    // ── Panel geometry helpers ─────────────────────────────────
    private (float px, float py, float ph) PanelDims()
    {
        int count = Mathf.Max(1, GameState.Instance.Inventory.Count);
        float ph   = HeaderH + count * (SlotH + SlotPad) + FooterH + 6f;
        float px   = _vw * 0.5f - PanelW * 0.5f;
        float py   = _vh * 0.5f - ph  * 0.5f;
        return (px, py, ph);
    }

    public override void _Draw()
    {
        if (!Visible) return;

        var items = GameState.Instance.Inventory;
        var (px, py, ph) = PanelDims();

        // ── Panel shell ──────────────────────────────────────────
        DrawRect(new Rect2(px, py, PanelW, ph), new Color(0.04f, 0.03f, 0.01f, 0.96f));
        // Outer gold border
        DrawRect(new Rect2(px, py, PanelW, ph),      new Color(0.60f, 0.42f, 0.12f), false, 2f);
        // Inner thin border
        DrawRect(new Rect2(px+3, py+3, PanelW-6, ph-6), new Color(0.28f, 0.18f, 0.05f), false, 1f);

        // ── Header ───────────────────────────────────────────────
        DrawRect(new Rect2(px, py, PanelW, HeaderH), new Color(0.10f, 0.07f, 0.02f));
        DrawRect(new Rect2(px, py+HeaderH-1, PanelW, 1), new Color(0.55f, 0.38f, 0.10f));
        DrawString(ThemeDB.FallbackFont,
                   new Vector2(px + PanelW * 0.5f, py + HeaderH - 8f),
                   "CYPHERS",
                   HorizontalAlignment.Center, -1, 15, new Color(0.92f, 0.74f, 0.22f));
        DrawString(ThemeDB.FallbackFont,
                   new Vector2(px + PanelW - 14f, py + HeaderH - 8f),
                   "[I]",
                   HorizontalAlignment.Right, -1, 10, new Color(0.48f, 0.36f, 0.14f));

        // ── Empty state ──────────────────────────────────────────
        if (items.Count == 0)
        {
            DrawString(ThemeDB.FallbackFont,
                       new Vector2(px + PanelW * 0.5f, py + HeaderH + 44f),
                       "No cyphers carried.",
                       HorizontalAlignment.Center, -1, 12, new Color(0.42f, 0.33f, 0.18f));
            DrawFooter(px, py, ph);
            return;
        }

        // ── Slots ─────────────────────────────────────────────────
        _slotRects.Clear();
        for (int i = 0; i < items.Count && i < MaxItems; i++)
        {
            float sy = py + HeaderH + SlotPad * 0.5f + i * (SlotH + SlotPad);
            var   slotRect = new Rect2(px + 8f, sy, PanelW - 16f, SlotH);
            _slotRects.Add(slotRect);

            bool hovered = (i == _hoverSlot);
            Color slotBg = hovered
                ? new Color(0.18f, 0.13f, 0.05f, 0.95f)
                : new Color(0.09f, 0.06f, 0.02f, 0.92f);
            Color slotBorder = hovered
                ? new Color(0.75f, 0.55f, 0.18f)
                : new Color(0.35f, 0.24f, 0.07f, 0.80f);

            DrawRect(slotRect, slotBg);
            DrawRect(slotRect, slotBorder, false, 1.5f);

            // ── Icon cell ──────────────────────────────────────────
            float ix = slotRect.Position.X + 6f;
            float iy = slotRect.Position.Y + (SlotH - IconSize) * 0.5f;
            var   iconRect = new Rect2(ix, iy, IconSize, IconSize);
            DrawItemIcon(iconRect, items[i]);

            // Slot number badge (top-left corner of icon)
            DrawRect(new Rect2(ix, iy, 14f, 14f), new Color(0.06f, 0.04f, 0.01f, 0.90f));
            DrawString(ThemeDB.FallbackFont,
                       new Vector2(ix + 7f, iy + 11f),
                       $"{i + 1}",
                       HorizontalAlignment.Center, -1, 10, new Color(0.85f, 0.68f, 0.28f));

            // ── Text area ──────────────────────────────────────────
            float tx = ix + IconSize + 8f;
            float tw = slotRect.End.X - tx - 6f;

            // Item name
            DrawString(ThemeDB.FallbackFont,
                       new Vector2(tx, slotRect.Position.Y + 16f),
                       items[i].Name,
                       HorizontalAlignment.Left, (int)tw, 13,
                       new Color(0.95f, 0.85f, 0.55f));

            // Description (smaller)
            DrawString(ThemeDB.FallbackFont,
                       new Vector2(tx, slotRect.Position.Y + 31f),
                       items[i].Description,
                       HorizontalAlignment.Left, (int)tw, 10,
                       new Color(0.60f, 0.50f, 0.30f));

            // Effect tag
            string tag = EffectTag(items[i]);
            Color tagCol = EffectTagColor(items[i]);
            DrawString(ThemeDB.FallbackFont,
                       new Vector2(tx, slotRect.Position.Y + 54f),
                       tag,
                       HorizontalAlignment.Left, -1, 10, tagCol);

            // "Click / press key to use" hint on hover
            if (hovered)
            {
                DrawString(ThemeDB.FallbackFont,
                           new Vector2(slotRect.End.X - 8f, slotRect.Position.Y + 54f),
                           "← USE",
                           HorizontalAlignment.Right, -1, 10, new Color(0.90f, 0.78f, 0.30f, 0.85f));
            }
        }

        DrawFooter(px, py, ph);
    }

    private void DrawFooter(float px, float py, float ph)
    {
        float fy = py + ph - FooterH;
        DrawRect(new Rect2(px, fy, PanelW, 1f), new Color(0.28f, 0.18f, 0.05f));
        DrawString(ThemeDB.FallbackFont,
                   new Vector2(px + PanelW * 0.5f, fy + FooterH - 6f),
                   "Press 1/2/3 or click to use  ·  I to close",
                   HorizontalAlignment.Center, -1, 10, new Color(0.38f, 0.30f, 0.14f));
    }

    // ── Per-item drawn icon ───────────────────────────────────────────────────
    private void DrawItemIcon(Rect2 r, CypherItem item)
    {
        float cx = r.Position.X + r.Size.X * 0.5f;
        float cy = r.Position.Y + r.Size.Y * 0.5f;
        float s  = r.Size.X;   // icon cell size

        // Dark inset background
        DrawRect(r, new Color(0.05f, 0.04f, 0.02f, 0.85f));
        DrawRect(r, new Color(0.22f, 0.16f, 0.06f, 0.60f), false, 1f);

        switch (item.Name)
        {
            case "Restorative Draught":
                DrawPotionBottle(cx, cy, s, new Color(0.85f, 0.18f, 0.12f), new Color(1f, 0.35f, 0.25f));
                break;
            case "Pix Dust":
                DrawPixDust(cx, cy, s);
                break;
            case "Haruspex Charm":
                DrawAmulet(cx, cy, s);
                break;
            case "Coal Smoke Bomb":
                DrawSmokeBomb(cx, cy, s);
                break;
            default:
                // Generic glowing orb for unknown items
                DrawCircle(new Vector2(cx, cy), s * 0.28f, new Color(0.55f, 0.45f, 0.20f, 0.80f));
                DrawCircle(new Vector2(cx - s * 0.06f, cy - s * 0.06f), s * 0.10f,
                           new Color(0.85f, 0.78f, 0.55f, 0.60f));
                break;
        }
    }

    // ── Icon sub-routines ─────────────────────────────────────────────────────

    /// Red/crimson potion bottle with glowing liquid and cork stopper.
    private void DrawPotionBottle(float cx, float cy, float s, Color liquid, Color glow)
    {
        float bw = s * 0.30f;   // bottle body width
        float bh = s * 0.46f;   // bottle body height
        float nx = s * 0.12f;   // neck width
        float nh = s * 0.16f;   // neck height

        // Glow halo
        DrawCircle(new Vector2(cx, cy + s * 0.06f), s * 0.32f, new Color(liquid.R, liquid.G, liquid.B, 0.18f));

        // Bottle body
        DrawRect(new Rect2(cx - bw * 0.5f, cy - bh * 0.5f + s * 0.08f, bw, bh),
                 new Color(0.12f, 0.04f, 0.04f, 0.90f));
        // Liquid fill (inner, 70% height)
        DrawRect(new Rect2(cx - bw * 0.5f + 2, cy - bh * 0.5f + s * 0.08f + bh * 0.30f, bw - 4, bh * 0.70f),
                 new Color(liquid.R, liquid.G, liquid.B, 0.82f));
        // Glass highlight
        DrawRect(new Rect2(cx - bw * 0.5f + 2, cy - bh * 0.5f + s * 0.10f, 3, bh * 0.50f),
                 new Color(1f, 0.9f, 0.9f, 0.35f));

        // Bottle neck
        DrawRect(new Rect2(cx - nx * 0.5f, cy - bh * 0.5f + s * 0.08f - nh, nx, nh),
                 new Color(0.12f, 0.04f, 0.04f, 0.90f));
        // Cork
        DrawRect(new Rect2(cx - nx * 0.5f - 1, cy - bh * 0.5f + s * 0.08f - nh - 5, nx + 2, 6),
                 new Color(0.52f, 0.32f, 0.10f));
        // Cork highlight
        DrawRect(new Rect2(cx - nx * 0.5f, cy - bh * 0.5f + s * 0.08f - nh - 4, 2, 4),
                 new Color(0.68f, 0.46f, 0.20f));

        // Bubble in liquid
        DrawCircle(new Vector2(cx + bw * 0.15f, cy + s * 0.05f), 2.5f,
                   new Color(glow.R, glow.G, glow.B, 0.55f));
    }

    /// Pix dust: iridescent orb radiating sparkles in blue-green-gold.
    private void DrawPixDust(float cx, float cy, float s)
    {
        // Glow aura layers
        DrawCircle(new Vector2(cx, cy), s * 0.34f, new Color(0.20f, 0.80f, 0.70f, 0.12f));
        DrawCircle(new Vector2(cx, cy), s * 0.22f, new Color(0.30f, 0.90f, 0.75f, 0.22f));
        // Core orb
        DrawCircle(new Vector2(cx, cy), s * 0.16f, new Color(0.55f, 0.95f, 0.82f, 0.90f));
        DrawCircle(new Vector2(cx - s*0.04f, cy - s*0.04f), s * 0.06f,
                   new Color(1f, 1f, 1f, 0.70f));   // highlight

        // Sparkle rays (8 directions)
        Color[] sparkColors = {
            new Color(0.30f, 0.92f, 0.78f), new Color(0.82f, 0.92f, 0.25f),
            new Color(0.55f, 0.65f, 1.0f),  new Color(0.25f, 1.0f,  0.60f),
        };
        float[] angles  = { 0f, 0.79f, 1.57f, 2.36f, 3.14f, 3.93f, 4.71f, 5.50f };
        float[] radii   = { 0.28f, 0.22f, 0.30f, 0.20f, 0.26f, 0.24f, 0.28f, 0.22f };
        float[] lengths = { 0.10f, 0.07f, 0.12f, 0.07f, 0.10f, 0.08f, 0.11f, 0.07f };
        for (int k = 0; k < angles.Length; k++)
        {
            float ang = angles[k];
            float r0  = s * 0.17f;
            float r1  = s * (radii[k] + lengths[k]);
            var   col = sparkColors[k % sparkColors.Length];
            DrawLine(new Vector2(cx + Mathf.Cos(ang) * r0, cy + Mathf.Sin(ang) * r0),
                     new Vector2(cx + Mathf.Cos(ang) * r1, cy + Mathf.Sin(ang) * r1),
                     new Color(col.R, col.G, col.B, 0.80f), 1.5f);
        }

        // Floating dust motes (small diamonds)
        (float ox, float oy, Color mc)[] motes = {
            (-s*0.28f, -s*0.18f, sparkColors[0]),
            ( s*0.25f, -s*0.22f, sparkColors[1]),
            (-s*0.20f,  s*0.24f, sparkColors[2]),
            ( s*0.30f,  s*0.16f, sparkColors[3]),
        };
        foreach (var (ox, oy, mc) in motes)
        {
            DrawRect(new Rect2(cx + ox - 2f, cy + oy - 2f, 4f, 4f),
                     new Color(mc.R, mc.G, mc.B, 0.70f));
        }
    }

    /// Haruspex Charm: medallion with eye symbol and arcane ring.
    private void DrawAmulet(float cx, float cy, float s)
    {
        float r = s * 0.30f;

        // Chain link (top)
        DrawRect(new Rect2(cx - 3f, cy - r - 8f, 6f, 8f), new Color(0.55f, 0.42f, 0.15f));
        DrawRect(new Rect2(cx - 4f, cy - r - 10f, 8f, 3f), new Color(0.55f, 0.42f, 0.15f));

        // Outer ring glow
        DrawCircle(new Vector2(cx, cy), r + 5f, new Color(0.72f, 0.55f, 0.12f, 0.20f));
        // Medallion body
        DrawCircle(new Vector2(cx, cy), r, new Color(0.30f, 0.20f, 0.05f));
        // Gold ring
        DrawArc(new Vector2(cx, cy), r, 0f, Mathf.Tau, 32, new Color(0.72f, 0.52f, 0.14f), 2.5f);
        // Inner circle
        DrawCircle(new Vector2(cx, cy), r * 0.65f, new Color(0.18f, 0.10f, 0.02f));
        DrawArc(new Vector2(cx, cy), r * 0.65f, 0f, Mathf.Tau, 24, new Color(0.55f, 0.38f, 0.10f), 1.5f);

        // Eye symbol
        // White of eye
        float ew = r * 0.55f;
        float eh = r * 0.30f;
        DrawRect(new Rect2(cx - ew * 0.5f, cy - eh * 0.5f, ew, eh), new Color(0.85f, 0.80f, 0.65f, 0.90f));
        // Iris
        DrawCircle(new Vector2(cx, cy), eh * 0.40f, new Color(0.12f, 0.35f, 0.68f));
        // Pupil
        DrawCircle(new Vector2(cx, cy), eh * 0.18f, new Color(0.03f, 0.02f, 0.01f));
        // Iris highlight
        DrawCircle(new Vector2(cx - eh*0.12f, cy - eh*0.12f), eh * 0.08f, new Color(0.90f, 0.90f, 1f, 0.70f));

        // Corner rune marks (small dots at N/E/S/W of inner ring)
        for (int k = 0; k < 4; k++)
        {
            float a = k * Mathf.Pi * 0.5f + Mathf.Pi * 0.25f;
            DrawCircle(new Vector2(cx + Mathf.Cos(a) * r * 0.82f, cy + Mathf.Sin(a) * r * 0.82f),
                       2f, new Color(0.72f, 0.52f, 0.14f));
        }
    }

    /// Coal Smoke Bomb: dark iron sphere with fuse and wisp of smoke.
    private void DrawSmokeBomb(float cx, float cy, float s)
    {
        float r = s * 0.28f;

        // Fuse cord (squiggly line)
        DrawLine(new Vector2(cx + 3f, cy - r),
                 new Vector2(cx + 6f, cy - r - 5f), new Color(0.55f, 0.38f, 0.18f), 1.5f);
        DrawLine(new Vector2(cx + 6f, cy - r - 5f),
                 new Vector2(cx + 4f, cy - r - 9f), new Color(0.55f, 0.38f, 0.18f), 1.5f);
        DrawLine(new Vector2(cx + 4f, cy - r - 9f),
                 new Vector2(cx + 7f, cy - r - 13f), new Color(0.55f, 0.38f, 0.18f), 1.5f);
        // Fuse ember tip
        DrawCircle(new Vector2(cx + 7f, cy - r - 13f), 2.5f, new Color(0.95f, 0.60f, 0.10f));

        // Smoke wisps above fuse tip
        Color smokeCol = new Color(0.45f, 0.45f, 0.50f, 0.45f);
        DrawCircle(new Vector2(cx + 6f, cy - r - 18f), 3.5f, smokeCol);
        DrawCircle(new Vector2(cx + 9f, cy - r - 22f), 2.5f, new Color(smokeCol.R, smokeCol.G, smokeCol.B, 0.28f));
        DrawCircle(new Vector2(cx + 5f, cy - r - 26f), 1.8f, new Color(smokeCol.R, smokeCol.G, smokeCol.B, 0.16f));

        // Bomb body — dark iron sphere
        DrawCircle(new Vector2(cx, cy), r + 2f, new Color(0.12f, 0.12f, 0.14f, 0.40f)); // shadow
        DrawCircle(new Vector2(cx, cy), r, new Color(0.18f, 0.18f, 0.20f));
        // Highlight (top-left)
        DrawCircle(new Vector2(cx - r * 0.30f, cy - r * 0.30f), r * 0.28f,
                   new Color(0.38f, 0.38f, 0.42f, 0.60f));
        // Specular dot
        DrawCircle(new Vector2(cx - r * 0.35f, cy - r * 0.35f), r * 0.10f,
                   new Color(0.72f, 0.72f, 0.78f, 0.80f));

        // Band seam around equator
        DrawArc(new Vector2(cx, cy), r, Mathf.Pi * 0.15f, Mathf.Pi * 0.85f, 16,
                new Color(0.12f, 0.12f, 0.14f), 1.5f);
        DrawArc(new Vector2(cx, cy), r, Mathf.Pi * 1.15f, Mathf.Pi * 1.85f, 16,
                new Color(0.28f, 0.28f, 0.32f), 1f);
    }

    // ── Effect helpers ────────────────────────────────────────────────────────
    private static string EffectTag(CypherItem item) => item.EffectType switch
    {
        "might"     => $"▲ +{item.EffectValue} Might",
        "speed"     => $"▲ +{item.EffectValue} Speed",
        "intellect" => $"▲ +{item.EffectValue} Intellect",
        "skill"     => $"★ Temp Skill: {item.TempSkill}",
        "smoke"     => $"⊕ Stun nearby enemies {item.EffectValue}s",
        _           => "",
    };

    private static Color EffectTagColor(CypherItem item) => item.EffectType switch
    {
        "might"     => new Color(0.90f, 0.32f, 0.25f),
        "speed"     => new Color(0.32f, 0.88f, 0.42f),
        "intellect" => new Color(0.40f, 0.62f, 0.95f),
        "skill"     => new Color(0.90f, 0.82f, 0.35f),
        "smoke"     => new Color(0.65f, 0.65f, 0.70f),
        _           => new Color(0.55f, 0.50f, 0.35f),
    };

    // ── Input ─────────────────────────────────────────────────────────────────
    public override void _Input(InputEvent ev)
    {
        if (!Visible) return;

        // Keyboard number keys
        if (ev is InputEventKey key && key.Pressed && !key.Echo)
        {
            int slot = key.Keycode switch
            {
                Key.Key1 => 0, Key.Key2 => 1, Key.Key3 => 2, _ => -1
            };
            if (slot >= 0 && slot < GameState.Instance.Inventory.Count)
            {
                UseItem(slot);
                GetViewport().SetInputAsHandled();
            }
            return;
        }

        // Mouse motion → hover highlight
        if (ev is InputEventMouseMotion mm)
        {
            int prev = _hoverSlot;
            _hoverSlot = -1;
            for (int i = 0; i < _slotRects.Count; i++)
                if (_slotRects[i].HasPoint(mm.Position)) { _hoverSlot = i; break; }
            if (_hoverSlot != prev) QueueRedraw();
            return;
        }

        // Left-click → use hovered slot
        if (ev is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left)
        {
            if (_hoverSlot >= 0 && _hoverSlot < GameState.Instance.Inventory.Count)
            {
                UseItem(_hoverSlot);
                GetViewport().SetInputAsHandled();
            }
        }
    }

    private void UseItem(int index)
    {
        var items = GameState.Instance.Inventory;
        if (index < 0 || index >= items.Count) return;

        var item = items[index];
        var stats = GameState.Instance.Stats;

        switch (item.EffectType)
        {
            case "might":
                stats.Heal(item.EffectValue);
                break;
            case "speed":
                stats.RecoverSpeed(item.EffectValue);
                break;
            case "intellect":
                stats.IntellectCurrent = System.Math.Min(stats.IntellectMax, stats.IntellectCurrent + item.EffectValue);
                break;
            case "skill":
                if (!string.IsNullOrEmpty(item.TempSkill) && !stats.HasSkill(item.TempSkill))
                {
                    stats.Skills.Add(item.TempSkill);
                    GameState.Instance.SetFlag($"temp_skill_{item.TempSkill}");
                }
                break;
            case "smoke":
                CombatManager.Instance?.UseSmokeBomb(160f, item.EffectValue);
                break;
        }

        items.RemoveAt(index);
        _hoverSlot = -1;
        GameState.Instance.SetFlag("item_used");
        if (item.EffectType != "smoke") CombatManager.Instance?.ShowItemUsePopup(item.Name);
        AudioManager.Instance?.PlaySfx(AudioManager.SfxType.ItemUse);
        QueueRedraw();
    }
}
