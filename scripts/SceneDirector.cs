using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

/// Root script. Manages rooms, NPC placement, dialogue lock/unlock, journal, exit zones, fade.
public partial class SceneDirector : Node2D
{
    public static SceneDirector Instance { get; private set; } = null!;
    public RoomScene.RoomId CurrentRoom => _currentRoom;

    // ── Node references ───────────────────────────────────────
    private RoomScene       _room   = null!;
    private Node            _npcs   = null!;
    private Node            _exits  = null!;
    private PlayerCharacter _player = null!;
    private CanvasLayer     _journalLayer  = null!;
    private Label           _locationLabel = null!;
    private ColorRect       _fadeOverlay   = null!;
    private MiniMapUI       _miniMap       = null!;
    private Button          _newGameBtn    = null!;
    private Label           _saveIndicator = null!;
    private RainUI          _rain          = null!;
    private Node                  _enemies          = null!;
    private InventoryUI           _inventoryUI      = null!;
    private CanvasLayer           _inventoryLayer   = null!;
    private MainMenuScene         _mainMenu         = null!;
    private CanvasLayer           _mainMenuLayer    = null!;
    private CharacterCreateScene  _charCreate       = null!;
    private CanvasLayer           _charCreateLayer  = null!;
    private CanvasLayer           _statsHudLayer    = null!;
    private CanvasLayer           _minimapLayer     = null!;
    private bool            _fading;
    private bool            _newGameConfirm;
    private bool            _screenshotTaken;
    private bool            _isPaused;
    private CanvasLayer?    _pauseLayer;

    // Outdoor rooms that get rain
    private static readonly HashSet<RoomScene.RoomId> OutdoorRooms = new()
        { RoomScene.RoomId.CarnivalRow, RoomScene.RoomId.Docklands };

    private RoomScene.RoomId _currentRoom = RoomScene.RoomId.Apartment;

    private static readonly Dictionary<string, RoomScene.RoomId> SceneKeyMap = new()
    {
        ["carnival_row"] = RoomScene.RoomId.CarnivalRow,
        ["docklands"]    = RoomScene.RoomId.Docklands,
        ["black_row"]    = RoomScene.RoomId.BlackRow,
        ["underneath"]   = RoomScene.RoomId.Underneath,
        ["apartment"]    = RoomScene.RoomId.Apartment,
    };

    private static readonly Random _rng = new();

    // ── NPC definitions ───────────────────────────────────────
    private record NpcDef(
        string DisplayName, string DialogueId,
        CharacterSprite.Race Race, CharacterSprite.Dir Facing,
        Color Skin, Color Hair, Color Cloth, Color Legs,
        Vector2 Position,
        string RequireFlag = "", string RequireNotFlag = "",
        bool Roam = false);

