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
        Description = "Covers escape. Restores 4 Speed.",
        EffectType  = "speed",
        EffectValue = 4,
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

    private float _vw, _vh;
    private bool  _visible_state;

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

    public override void _Draw()
    {
        if (!Visible) return;

        var items = GameState.Instance.Inventory;

        // Panel background
        float pw = 340f;
        float ph = 200f;
        float px = _vw * 0.5f - pw * 0.5f;
        float py = _vh * 0.5f - ph * 0.5f;

        DrawRect(new Rect2(px, py, pw, ph), new Color(0.06f, 0.04f, 0.02f, 0.94f));
        DrawRect(new Rect2(px, py, pw, ph), new Color(0.60f, 0.42f, 0.12f, 0.90f), false, 2f);

        DrawString(ThemeDB.FallbackFont, new Vector2(px + pw * 0.5f - 60f, py + 20f),
                   "CYPHERS  [I to close]",
                   HorizontalAlignment.Left, -1, 14, new Color(0.90f, 0.70f, 0.20f));

        if (items.Count == 0)
        {
            DrawString(ThemeDB.FallbackFont, new Vector2(px + 20f, py + 70f),
                       "No cyphers carried.",
                       HorizontalAlignment.Left, -1, 12, new Color(0.50f, 0.40f, 0.25f));
            return;
        }

        for (int i = 0; i < items.Count && i < MaxItems; i++)
        {
            float iy = py + 42f + i * 48f;
            DrawRect(new Rect2(px + 12f, iy, pw - 24f, 40f), new Color(0.10f, 0.07f, 0.03f, 0.88f));
            DrawRect(new Rect2(px + 12f, iy, pw - 24f, 40f), new Color(0.38f, 0.26f, 0.08f, 0.70f), false, 1f);
            DrawString(ThemeDB.FallbackFont, new Vector2(px + 20f, iy + 14f),
                       $"[{i+1}] {items[i].Name}",
                       HorizontalAlignment.Left, -1, 13, new Color(0.92f, 0.82f, 0.55f));
            DrawString(ThemeDB.FallbackFont, new Vector2(px + 20f, iy + 28f),
                       items[i].Description,
                       HorizontalAlignment.Left, (int)(pw - 40f), 10, new Color(0.62f, 0.52f, 0.32f));
        }
    }

    public override void _Input(InputEvent ev)
    {
        if (!Visible) return;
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
        }

        items.RemoveAt(index);
        CombatManager.Instance?.ShowItemUsePopup(item.Name);
        AudioManager.Instance?.PlaySfx(AudioManager.SfxType.ItemUse);
        QueueRedraw();
    }
}
