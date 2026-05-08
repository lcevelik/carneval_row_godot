using Godot;
using System.Collections.Generic;

/// Singleton — tracks and displays in-game achievements.
/// Unlocked state stored as GameState flags with prefix "ach_".
public partial class AchievementSystem : Node
{
    public static AchievementSystem Instance { get; private set; } = null!;

    private record AchData(string Id, string Title, string Desc);

    private static readonly AchData[] All =
    {
        new("first_steps",    "First Steps",                "Set foot in The Burgue"),
        new("full_tour",      "The Full Row",               "Visit all 9 districts"),
        new("inspector_eye",  "Inspector's Eye",            "Begin the constabulary investigation"),
        new("contraband",     "Contraband Runner",          "Begin the docklands escape"),
        new("first_blood",    "First Blood",                "Win your first fight"),
        new("vampire_slayer", "True Death",                 "Slay one of the undying"),
        new("veteran",        "Veteran of the Row",         "Defeat 10 enemies"),
        new("well_supplied",  "Well Supplied",              "Use a cypher item"),
        new("silver_tongue",  "Silver Tongue",              "Pass a dialogue skill check"),
        new("rising_power",   "Rising Power",               "Reach character level 5"),
        new("storyteller",    "The Cartographer's Daughter","Complete the main story"),
        new("full_house",     "The Full Carnival",          "Meet all 6 canonical figures of the Row"),
        new("pillar",         "Pillar of the Community",    "Reach Trusted standing with a faction"),
        new("pack_rat",       "Well Equipped",              "Carry 3 cyphers simultaneously"),
        new("the_clear",      "District Defender",          "Drive the darkness from one of The Burgue's districts"),
        new("investigator",   "The Investigation",          "Follow the thread from Precinct 6 to its source"),
        new("allied",         "Friends in Dark Places",     "Earn the trust of the Black Ravens"),
        new("archivist",      "The Record Keeper",          "Ensure Tourmaline's testimonies survive"),
        new("all_archetypes", "Every Path Walked",          "Discover the unique opening for each of the 5 archetypes"),
    };

    // ── Popup state ───────────────────────────────────────────────
    private readonly Queue<AchData> _queue  = new();
    private Panel?   _panel;
    private Label?   _titleLabel;
    private Label?   _descLabel;
    private float    _showTimer;
    private bool     _showing;
    private const float ShowDuration = 3.8f;

    // ── Polling ───────────────────────────────────────────────────
    private float _pollTimer;

    // ── Lifecycle ─────────────────────────────────────────────────
    public override void _Ready()
    {
        Instance = this;
        BuildPopup();
    }

    public override void _Process(double delta)
    {
        _pollTimer += (float)delta;
        if (_pollTimer >= 1.0f)
        {
            _pollTimer = 0f;
            PollConditions();
        }

        if (!_showing || _panel == null) return;

        _showTimer -= (float)delta;
        // Fade-out during last 0.8 s
        if (_showTimer <= 0.8f)
            _panel.Modulate = new Color(1f, 1f, 1f, Mathf.Clamp(_showTimer / 0.8f, 0f, 1f));

        if (_showTimer <= 0f)
        {
            _showing = false;
            _panel.Visible = false;
            if (_queue.Count > 0) ShowNext();
        }
    }

    // ── Condition checks ──────────────────────────────────────────
    private void PollConditions()
    {
        var gs    = GameState.Instance;
        var stats = gs.Stats;
        var fs    = FactionSystem.Instance;

        Check("first_steps",    gs.HasFlag("game_started"));

        Check("full_tour",      gs.HasFlag("at_carnival_row") && gs.HasFlag("at_docklands") &&
                                gs.HasFlag("at_black_row")    && gs.HasFlag("at_underneath") &&
                                gs.HasFlag("at_apothecary")   && gs.HasFlag("at_tetterby") &&
                                gs.HasFlag("at_finistere")    && gs.HasFlag("at_precinct6"));

        Check("inspector_eye",  gs.HasFlag("at_precinct6") && stats.Archetype == "Inspector");
        Check("contraband",     gs.HasFlag("at_docklands") && stats.Archetype == "Smuggler");

        Check("first_blood",    gs.HasFlag("first_enemy_killed"));
        Check("vampire_slayer", gs.HasFlag("vampire_killed"));
        Check("veteran",        gs.HasFlag("kills_10"));
        Check("well_supplied",  gs.HasFlag("item_used"));
        Check("silver_tongue",  gs.HasFlag("skill_check_passed"));
        Check("rising_power",   stats.Level >= 5);
        Check("storyteller",    gs.HasFlag("game_complete"));

        Check("full_house",     gs.HasFlag("philo_talked")     && gs.HasFlag("aofie_talked") &&
                                gs.HasFlag("mabel_talked")     && gs.HasFlag("tourmaline_talked") &&
                                gs.HasFlag("bottom_talked")    && gs.HasFlag("foxglove_talked"));

        Check("pillar",         fs != null &&
                                (fs.GetReputation(FactionSystem.Faction.Constabulary) >= 8  ||
                                 fs.GetReputation(FactionSystem.Faction.BlackRavens)   >= 8  ||
                                 fs.GetReputation(FactionSystem.Faction.Community)     >= 8));

        Check("pack_rat",       gs.Inventory.Count >= 3);

        Check("the_clear",      gs.HasFlag("market_thugs_defeated")    ||
                                gs.HasFlag("dock_ravens_defeated")      ||
                                gs.HasFlag("vampire_beneath_defeated")  ||
                                gs.HasFlag("marrok_blackrow_defeated")  ||
                                gs.HasFlag("dreamsallow_finistere_defeated"));

        Check("investigator",   gs.HasFlag("mabel_testimony_given"));
        Check("allied",         gs.HasFlag("moonshadow_allied"));

        Check("archivist",      gs.HasFlag("tourmaline_testimony_sent")   ||
                                gs.HasFlag("tourmaline_testimony_hidden")  ||
                                gs.HasFlag("tourmaline_testimony_burned"));

        Check("all_archetypes", gs.HasFlag("game_started") &&
                                (gs.HasFlag("inspector_path") || gs.HasFlag("constable_path")) &&
                                gs.HasFlag("smuggler_path")   &&
                                gs.HasFlag("faerie_path")     &&
                                gs.HasFlag("soldier_path")    &&
                                gs.HasFlag("mima_path"));
    }