    private static readonly Dictionary<RoomScene.RoomId, NpcDef[]> RoomNpcs = new()
    {
        [RoomScene.RoomId.Apartment] = new NpcDef[]
        {
            new("Constable Krill", "krill_knock",
                CharacterSprite.Race.Human, CharacterSprite.Dir.Down,
                new Color(0.72f, 0.50f, 0.36f), new Color(0.18f, 0.14f, 0.24f),
                new Color(0.12f, 0.18f, 0.52f), new Color(0.08f, 0.10f, 0.28f),
                new Vector2(10 * 32f, 4 * 32f), RequireFlag: "game_started"),
        },
        [RoomScene.RoomId.CarnivalRow] = new NpcDef[]
        {
            new("Torin", "market_torin_check",
                CharacterSprite.Race.Trow, CharacterSprite.Dir.Down,
                new Color(0.55f, 0.60f, 0.65f), new Color(0.35f, 0.38f, 0.42f),
                new Color(0.28f, 0.30f, 0.32f), new Color(0.18f, 0.20f, 0.22f),
                new Vector2(8 * 32f, 5 * 32f), RequireFlag: "at_carnival_row"),
            new("Verity", "verity_intro",
                CharacterSprite.Race.Pix, CharacterSprite.Dir.Down,
                new Color(0.72f, 0.58f, 0.82f), new Color(0.42f, 0.20f, 0.60f),
                new Color(0.50f, 0.20f, 0.72f), new Color(0.30f, 0.10f, 0.45f),
                new Vector2(18 * 32f, 8 * 32f), RequireFlag: "met_verity"),
            new("Pix Merchant", "",
                CharacterSprite.Race.Pix, CharacterSprite.Dir.Left,
                new Color(0.65f, 0.52f, 0.78f), new Color(0.30f, 0.15f, 0.50f),
                new Color(0.40f, 0.15f, 0.55f), new Color(0.22f, 0.08f, 0.32f),
                new Vector2(5 * 32f, 3 * 32f), Roam: true),
            new("Worker", "",
                CharacterSprite.Race.Human, CharacterSprite.Dir.Right,
                new Color(0.78f, 0.62f, 0.48f), new Color(0.28f, 0.18f, 0.10f),
                new Color(0.30f, 0.26f, 0.22f), new Color(0.18f, 0.14f, 0.10f),
                new Vector2(14 * 32f, 10 * 32f), Roam: true),
        },
        [RoomScene.RoomId.Docklands] = new NpcDef[]
        {
            new("Torin", "dock_torin_post_check",
                CharacterSprite.Race.Trow, CharacterSprite.Dir.Right,
                new Color(0.55f, 0.60f, 0.65f), new Color(0.35f, 0.38f, 0.42f),
                new Color(0.25f, 0.28f, 0.30f), new Color(0.15f, 0.17f, 0.19f),
                new Vector2(14 * 32f, 5 * 32f), RequireFlag: "at_docklands"),
            new("Dock Worker", "",
                CharacterSprite.Race.Trow, CharacterSprite.Dir.Down,
                new Color(0.50f, 0.55f, 0.58f), new Color(0.30f, 0.33f, 0.36f),
                new Color(0.22f, 0.24f, 0.26f), new Color(0.12f, 0.13f, 0.14f),
                new Vector2(6 * 32f, 4 * 32f), Roam: true),
            new("Sailor", "",
                CharacterSprite.Race.Human, CharacterSprite.Dir.Left,
                new Color(0.80f, 0.65f, 0.50f), new Color(0.22f, 0.16f, 0.10f),
                new Color(0.20f, 0.28f, 0.38f), new Color(0.12f, 0.18f, 0.24f),
                new Vector2(18 * 32f, 7 * 32f), Roam: true),
        },
        [RoomScene.RoomId.BlackRow] = new NpcDef[]
        {
            new("Verity", "verity_testimony_delivery",
                CharacterSprite.Race.Pix, CharacterSprite.Dir.Down,
                new Color(0.72f, 0.58f, 0.82f), new Color(0.42f, 0.20f, 0.60f),
                new Color(0.50f, 0.20f, 0.72f), new Color(0.30f, 0.10f, 0.45f),
                new Vector2(8 * 32f, 6 * 32f), RequireFlag: "at_black_row"),
            new("Constable Krill", "krill_arrives",
                CharacterSprite.Race.Human, CharacterSprite.Dir.Left,
                new Color(0.72f, 0.50f, 0.36f), new Color(0.18f, 0.14f, 0.24f),
                new Color(0.12f, 0.18f, 0.52f), new Color(0.08f, 0.10f, 0.28f),
                new Vector2(16 * 32f, 8 * 32f), RequireFlag: "krill_ally"),
            new("Pix Child", "",
                CharacterSprite.Race.Pix, CharacterSprite.Dir.Down,
                new Color(0.68f, 0.55f, 0.78f), new Color(0.40f, 0.20f, 0.58f),
                new Color(0.35f, 0.18f, 0.48f), new Color(0.20f, 0.10f, 0.28f),
                new Vector2(12 * 32f, 4 * 32f), Roam: true),
        },
        [RoomScene.RoomId.Underneath] = new NpcDef[]
        {
            new("Verity", "",
                CharacterSprite.Race.Pix, CharacterSprite.Dir.Right,
                new Color(0.72f, 0.58f, 0.82f), new Color(0.42f, 0.20f, 0.60f),
                new Color(0.50f, 0.20f, 0.72f), new Color(0.30f, 0.10f, 0.45f),
                new Vector2(5 * 32f, 9 * 32f), RequireFlag: "at_underneath"),
            new("Crane", "underneath_junction",
                CharacterSprite.Race.Human, CharacterSprite.Dir.Left,
                new Color(0.68f, 0.42f, 0.30f), new Color(0.25f, 0.08f, 0.06f),
                new Color(0.60f, 0.08f, 0.06f), new Color(0.30f, 0.04f, 0.04f),
                new Vector2(16 * 32f, 9 * 32f), RequireFlag: "at_underneath",
                RequireNotFlag: "confronted_crane"),
        },

        // ── New canonical NPCs ────────────────────────────────

        [RoomScene.RoomId.Apothecary] = new NpcDef[]
        {
            new("Aofie Tsigani", "aofie_intro",
                CharacterSprite.Race.Human, CharacterSprite.Dir.Down,
                new Color(0.62f, 0.50f, 0.35f), new Color(0.28f, 0.12f, 0.06f),
                new Color(0.20f, 0.35f, 0.25f), new Color(0.12f, 0.22f, 0.16f),
                new Vector2(8 * 32f, 11 * 32f), RequireFlag: "at_apothecary"),
            new("Herb Vendor", "",
                CharacterSprite.Race.Human, CharacterSprite.Dir.Right,
                new Color(0.70f, 0.55f, 0.40f), new Color(0.30f, 0.22f, 0.14f),
                new Color(0.35f, 0.28f, 0.18f), new Color(0.22f, 0.18f, 0.10f),
                new Vector2(4 * 32f, 6 * 32f), Roam: true),
        },

        [RoomScene.RoomId.TetterbyHotel] = new NpcDef[]
        {
            new("Tourmaline Larou", "tourmaline_check",
                CharacterSprite.Race.Pix, CharacterSprite.Dir.Down,
                new Color(0.78f, 0.62f, 0.85f), new Color(0.45f, 0.22f, 0.65f),
                new Color(0.55f, 0.12f, 0.30f), new Color(0.35f, 0.08f, 0.18f),
                new Vector2(14 * 32f, 7 * 32f), RequireFlag: "at_tetterby"),
            new("Mabel Sulleypond", "mabel_check",
                CharacterSprite.Race.Human, CharacterSprite.Dir.Left,
                new Color(0.68f, 0.55f, 0.42f), new Color(0.35f, 0.25f, 0.15f),
                new Color(0.40f, 0.32f, 0.22f), new Color(0.24f, 0.18f, 0.12f),
                new Vector2(6 * 32f, 8 * 32f), RequireFlag: "at_tetterby"),
            new("Patron", "",
                CharacterSprite.Race.Human, CharacterSprite.Dir.Down,
                new Color(0.82f, 0.68f, 0.52f), new Color(0.32f, 0.22f, 0.12f),
                new Color(0.18f, 0.14f, 0.34f), new Color(0.10f, 0.08f, 0.20f),
                new Vector2(20 * 32f, 8 * 32f), Roam: true),
        },

        [RoomScene.RoomId.FinistereCrossing] = new NpcDef[]
        {
            new("Philo Philostrate", "philo_check",
                CharacterSprite.Race.Human, CharacterSprite.Dir.Down,
                new Color(0.72f, 0.55f, 0.40f), new Color(0.20f, 0.14f, 0.08f),
                new Color(0.22f, 0.28f, 0.48f), new Color(0.14f, 0.18f, 0.30f),
                new Vector2(14 * 32f, 7 * 32f), RequireFlag: "at_finistere"),
            new("Brannagh", "brannagh_check",
                CharacterSprite.Race.Human, CharacterSprite.Dir.Left,
                new Color(0.62f, 0.50f, 0.40f), new Color(0.30f, 0.20f, 0.14f),
                new Color(0.18f, 0.22f, 0.28f), new Color(0.10f, 0.12f, 0.16f),
                new Vector2(22 * 32f, 5 * 32f), RequireFlag: "tourmaline_testimony_sent"),
            new("Burgue Noble", "",
                CharacterSprite.Race.Human, CharacterSprite.Dir.Right,
                new Color(0.88f, 0.75f, 0.62f), new Color(0.45f, 0.30f, 0.15f),
                new Color(0.52f, 0.44f, 0.30f), new Color(0.32f, 0.26f, 0.18f),
                new Vector2(8 * 32f, 4 * 32f), Roam: true),
        },

        [RoomScene.RoomId.Precinct6] = new NpcDef[]
        {
            new("Officer Bottom", "bottom_intro",
                CharacterSprite.Race.Human, CharacterSprite.Dir.Down,
                new Color(0.75f, 0.58f, 0.42f), new Color(0.22f, 0.16f, 0.10f),
                new Color(0.12f, 0.18f, 0.52f), new Color(0.08f, 0.10f, 0.28f),
                new Vector2(8 * 32f, 5 * 32f), RequireFlag: "at_precinct6"),
            new("Moonshadow Foxglove", "moonshadow_check",
                CharacterSprite.Race.Pix, CharacterSprite.Dir.Left,
                new Color(0.50f, 0.42f, 0.62f), new Color(0.18f, 0.10f, 0.30f),
                new Color(0.10f, 0.10f, 0.12f), new Color(0.06f, 0.06f, 0.08f),
                new Vector2(12 * 32f, 9 * 32f), RequireFlag: "at_precinct6",
                RequireNotFlag: "moonshadow_allied"),
            new("Desk Constable", "",
                CharacterSprite.Race.Human, CharacterSprite.Dir.Down,
                new Color(0.78f, 0.62f, 0.46f), new Color(0.28f, 0.20f, 0.12f),
                new Color(0.14f, 0.20f, 0.48f), new Color(0.08f, 0.12f, 0.28f),
                new Vector2(14 * 32f, 4 * 32f), Roam: true),
        },
    };

    // ── Exit zone definitions ─────────────────────────────────
    // World-space position (centre of archway), target room, flag required to use exit
    private record ExitDef(
        Vector2 Position,
        RoomScene.RoomId Target,
        string Label,
        string RequireFlag = "");

    private static readonly Dictionary<RoomScene.RoomId, ExitDef[]> RoomExits = new()
    {
        [RoomScene.RoomId.Apartment] = new[]
        {
            // Door to the Row — unlocks after Krill scene sets act1_complete
            new ExitDef(new Vector2(21 * 32f, 8 * 32f), RoomScene.RoomId.CarnivalRow,
                        "→ Carnival Row", "act1_complete"),
        },
        [RoomScene.RoomId.CarnivalRow] = new[]
        {
            // Back to apartment (always once you've been there)
            new ExitDef(new Vector2(1 * 32f, 7 * 32f), RoomScene.RoomId.Apartment,
                        "← Apartment", "game_started"),
            // Docks exit — only after story sends you there
            new ExitDef(new Vector2(26 * 32f, 5 * 32f), RoomScene.RoomId.Docklands,
                        "→ Docklands", "at_docklands"),
            // Black Row alley exit
            new ExitDef(new Vector2(14 * 32f, 14 * 32f), RoomScene.RoomId.BlackRow,
                        "↓ Black Row", "at_black_row"),
            // Apothecary (unlocked after visiting the row)
            new ExitDef(new Vector2(24 * 32f, 13 * 32f), RoomScene.RoomId.Apothecary,
                        "→ Apothecary", "at_carnival_row"),
            // Tetterby Hotel
            new ExitDef(new Vector2(12 * 32f, 1 * 32f), RoomScene.RoomId.TetterbyHotel,
                        "↑ Tetterby Hotel", "at_carnival_row"),
        },
        [RoomScene.RoomId.Docklands] = new[]
        {
            new ExitDef(new Vector2(1 * 32f, 5 * 32f), RoomScene.RoomId.CarnivalRow,
                        "← Carnival Row", "at_docklands"),
        },
        [RoomScene.RoomId.BlackRow] = new[]
        {
            new ExitDef(new Vector2(12 * 32f, 1 * 32f), RoomScene.RoomId.CarnivalRow,
                        "↑ Carnival Row", "at_black_row"),
            new ExitDef(new Vector2(21 * 32f, 7 * 32f), RoomScene.RoomId.Underneath,
                        "→ The Underneath", "at_underneath"),
        },
        [RoomScene.RoomId.Underneath] = new[]
        {
            new ExitDef(new Vector2(1 * 32f, 8 * 32f), RoomScene.RoomId.BlackRow,
                        "← Black Row", "at_underneath"),
        },
        // ── New rooms ─────────────────────────────────────────
        [RoomScene.RoomId.Apothecary] = new[]
        {
            new ExitDef(new Vector2(1 * 32f, 8 * 32f), RoomScene.RoomId.CarnivalRow,
                        "← Carnival Row", "at_apothecary"),
        },
        [RoomScene.RoomId.TetterbyHotel] = new[]
        {
            // Require own arrival flag (at_tetterby) so you can always leave once you arrive
            new ExitDef(new Vector2(1 * 32f, 7 * 32f), RoomScene.RoomId.CarnivalRow,
                        "← Carnival Row", "at_tetterby"),
            new ExitDef(new Vector2(28 * 32f, 7 * 32f), RoomScene.RoomId.FinistereCrossing,
                        "→ Finistere", "at_tetterby"),
        },
        [RoomScene.RoomId.FinistereCrossing] = new[]
        {
            // Require own arrival flag so you can leave in either direction once you arrive
            new ExitDef(new Vector2(1 * 32f, 7 * 32f), RoomScene.RoomId.TetterbyHotel,
                        "← Tetterby Hotel", "at_finistere"),
            new ExitDef(new Vector2(28 * 32f, 7 * 32f), RoomScene.RoomId.Precinct6,
                        "→ Precinct 6", "at_finistere"),
        },
        [RoomScene.RoomId.Precinct6] = new[]
        {
            // Inspector starts here — at_precinct6 is set by ArrivalFlag before exits are placed
            new ExitDef(new Vector2(1 * 32f, 6 * 32f), RoomScene.RoomId.FinistereCrossing,
                        "← Finistere", "at_precinct6"),
        },
    };

    // ── Arrival flags ─────────────────────────────────────────
    private static readonly Dictionary<RoomScene.RoomId, string> EntryDialogue = new()
    {
        [RoomScene.RoomId.Apartment]         = "apt_narration",
        [RoomScene.RoomId.CarnivalRow]       = "market_arrive",
        [RoomScene.RoomId.Docklands]         = "dock_arrive",
        [RoomScene.RoomId.BlackRow]          = "blackrow_arrive",
        [RoomScene.RoomId.Underneath]        = "underneath_enter",
        [RoomScene.RoomId.Apothecary]        = "apothecary_arrive",
        [RoomScene.RoomId.TetterbyHotel]     = "tetterby_arrive",
        [RoomScene.RoomId.FinistereCrossing] = "finistere_arrive",
        [RoomScene.RoomId.Precinct6]         = "precinct6_arrive",
    };

    private static readonly Dictionary<RoomScene.RoomId, string> ArrivalFlag = new()
    {
        [RoomScene.RoomId.Apartment]         = "game_started",   // needed so Krill spawns on first visit
        [RoomScene.RoomId.CarnivalRow]       = "at_carnival_row",
        [RoomScene.RoomId.Docklands]         = "at_docklands",
        [RoomScene.RoomId.BlackRow]          = "at_black_row",
        [RoomScene.RoomId.Underneath]        = "at_underneath",
        [RoomScene.RoomId.Apothecary]        = "at_apothecary",
        [RoomScene.RoomId.TetterbyHotel]     = "at_tetterby",
        [RoomScene.RoomId.FinistereCrossing] = "at_finistere",
        [RoomScene.RoomId.Precinct6]         = "at_precinct6",
    };

    private static readonly Dictionary<RoomScene.RoomId, string> RoomDisplayName = new()
    {
        [RoomScene.RoomId.Apartment]         = "Mira's Apartment — Evening",
        [RoomScene.RoomId.CarnivalRow]       = "Carnival Row — Night Market",
        [RoomScene.RoomId.Docklands]         = "The Docklands — Before Dawn",
        [RoomScene.RoomId.BlackRow]          = "Black Row — The Tenements",
        [RoomScene.RoomId.Underneath]        = "The Underneath",
        [RoomScene.RoomId.Apothecary]        = "Aofie's Apothecary — Pact Quarter",
        [RoomScene.RoomId.TetterbyHotel]     = "Tetterby Hotel — The Row",
        [RoomScene.RoomId.FinistereCrossing] = "Finistere Crossing — The Burguish Quarter",
        [RoomScene.RoomId.Precinct6]         = "Constabulary — Precinct Six",
    };

    // ── Room-clear flags (set when all enemies in a room are defeated) ──
    private static readonly Dictionary<RoomScene.RoomId, string> RoomClearFlags = new()
    {
        [RoomScene.RoomId.CarnivalRow]       = "market_thugs_defeated",
        [RoomScene.RoomId.Docklands]         = "dock_ravens_defeated",
        [RoomScene.RoomId.Underneath]        = "vampire_beneath_defeated",
        [RoomScene.RoomId.BlackRow]          = "marrok_blackrow_defeated",
        [RoomScene.RoomId.FinistereCrossing] = "dreamsallow_finistere_defeated",
    };