    private void Check(string id, bool condition)
    {
        string flag = $"ach_{id}";
        if (!condition || GameState.Instance.HasFlag(flag)) return;
        GameState.Instance.SetFlag(flag);
        var ach = System.Array.Find(All, a => a.Id == id);
        if (ach != null) Enqueue(ach);
    }

    // ── Popup queue ───────────────────────────────────────────────
    private void Enqueue(AchData ach)
    {
        _queue.Enqueue(ach);
        if (!_showing) ShowNext();
    }

    private void ShowNext()
    {
        if (_queue.Count == 0 || _panel == null) return;
        var ach = _queue.Dequeue();
        _titleLabel!.Text = ach.Title;
        _descLabel!.Text  = ach.Desc;
        _panel.Modulate = Colors.White;
        _panel.Visible  = true;
        _showTimer = ShowDuration;
        _showing   = true;
    }

    // ── Build the notification panel ──────────────────────────────
    private void BuildPopup()
    {
        const float PW = 330f, PH = 72f;

        var cl = new CanvasLayer { Layer = 150, Name = "AchievementLayer" };
        AddChild(cl);

        _panel = new Panel { Size = new Vector2(PW, PH), Visible = false };

        // Style: dark parchment background + amber border
        var style = new StyleBoxFlat
        {
            BgColor               = new Color(0.04f, 0.03f, 0.01f, 0.96f),
            BorderColor           = new Color(0.72f, 0.52f, 0.14f),
            BorderWidthTop        = 2,
            BorderWidthBottom     = 2,
            BorderWidthLeft       = 2,
            BorderWidthRight      = 2,
            CornerRadiusTopLeft   = 4,
            CornerRadiusTopRight  = 4,
            CornerRadiusBottomLeft  = 4,
            CornerRadiusBottomRight = 4,
        };
        _panel.AddThemeStyleboxOverride("panel", style);

        // Anchor to top-right
        _panel.AnchorLeft  = 1f; _panel.AnchorRight  = 1f;
        _panel.AnchorTop   = 0f; _panel.AnchorBottom = 0f;
        _panel.Position    = new Vector2(-PW - 12f, 14f);

        // Amber header strip
        var header = new ColorRect
        {
            Color    = new Color(0.12f, 0.08f, 0.02f),
            Size     = new Vector2(PW, 18f),
            Position = Vector2.Zero,
        };
        _panel.AddChild(header);

        // Trophy icon character
        var icon = new Label
        {
            Text     = "★",
            Position = new Vector2(6f, 0f),
            Size     = new Vector2(20f, 18f),
        };
        icon.AddThemeColorOverride("font_color", new Color(0.85f, 0.62f, 0.14f));
        icon.AddThemeFontSizeOverride("font_size", 12);
        header.AddChild(icon);

        var headerText = new Label
        {
            Text     = "Achievement Unlocked",
            Position = new Vector2(22f, 1f),
            Size     = new Vector2(PW - 28f, 16f),
        };
        headerText.AddThemeColorOverride("font_color", new Color(0.78f, 0.58f, 0.18f));
        headerText.AddThemeFontSizeOverride("font_size", 11);
        header.AddChild(headerText);

        // Achievement title
        _titleLabel = new Label
        {
            Position = new Vector2(10f, 22f),
            Size     = new Vector2(PW - 16f, 22f),
        };
        _titleLabel.AddThemeColorOverride("font_color", new Color(0.95f, 0.86f, 0.56f));
        _titleLabel.AddThemeFontSizeOverride("font_size", 15);
        _panel.AddChild(_titleLabel);

        // Achievement description
        _descLabel = new Label
        {
            Position       = new Vector2(10f, 46f),
            Size           = new Vector2(PW - 16f, 22f),
            AutowrapMode   = TextServer.AutowrapMode.WordSmart,
        };
        _descLabel.AddThemeColorOverride("font_color", new Color(0.58f, 0.48f, 0.28f));
        _descLabel.AddThemeFontSizeOverride("font_size", 11);
        _panel.AddChild(_descLabel);

        cl.AddChild(_panel);
    }
}