    // ── Lifecycle ─────────────────────────────────────────────
    public override void _Ready()
    {
        Instance = this;
        _room   = GetNode<RoomScene>("World/Room");
        _npcs   = GetNode<Node>("World/NPCs");
        _player = GetNode<PlayerCharacter>("World/Player");
        _journalLayer  = GetNode<CanvasLayer>("JournalLayer");
        _locationLabel = GetNode<Label>("GameUI/LocationLabel");

        // Ambient audio manager (procedural synthesis, no files needed)
        var audio = new AudioManager();
        audio.Name = "AudioManager";
        AddChild(audio);

        // Exit zone container (sibling of NPCs under World)
        _exits = new Node();
        _exits.Name = "Exits";
        GetNode<Node>("World").AddChild(_exits);

        // Enemy container
        _enemies = new Node();
        _enemies.Name = "Enemies";
        GetNode<Node>("World").AddChild(_enemies);

        // Full-screen fade overlay on a top canvas layer
        var fadeLayer = new CanvasLayer();
        fadeLayer.Layer = 99;
        AddChild(fadeLayer);
        _fadeOverlay = new ColorRect();
        _fadeOverlay.Color = new Color(0f, 0f, 0f, 1f);
        _fadeOverlay.Modulate = new Color(1f, 1f, 1f, 0f); // start transparent
        _fadeOverlay.AnchorRight  = 1f;
        _fadeOverlay.AnchorBottom = 1f;
        _fadeOverlay.MouseFilter = Control.MouseFilterEnum.Ignore;
        fadeLayer.AddChild(_fadeOverlay);

        // Atmospheric overlay: vignette + coal-smoke fog (layer 5)
        var atmosLayer = new CanvasLayer();
        atmosLayer.Layer = 5;
        atmosLayer.Name  = "AtmosphereLayer";
        AddChild(atmosLayer);
        var atmos = new AtmosphereUI();
        atmos.Name = "Atmosphere";
        atmosLayer.AddChild(atmos);

        // Rain overlay for outdoor rooms (layer 6, above fog)
        var rainLayer = new CanvasLayer();
        rainLayer.Layer = 6;
        rainLayer.Name  = "RainLayer";
        AddChild(rainLayer);
        _rain = new RainUI();
        _rain.Name = "Rain";
        rainLayer.AddChild(_rain);

        // Minimap — live top-right overlay (GameUI node has DialogueUI script, use Node base)
        _miniMap = new MiniMapUI();
        _miniMap.Name = "MiniMap";
        GetNode<Node>("GameUI").CallDeferred(Node.MethodName.AddChild, _miniMap);

        GetNode<Button>("GameUI/JournalBtn").Pressed += OnJournalToggle;
        GetNode<Button>("JournalLayer/JournalPanel/JournalClose").Pressed += OnJournalClose;

        // Save indicator — bottom-left corner, briefly shown after each save
        _saveIndicator = new Label();
        _saveIndicator.Text = "✓ saved";
        _saveIndicator.Position = new Vector2(16, 690);
        _saveIndicator.AddThemeColorOverride("font_color", new Color(0.55f, 0.80f, 0.55f, 0f));
        _saveIndicator.AddThemeFontSizeOverride("font_size", 13);
        GetNode<Node>("GameUI").AddChild(_saveIndicator);

        // "New Game" button — bottom-left of journal panel, two-click confirm
        _newGameBtn = new Button();
        _newGameBtn.Name = "NewGameBtn";
        _newGameBtn.Text = "NEW GAME";
        _newGameBtn.Position = new Vector2(20, 670);
        _newGameBtn.Size = new Vector2(160, 36);
        ApplyDangerButtonStyle(_newGameBtn);
        _newGameBtn.Pressed += OnNewGame;
        GetNode<Node>("JournalLayer/JournalPanel").AddChild(_newGameBtn);

        DialogueEngine.Instance.DialogueEnded        += OnDialogueEnded;
        DialogueEngine.Instance.SceneChangeRequested += OnSceneChangeRequested;

        // Inventory UI (CanvasLayer 15) — toggled with I key
        _inventoryLayer = new CanvasLayer();
        _inventoryLayer.Layer   = 15;
        _inventoryLayer.Name    = "InventoryLayer";
        _inventoryLayer.Visible = false;
        AddChild(_inventoryLayer);
        _inventoryUI = new InventoryUI();
        _inventoryUI.Name = "InventoryUI";
        _inventoryLayer.AddChild(_inventoryUI);

        // Stats HUD (CanvasLayer 11) — hidden until gameplay starts
        _statsHudLayer = new CanvasLayer();
        _statsHudLayer.Layer   = 11;
        _statsHudLayer.Name    = "StatsHUD";
        _statsHudLayer.Visible = false;
        AddChild(_statsHudLayer);
        var statsHud = new StatsHUD();
        statsHud.Name = "StatsHUDNode";
        _statsHudLayer.AddChild(statsHud);

        // World map UI (CanvasLayer 12) — hidden until gameplay starts, shares visibility toggle with StatsHUD
        var worldMapLayer = new CanvasLayer();
        worldMapLayer.Layer   = 12;
        worldMapLayer.Name    = "WorldMapLayer";
        worldMapLayer.Visible = false;
        AddChild(worldMapLayer);
        var worldMapUI = new WorldMapUI();
        worldMapUI.Name = "WorldMapUI";
        worldMapLayer.AddChild(worldMapUI);
        _minimapLayer = worldMapLayer;

        // Achievement system (CanvasLayer 150)
        var achSystem = new AchievementSystem();
        achSystem.Name = "AchievementSystem";
        AddChild(achSystem);

        // Subscribe to room-cleared signal (CombatManager is an autoload, ready before _Ready runs)
        if (CombatManager.Instance != null)
            CombatManager.Instance.RoomCleared += OnRoomCleared;

        // Allow this node to handle input (Esc pause) while SceneTree is paused
        ProcessMode = ProcessModeEnum.Always;

        // Build pause menu overlay
        BuildPauseMenu();

        // Start behind a black overlay; show main menu on top of it
        _fadeOverlay.Modulate = new Color(1f, 1f, 1f, 1f);

        // Hide game world until menu resolves
        GetNode<Node2D>("World").Visible = false;
        _player.SetProcess(false);
        _player.SetPhysicsProcess(false);

        // Debug auto-start: skip menu when trigger file exists
        if (System.IO.File.Exists("/tmp/godot_autostart"))
        {
            System.IO.File.Delete("/tmp/godot_autostart");
            GameState.Instance.Stats = PlayerStats.Create("Human", "Inspector");
            ShowWorld();
            var fadeIn = CreateTween();
            fadeIn.TweenProperty(_fadeOverlay, "modulate:a", 0f, 0.5f);
            GetTree().CreateTimer(1.0).Timeout += () => FadeToRoom(RoomScene.RoomId.CarnivalRow);
            return;
        }

        // Main menu (CanvasLayer 200)
        _mainMenuLayer = new CanvasLayer();
        _mainMenuLayer.Layer = 200;
        _mainMenuLayer.Name  = "MainMenuLayer";
        AddChild(_mainMenuLayer);

        _mainMenu = new MainMenuScene();
        _mainMenu.Name = "MainMenu";
        _mainMenuLayer.AddChild(_mainMenu);

        _mainMenu.NewGameRequested     += OnMainMenuNewGame;
        _mainMenu.ContinueRequested    += OnMainMenuContinue;

        // Fade the black overlay out so the menu is visible
        var t = CreateTween();
        t.TweenProperty(_fadeOverlay, "modulate:a", 0f, 0.6f);
    }

    private void ShowWorld()
    {
        GetNode<Node2D>("World").Visible = true;
        _player.SetProcess(true);
        _player.SetPhysicsProcess(true);
        if (_statsHudLayer != null) _statsHudLayer.Visible = true;
        if (_minimapLayer  != null) _minimapLayer.Visible  = true;
    }

    private void HideMainMenu()
    {
        if (_mainMenuLayer != null && IsInstanceValid(_mainMenuLayer))
            _mainMenuLayer.Visible = false;
    }

    private void OnMainMenuNewGame()
    {
        HideMainMenu();
        ShowCharCreate();
    }

    private void ShowCharCreate()
    {
        if (_charCreateLayer == null || !IsInstanceValid(_charCreateLayer))
        {
            _charCreateLayer = new CanvasLayer();
            _charCreateLayer.Layer = 190;
            _charCreateLayer.Name  = "CharCreateLayer";
            AddChild(_charCreateLayer);

            _charCreate = new CharacterCreateScene();
            _charCreate.Name = "CharCreate";
            _charCreateLayer.AddChild(_charCreate);
            _charCreate.CharacterConfirmed += OnCharacterConfirmed;
        }
        else
        {
            _charCreateLayer.Visible = true;
        }
    }

    private void OnCharacterConfirmed(string race, string archetype)
    {
        _charCreateLayer.Visible = false;
        // Reset before setting stats so flags from previous play don't persist
        GameState.Instance.Reset();
        GameState.Instance.Stats = PlayerStats.Create(race, archetype);

        ShowWorld();

        var (startRoom, openingNode) = GetStartingPath(race, archetype);
        // Pass openingNode so LoadRoom fires it instead of the generic EntryDialogue,
        // avoiding the double-start that previously caused mid-sentence override.
        FadeToRoom(startRoom, openingNode);
    }

    private static (RoomScene.RoomId room, string node) GetStartingPath(string race, string archetype)
    {
        return archetype switch
        {
            "Inspector"  => (RoomScene.RoomId.Precinct6,   "inspector_opening"),
            "Smuggler"   => (RoomScene.RoomId.Docklands,   "smuggler_opening"),
            "Soldier"    => (RoomScene.RoomId.CarnivalRow, "soldier_opening"),
            "Constable"  => (RoomScene.RoomId.Precinct6,   "constable_opening"),
            "Mima"       => (RoomScene.RoomId.Apothecary,  "mima_opening"),
            _ => race switch
            {
                "Faerie" => (RoomScene.RoomId.BlackRow,   "faerie_opening"),
                _        => (RoomScene.RoomId.Apartment,  "apt_narration"),
            }
        };
    }

    private void OnMainMenuContinue()
    {
        HideMainMenu();
        _fadeOverlay.Modulate = new Color(1f, 1f, 1f, 1f);
        bool ok = LoadGame();
        if (!ok)
        {
            // Fallback: shouldn't happen (Continue button disabled without save)
            ShowWorld();
            FadeToRoom(RoomScene.RoomId.Apartment);
        }
        else
        {
            ShowWorld();
            var t = CreateTween();
            t.TweenProperty(_fadeOverlay, "modulate:a", 0f, 0.5f);
        }
    }

    public override void _Input(InputEvent @event)
    {
        // Escape: toggle pause (not during main menu / char create)
        if (@event is InputEventKey ek && ek.Pressed && !ek.Echo && ek.Keycode == Key.Escape
            && _statsHudLayer?.Visible == true)
        {
            TogglePause();
            GetViewport().SetInputAsHandled();
            return;
        }

        if (@event is InputEventKey key && key.Pressed && !key.Echo
            && key.Keycode == Key.I && _statsHudLayer?.Visible == true)
        {
            _inventoryLayer.Visible = !_inventoryLayer.Visible;
            GetViewport().SetInputAsHandled();
            return;
        }

        if (@event is InputEventKey keyM && keyM.Pressed && !keyM.Echo
            && keyM.Keycode == Key.M && _statsHudLayer?.Visible == true)
        {
            if (_minimapLayer != null) _minimapLayer.Visible = !_minimapLayer.Visible;
            GetViewport().SetInputAsHandled();
            return;
        }

        if (_journalLayer.Visible)
        {
            if (@event.IsActionPressed("ui_cancel") || @event.IsActionPressed("journal_toggle"))
            {
                OnJournalClose();
                GetViewport().SetInputAsHandled();
            }
        }
        else if (@event.IsActionPressed("journal_toggle"))
        {
            OnJournalToggle();
            GetViewport().SetInputAsHandled();
        }
    }

    // ── Room management ───────────────────────────────────────
    private void LoadRoom(RoomScene.RoomId id, string? openingOverride = null)
    {
        _currentRoom = id;
        _room.LoadRoom(id);

        // Auto-screenshot first room load for visual verification
        if (!_screenshotTaken)
        {
            _screenshotTaken = true;
            GetTree().CreateTimer(8.0).Timeout += () =>
            {
                var img = GetViewport().GetTexture().GetImage();
                img.SavePng("/tmp/godot_room.png");
                GD.Print("[DEBUG] Screenshot saved to /tmp/godot_room.png");
            };
        }

        _player.Camera.LimitLeft   = 0;
        _player.Camera.LimitTop    = 0;
        _player.Camera.LimitRight  = _room.RoomWidthPx;
        _player.Camera.LimitBottom = _room.RoomHeightPx;

        _player.GlobalPosition = RoomScene.PlayerStart[id];
        _player.NearbyNpc = null;

        // Set arrival flag BEFORE placing NPCs so RequireFlag conditions evaluate correctly.
        if (ArrivalFlag.TryGetValue(id, out var arrFlag))
            GameState.Instance.SetFlag(arrFlag);

        AudioManager.Instance.SetRoom(id);

        PlaceNpcs(id);
        PlaceExits(id);
        PlaceEnemies(id);
        CombatManager.Instance?.Register(_player, _enemies);

        _locationLabel.Text = RoomDisplayName.TryGetValue(id, out var label) ? label : "";
        _miniMap.SetRoom(_room.GetGrid(),
                         RoomDisplayName.TryGetValue(id, out var rn) ? rn : "",
                         _player, _npcs, _exits);

        // Rain — outdoor rooms only; cross-fade via intensity
        if (_rain != null)
        {
            bool outdoor = OutdoorRooms.Contains(id);
            _rain.Active    = outdoor;
            _rain.Intensity = outdoor ? 1.0f : 0f;
        }

        // Opening override (from character creation) takes priority over generic EntryDialogue.
        if (!string.IsNullOrEmpty(openingOverride))
        {
            GameState.Instance.SetFlag($"visited_{id}"); // mark as seen so entry dialogue won't double-fire
            StartAndLock(openingOverride);
        }
        else
        {
            string seenFlag = $"visited_{id}";
            if (!GameState.Instance.HasFlag(seenFlag) && EntryDialogue.TryGetValue(id, out var dlgId))
            {
                GameState.Instance.SetFlag(seenFlag);
                StartAndLock(dlgId);
            }
        }
    }

    private void FadeToRoom(RoomScene.RoomId id, string? openingOverride = null)
    {
        if (_fading) return;
        _fading = true;
        _player.DialogueLocked = true;

        var tween = CreateTween();
        tween.TweenProperty(_fadeOverlay, "modulate:a", 1f, 0.25f);
        tween.TweenCallback(Callable.From(() => LoadRoom(id, openingOverride)));
        tween.TweenProperty(_fadeOverlay, "modulate:a", 0f, 0.40f);
        tween.TweenCallback(Callable.From(() =>
        {
            _fading = false;
            if (!DialogueEngine.Instance.IsActive)
                _player.DialogueLocked = false;
            SaveGame(); // persist room location after fade-in
        }));
    }

    private void PlaceNpcs(RoomScene.RoomId id)
    {
        foreach (Node child in _npcs.GetChildren()) child.QueueFree();

        if (!RoomNpcs.TryGetValue(id, out var defs)) return;

        foreach (var def in defs)
        {
            if (!string.IsNullOrEmpty(def.RequireFlag) && !GameState.Instance.HasFlag(def.RequireFlag))
                continue;
            if (!string.IsNullOrEmpty(def.RequireNotFlag) && GameState.Instance.HasFlag(def.RequireNotFlag))
                continue;

            var npc = new NpcCharacter();
            npc.DisplayName = def.DisplayName;
            npc.DialogueId  = def.DialogueId;
            npc.Race        = def.Race;
            npc.FacingDir   = def.Facing;
            npc.SkinColor   = def.Skin;
            npc.HairColor   = def.Hair;
            npc.ClothColor  = def.Cloth;
            npc.LegColor    = def.Legs;

            var pos = def.Position;
            if (def.Roam)
                pos += new Vector2(_rng.Next(-3, 4) * 32f, _rng.Next(-3, 4) * 32f);
            npc.Position = pos;

            npc.WanderEnabled = def.Roam;
            if (!string.IsNullOrEmpty(def.DialogueId))
                npc.DialogueRequested += StartAndLock;
            _npcs.AddChild(npc);
        }
    }

    private void PlaceExits(RoomScene.RoomId id)
    {
        foreach (Node child in _exits.GetChildren()) child.QueueFree();

        if (!RoomExits.TryGetValue(id, out var defs)) return;

        foreach (var def in defs)
        {
            if (!string.IsNullOrEmpty(def.RequireFlag) && !GameState.Instance.HasFlag(def.RequireFlag))
                continue;

            var zone = new ExitZone();
            zone.TargetRoom = (int)def.Target;
            zone.ExitLabel  = def.Label;
            zone.Position   = def.Position;
            zone.ExitTriggered += OnExitTriggered;
            _exits.AddChild(zone);
        }
    }

    private void OnExitTriggered(int roomId)
    {
        if (_fading || DialogueEngine.Instance.IsActive) return;
        FadeToRoom((RoomScene.RoomId)roomId);
    }

    // ── Enemy placement ───────────────────────────────────────

    private record EnemyDef(
        EnemyCharacter.EnemyType Type,
        Vector2 PatrolLeft, Vector2 PatrolRight,
        string RequireNotFlag = "");

    private static readonly Dictionary<RoomScene.RoomId, EnemyDef[]> RoomEnemies = new()
    {
        [RoomScene.RoomId.CarnivalRow] = new EnemyDef[]
        {
            new(EnemyCharacter.EnemyType.Chopper,
                new Vector2(240, 180), new Vector2(360, 180),
                RequireNotFlag: "market_thugs_defeated"),
        },
        [RoomScene.RoomId.Docklands] = new EnemyDef[]
        {
            new(EnemyCharacter.EnemyType.BlackRaven,
                new Vector2(180, 220), new Vector2(320, 220),
                RequireNotFlag: "dock_ravens_defeated"),
            new(EnemyCharacter.EnemyType.BlackRaven,
                new Vector2(280, 280), new Vector2(420, 280),
                RequireNotFlag: "dock_ravens_defeated"),
        },
        [RoomScene.RoomId.Underneath] = new EnemyDef[]
        {
            new(EnemyCharacter.EnemyType.PactAgent,
                new Vector2(200, 240), new Vector2(350, 240),
                RequireNotFlag: "crane_confronted"),
            // Vampire lurks in the tunnels
            new(EnemyCharacter.EnemyType.Vampire,
                new Vector2(420, 200), new Vector2(540, 200),
                RequireNotFlag: "vampire_beneath_defeated"),
        },
        [RoomScene.RoomId.BlackRow] = new EnemyDef[]
        {
            // Marrok (werewolf) guards the alley at night
            new(EnemyCharacter.EnemyType.Marrok,
                new Vector2(300, 260), new Vector2(460, 260),
                RequireNotFlag: "marrok_blackrow_defeated"),
        },
        [RoomScene.RoomId.FinistereCrossing] = new EnemyDef[]
        {
            // Dream Sallow haunts the wealthy crossing after dark
            new(EnemyCharacter.EnemyType.DreamSallow,
                new Vector2(260, 200), new Vector2(400, 200),
                RequireNotFlag: "dreamsallow_finistere_defeated"),
            new(EnemyCharacter.EnemyType.DreamSallow,
                new Vector2(460, 240), new Vector2(580, 240),
                RequireNotFlag: "dreamsallow_finistere_defeated"),
        },
    };

    private void PlaceEnemies(RoomScene.RoomId id)
    {
        foreach (Node child in _enemies.GetChildren()) child.QueueFree();

        if (!RoomEnemies.TryGetValue(id, out var defs)) return;

        foreach (var def in defs)
        {
            if (!string.IsNullOrEmpty(def.RequireNotFlag) && GameState.Instance.HasFlag(def.RequireNotFlag))
                continue;

            var e = new EnemyCharacter();
            e.Type        = def.Type;
            e.PatrolLeft  = def.PatrolLeft;
            e.PatrolRight = def.PatrolRight;
            e.Position    = (def.PatrolLeft + def.PatrolRight) * 0.5f;
            _enemies.AddChild(e);
        }
    }

    // ── Combat: respawn ───────────────────────────────────────

    public void RespawnPlayer()
    {
        if (_fading) return;
        _fading = true;

        var tween = CreateTween();
        tween.TweenProperty(_fadeOverlay, "modulate:a", 1f, 0.35f);
        tween.TweenCallback(Callable.From(() =>
        {
            // Heal, clear per-life session flags, then reload room
            GameState.Instance.Stats.RestoreAll();
            GameState.Instance.ClearFlag("safehouse_rested_session");
            LoadRoom(_currentRoom);
        }));
        tween.TweenProperty(_fadeOverlay, "modulate:a", 0f, 0.45f);
        tween.TweenCallback(Callable.From(() =>
        {
            _fading = false;
            _player.DialogueLocked = false;
            CombatManager.Instance?.ResetDying();
        }));
    }

    // ── Dialogue ──────────────────────────────────────────────
    private void StartAndLock(string nodeId)
    {
        if (string.IsNullOrEmpty(nodeId)) return;
        _player.DialogueLocked = true;
        DialogueEngine.Instance.StartDialogue(nodeId);
    }

    private void OnDialogueEnded()
    {
        _player.DialogueLocked = false;

        // Credits finished → wipe save, reset all state, return to main menu
        if (GameState.Instance.HasFlag("game_complete"))
        {
            DeleteSave();
            GameState.Instance.Reset();
            GetTree().Paused = false;
            GetTree().CallDeferred("reload_current_scene");
            return;
        }

        PlaceNpcs(_currentRoom);
        PlaceExits(_currentRoom); // re-check flag-gated exits after dialogue

        // Item grants triggered by dialogue flags
        if (GameState.Instance.HasFlag("aofie_gave_medicine") && !GameState.Instance.HasFlag("aofie_item_given"))
        {
            GameState.Instance.SetFlag("aofie_item_given");
            GameState.Instance.TryAddItem(CypherItem.RestorativeDraught);
        }
        if (GameState.Instance.HasFlag("bottom_bribed") && !GameState.Instance.HasFlag("bottom_item_given"))
        {
            GameState.Instance.SetFlag("bottom_item_given");
            GameState.Instance.TryAddItem(CypherItem.CoalSmokeBomb);
        }
        if (GameState.Instance.HasFlag("aofie_pixdust_given") && !GameState.Instance.HasFlag("aofie_pixdust_granted"))
        {
            GameState.Instance.SetFlag("aofie_pixdust_granted");
            GameState.Instance.TryAddItem(CypherItem.PixDust);
        }
        if (GameState.Instance.HasFlag("aofie_charm_given") && !GameState.Instance.HasFlag("aofie_charm_granted"))
        {
            GameState.Instance.SetFlag("aofie_charm_granted");
            GameState.Instance.TryAddItem(CypherItem.HaruspexCharm);
        }
        if (GameState.Instance.HasFlag("aofie_smokebomb_given") && !GameState.Instance.HasFlag("aofie_smokebomb_granted"))
        {
            GameState.Instance.SetFlag("aofie_smokebomb_granted");
            GameState.Instance.TryAddItem(CypherItem.CoalSmokeBomb);
        }

        // Safehouse rest — restore all stats then clear the one-shot trigger flag
        if (GameState.Instance.HasFlag("safehouse_needs_rest"))
        {
            GameState.Instance.ClearFlag("safehouse_needs_rest");
            GameState.Instance.Stats.RestoreAll();
            CombatManager.Instance?.ShowItemUsePopup("Rested — stats restored.");
            AudioManager.Instance?.PlaySfx(AudioManager.SfxType.LevelUp);
        }

        SaveGame();               // persist flag changes from dialogue
    }

    private void OnSceneChangeRequested(string locationKey)
    {
        _player.DialogueLocked = false;
        if (SceneKeyMap.TryGetValue(locationKey, out var id))
            CallDeferred(MethodName.DeferredFadeToRoom, (int)id);
        else
            GD.PushWarning($"SceneDirector: unknown location key '{locationKey}'");
    }

    private void DeferredFadeToRoom(int roomId) => FadeToRoom((RoomScene.RoomId)roomId);

    // ── Persistence ───────────────────────────────────────────
    private const string SaveFile = "user://save.json";

    private record SaveStats(
        string Race, string Archetype,
        int MightMax, int MightCurrent,
        int SpeedMax, int SpeedCurrent,
        int IntellectMax, int IntellectCurrent,
        string[] Skills, int Level, int XP);

    private record SaveInventoryItem(string Name, string Desc, string EffectType, int EffectValue, string TempSkill);

    private record SaveData(
        string[]            Flags,
        SaveJournal[]       Journal,
        int                 Room,
        float               Px,
        float               Py,
        SaveStats?          Stats      = null,
        SaveInventoryItem[]? Inventory = null,
        int[]?              FactionRep = null,
        string?             Objective  = null);

    private record SaveJournal(string Title, string Body);

    private void SaveGame()
    {
        try
        {
            var path = ProjectSettings.GlobalizePath(SaveFile);
            var st = GameState.Instance.Stats;
            var data = new SaveData(
                Flags:   GameState.Instance.GetAllFlags().ToArray(),
                Journal: GameState.Instance.GetJournal()
                             .Select(e => new SaveJournal(e.Title, e.Body)).ToArray(),
                Room:  (int)_currentRoom,
                Px:    _player.GlobalPosition.X,
                Py:    _player.GlobalPosition.Y,
                Inventory: GameState.Instance.Inventory
                    .Select(i => new SaveInventoryItem(i.Name, i.Description, i.EffectType, i.EffectValue, i.TempSkill))
                    .ToArray(),
                FactionRep: FactionSystem.Instance?.Snapshot(),
                Objective:  GameState.Instance.CurrentObjective,
                Stats: new SaveStats(
                    st.Race, st.Archetype,
                    st.MightMax, st.MightCurrent,
                    st.SpeedMax, st.SpeedCurrent,
                    st.IntellectMax, st.IntellectCurrent,
                    st.Skills.ToArray(), st.Level, st.XP));
            File.WriteAllText(path, JsonSerializer.Serialize(data));
            FlashSaveIndicator();
        }
        catch (Exception ex)
        {
            GD.PushWarning($"SaveGame failed: {ex.Message}");
        }
    }

    private void FlashSaveIndicator()
    {
        if (_saveIndicator == null || !IsInsideTree()) return;
        // Kill any running tween on this node, then fade in → hold → fade out
        var tw = CreateTween();
        tw.TweenProperty(_saveIndicator, "theme_override_colors/font_color:a", 1f, 0.15f);
        tw.TweenInterval(1.4f);
        tw.TweenProperty(_saveIndicator, "theme_override_colors/font_color:a", 0f, 0.60f);
    }

    private bool LoadGame()
    {
        try
        {
            var path = ProjectSettings.GlobalizePath(SaveFile);
            if (!File.Exists(path)) return false;

            var data = JsonSerializer.Deserialize<SaveData>(File.ReadAllText(path));
            if (data == null) return false;

            foreach (var f in data.Flags)
                GameState.Instance.SetFlag(f);
            foreach (var e in data.Journal)
                GameState.Instance.AddJournalEntry(e.Title, e.Body);

            if (data.Inventory != null)
            {
                GameState.Instance.Inventory.Clear();
                foreach (var ii in data.Inventory)
                    GameState.Instance.Inventory.Add(new CypherItem {
                        Name=ii.Name, Description=ii.Desc, EffectType=ii.EffectType,
                        EffectValue=ii.EffectValue, TempSkill=ii.TempSkill });
            }

            if (data.Stats is { } ss)
            {
                var ps = new PlayerStats();
                ps.Race = ss.Race; ps.Archetype = ss.Archetype;
                ps.MightMax     = ss.MightMax;     ps.MightCurrent     = ss.MightCurrent;
                ps.SpeedMax     = ss.SpeedMax;     ps.SpeedCurrent     = ss.SpeedCurrent;
                ps.IntellectMax = ss.IntellectMax; ps.IntellectCurrent = ss.IntellectCurrent;
                ps.Skills = new System.Collections.Generic.List<string>(ss.Skills ?? System.Array.Empty<string>());
                ps.Level  = ss.Level; ps.XP = ss.XP;
                GameState.Instance.Stats = ps;
            }

            if (data.FactionRep != null)
                FactionSystem.Instance?.Restore(data.FactionRep);

            if (!string.IsNullOrEmpty(data.Objective))
                GameState.Instance.CurrentObjective = data.Objective;

            LoadRoom((RoomScene.RoomId)data.Room);
            _player.GlobalPosition = new Vector2(data.Px, data.Py);
            return true;
        }
        catch (Exception ex)
        {
            GD.PushWarning($"LoadGame failed: {ex.Message}");
            return false;
        }
    }

    private void DeleteSave()
    {
        try { File.Delete(ProjectSettings.GlobalizePath(SaveFile)); }
        catch { }
    }

    // ── Journal ───────────────────────────────────────────────
    private void OnJournalToggle()
    {
        _journalLayer.Visible = true;
        _player.DialogueLocked = true;
        GetNode<JournalUI>("JournalLayer/JournalPanel").RefreshEntries();
    }

    private void OnJournalClose()
    {
        _journalLayer.Visible = false;
        _player.DialogueLocked = false;
        // Reset two-click confirm state when journal is closed
        _newGameConfirm = false;
        _newGameBtn.Text = "NEW GAME";
    }

    private void OnNewGame()
    {
        if (!_newGameConfirm)
        {
            _newGameConfirm = true;
            _newGameBtn.Text = "CONFIRM? (click again)";
            return;
        }
        // Second click confirmed
        _newGameConfirm = false;
        _journalLayer.Visible = false;
        _player.DialogueLocked = false;
        DeleteSave();
        GameState.Instance.Reset();
        FadeToRoom(RoomScene.RoomId.Apartment);
    }

    // ── Room clearing ─────────────────────────────────────────

    private void OnRoomCleared()
    {
        if (RoomClearFlags.TryGetValue(_currentRoom, out var flag))
            GameState.Instance.SetFlag(flag);
        CombatManager.Instance?.ShowItemUsePopup("Area cleared!");
        SaveGame();
    }

    // ── Pause menu ────────────────────────────────────────────

    private void BuildPauseMenu()
    {
        _pauseLayer = new CanvasLayer { Layer = 180 };
        _pauseLayer.Name = "PauseLayer";
        _pauseLayer.Visible = false;
        AddChild(_pauseLayer);

        // Full-screen dim
        var dim = new ColorRect();
        dim.Color = new Color(0f, 0f, 0f, 0.68f);
        dim.AnchorRight = 1f; dim.AnchorBottom = 1f;
        dim.ProcessMode = ProcessModeEnum.Always;
        dim.MouseFilter = Control.MouseFilterEnum.Ignore;
        _pauseLayer.AddChild(dim);

        // Panel
        const float PW = 300f, PH = 220f;
        var panel = new Panel();
        panel.Size = new Vector2(PW, PH);
        panel.AnchorLeft = 0.5f; panel.AnchorRight  = 0.5f;
        panel.AnchorTop  = 0.5f; panel.AnchorBottom = 0.5f;
        panel.Position   = new Vector2(-PW * 0.5f, -PH * 0.5f);
        panel.ProcessMode = ProcessModeEnum.Always;
        var style = new StyleBoxFlat
        {
            BgColor          = new Color(0.03f, 0.02f, 0.01f, 0.97f),
            BorderColor      = new Color(0.58f, 0.44f, 0.18f),
            BorderWidthTop   = 2, BorderWidthBottom = 2,
            BorderWidthLeft  = 2, BorderWidthRight  = 2,
            CornerRadiusTopLeft = 4, CornerRadiusTopRight    = 4,
            CornerRadiusBottomLeft = 4, CornerRadiusBottomRight = 4,
        };
        panel.AddThemeStyleboxOverride("panel", style);
        _pauseLayer.AddChild(panel);

        // Title
        var title = new Label { Text = "— PAUSED —" };
        title.AddThemeFontSizeOverride("font_size", 20);
        title.AddThemeColorOverride("font_color", new Color(0.90f, 0.78f, 0.34f));
        title.HorizontalAlignment = HorizontalAlignment.Center;
        title.Position = new Vector2(0f, 24f);
        title.Size = new Vector2(PW, 28f);
        title.ProcessMode = ProcessModeEnum.Always;
        panel.AddChild(title);

        // Sub-text
        var sub = new Label { Text = "Press Esc to resume" };
        sub.AddThemeFontSizeOverride("font_size", 11);
        sub.AddThemeColorOverride("font_color", new Color(0.55f, 0.48f, 0.28f));
        sub.HorizontalAlignment = HorizontalAlignment.Center;
        sub.Position = new Vector2(0f, 56f);
        sub.Size = new Vector2(PW, 18f);
        sub.ProcessMode = ProcessModeEnum.Always;
        panel.AddChild(sub);

        AddPauseButton(panel, "RESUME",        new Vector2(70f, 90f),  OnPauseResume);
        AddPauseButton(panel, "SAVE & QUIT TO MENU", new Vector2(70f, 148f), OnPauseMainMenu);
    }

    private void AddPauseButton(Panel parent, string text, Vector2 pos, Action handler)
    {
        var btn = new Button { Text = text };
        btn.Position = new Vector2(pos.X, pos.Y);
        btn.Size = new Vector2(160f, 42f);
        btn.ProcessMode = ProcessModeEnum.Always;

        var normal = new StyleBoxFlat();
        normal.BgColor    = new Color(0.10f, 0.07f, 0.02f, 0.90f);
        normal.BorderColor = new Color(0.50f, 0.38f, 0.14f);
        normal.BorderWidthLeft = normal.BorderWidthRight = normal.BorderWidthTop = normal.BorderWidthBottom = 1;
        normal.ContentMarginLeft = normal.ContentMarginRight = 10;
        normal.ContentMarginTop  = normal.ContentMarginBottom = 8;
        var hover = new StyleBoxFlat();
        hover.BgColor    = new Color(0.20f, 0.14f, 0.04f, 0.95f);
        hover.BorderColor = new Color(0.80f, 0.62f, 0.22f);
        hover.BorderWidthLeft = hover.BorderWidthRight = hover.BorderWidthTop = hover.BorderWidthBottom = 1;
        hover.ContentMarginLeft = hover.ContentMarginRight = 10;
        hover.ContentMarginTop  = hover.ContentMarginBottom = 8;

        btn.AddThemeStyleboxOverride("normal", normal);
        btn.AddThemeStyleboxOverride("hover",  hover);
        btn.AddThemeColorOverride("font_color",       new Color(0.90f, 0.80f, 0.45f));
        btn.AddThemeColorOverride("font_hover_color", new Color(1.00f, 0.92f, 0.58f));
        btn.AddThemeFontSizeOverride("font_size", 13);

        btn.Pressed += handler;
        parent.AddChild(btn);
    }

    private void TogglePause()
    {
        if (DialogueEngine.Instance.IsActive) return;
        if (_journalLayer.Visible) return;
        if (_fading) return;

        _isPaused = !_isPaused;
        if (_pauseLayer != null) _pauseLayer.Visible = _isPaused;
        GetTree().Paused = _isPaused;
    }

    private void OnPauseResume()
    {
        _isPaused = false;
        if (_pauseLayer != null) _pauseLayer.Visible = false;
        GetTree().Paused = false;
    }

    private void OnPauseMainMenu()
    {
        GetTree().Paused = false;
        SaveGame();
        // Reload the scene to return cleanly to main menu
        GetTree().CallDeferred("reload_current_scene");
    }

    private static void ApplyDangerButtonStyle(Button btn)
    {
        var normal = new StyleBoxFlat();
        normal.BgColor    = new Color(0.16f, 0.04f, 0.04f, 0.90f);
        normal.BorderColor = new Color(0.45f, 0.15f, 0.15f);
        normal.BorderWidthLeft = normal.BorderWidthRight = normal.BorderWidthTop = normal.BorderWidthBottom = 1;
        normal.ContentMarginLeft = normal.ContentMarginRight = 12;
        normal.ContentMarginTop  = normal.ContentMarginBottom = 6;
        btn.AddThemeStyleboxOverride("normal", normal);

        var hover = new StyleBoxFlat();
        hover.BgColor    = new Color(0.32f, 0.06f, 0.06f, 0.95f);
        hover.BorderColor = new Color(0.70f, 0.22f, 0.22f);
        hover.BorderWidthLeft = hover.BorderWidthRight = hover.BorderWidthTop = hover.BorderWidthBottom = 1;
        hover.ContentMarginLeft = hover.ContentMarginRight = 12;
        hover.ContentMarginTop  = hover.ContentMarginBottom = 6;
        btn.AddThemeStyleboxOverride("hover", hover);

        btn.AddThemeColorOverride("font_color",       new Color(0.90f, 0.55f, 0.55f));
        btn.AddThemeColorOverride("font_hover_color", new Color(1.00f, 0.70f, 0.70f));
    }
}
