using Godot;
using System.Collections.Generic;

/// Character creation screen — race + archetype selection. CanvasLayer 190.
public partial class CharacterCreateScene : Node2D
{
    [Signal] public delegate void CharacterConfirmedEventHandler(string race, string archetype);

    private float _vw, _vh;

    // Selection state
    private string _selectedRace      = "Human";
    private string _selectedArchetype = "Inspector";

    // Card buttons
    private readonly List<Button> _raceCards  = new();
    private readonly List<Button> _archCards  = new();

    // Preview labels
    private Label _previewMight     = null!;
    private Label _previewSpeed     = null!;
    private Label _previewIntellect = null!;
    private Label _previewSkills    = null!;
    private Label _previewRaceBonus = null!;
    private CharacterSprite _previewSprite = null!;

    // ── Data ──────────────────────────────────────────────────

    private static readonly (string Name, string Lore, string Bonus, CharacterSprite.Race SpriteRace)[] Races =
    {
        ("Human",  "Adaptable survivors who built The Burgue's  empire. Commerce is their blood.",
                   "+2 Intellect  •  Adaptable (any skill)",          CharacterSprite.Race.Human),
        ("Faerie", "Winged refugees who fled the Pact War. Called Pix, they drift between worlds.",
                   "+3 Speed  •  Flight (faster movement)",           CharacterSprite.Race.Pix),
        ("Trow",   "Giants of stone-grey skin. Toiling workers with  quiet dignity and great strength.",
                   "+4 Might  •  Strong (+1 damage)",                 CharacterSprite.Race.Trow),
        ("Faun",   "Horned folk with goat-legs, caught between human greed and Pact tyranny.",
                   "+2 Might  +1 Speed  •  Resilient (+1 armour)",    CharacterSprite.Race.Human),
        ("Kobold", "Clever and small — masters of tight spaces and the night market's shadows.",
                   "+3 Speed  •  Small (evasion bonus)",              CharacterSprite.Race.Human),
    };

    private static readonly (string Name, string Desc, int M, int S, int I, string Skills)[] Archetypes =
    {
        ("Inspector", "Sharp-eyed detective. Unravels lies, reads crime scenes, navigates The Burgue's  politics.",         12, 10, 16, "Persuasion, Detection"),
        ("Smuggler",  "Quick hands and quicker feet. Knows every alley, every back-door, every desperate favour owed.",    10, 16, 10, "Stealth, Blade"),
        ("Soldier",   "Veteran of the Pact War. Scarred, dependable, dangerous. Every fight is survival.",                 18, 12,  8, "Combat, Endurance"),
        ("Mima",      "Hedge-witch and healer. Her cures are older than The Burgue. Wisdom hidden behind humble herbs.",   12,  8, 18, "Healing, Lore"),
        ("Constable", "Wears the badge of law — whether to uphold it or exploit it is entirely your choice.",              14, 12, 12, "Law, Combat"),
    };

    // Race bonuses matching PlayerStats.RaceBonuses
    private static readonly Dictionary<string, (int m, int s, int i)> RaceBonus = new()
    {
        ["Human"]  = (0, 0, 2),
        ["Faerie"] = (0, 3, 0),
        ["Trow"]   = (4, 0, 0),
        ["Faun"]   = (2, 1, 0),
        ["Kobold"] = (0, 3, 0),
    };

    // ── Lifecycle ─────────────────────────────────────────────

    public override void _Ready()
    {
        var vp = GetViewport()?.GetVisibleRect().Size ?? new Vector2(1280, 720);
        _vw = vp.X;
        _vh = vp.Y;
        BuildUI();
        RefreshPreview();
    }

    // ── UI construction ───────────────────────────────────────

    private void BuildUI()
    {
        // Dark background
        var bg = new ColorRect();
        bg.Color = new Color(0.04f, 0.03f, 0.05f, 0.97f);
        bg.AnchorRight  = 1f;
        bg.AnchorBottom = 1f;
        bg.MouseFilter = Control.MouseFilterEnum.Stop;
        AddChild(bg);

        // Header
        var header = new Label();
        header.Text = "WHO ARE YOU?";
        header.AddThemeColorOverride("font_color", new Color(0.96f, 0.74f, 0.18f));
        header.AddThemeFontSizeOverride("font_size", 36);
        header.HorizontalAlignment = HorizontalAlignment.Center;
        header.Size     = new Vector2(_vw, 48f);
        header.Position = new Vector2(0f, 18f);
        AddChild(header);

        var sub = new Label();
        sub.Text = "Choose your race and calling — they will shape every choice you make.";
        sub.AddThemeColorOverride("font_color", new Color(0.65f, 0.52f, 0.35f));
        sub.AddThemeFontSizeOverride("font_size", 14);
        sub.HorizontalAlignment = HorizontalAlignment.Center;
        sub.Size     = new Vector2(_vw, 22f);
        sub.Position = new Vector2(0f, 62f);
        AddChild(sub);

        float colW   = _vw * 0.38f;
        float leftX  = _vw * 0.02f;
        float rightX = _vw * 0.60f;
        float topY   = 94f;

        // Section headers
        MakeSectionLabel("RACE", new Vector2(leftX, topY));
        MakeSectionLabel("CALLING", new Vector2(rightX, topY));

        // Race cards
        for (int i = 0; i < Races.Length; i++)
        {
            var card = MakeCard(Races[i].Name, Races[i].Lore, Races[i].Bonus,
                                new Vector2(leftX, topY + 26f + i * 82f), colW);
            int idx = i;
            card.Pressed += () => { _selectedRace = Races[idx].Name; RefreshCards(); RefreshPreview(); };
            _raceCards.Add(card);
            AddChild(card);
        }

        // Archetype cards
        for (int i = 0; i < Archetypes.Length; i++)
        {
            var a = Archetypes[i];
            string body = $"M:{a.M}  S:{a.S}  I:{a.I}\n{a.Skills}\n{a.Desc}";
            var card = MakeCard(a.Name, a.Desc, $"M:{a.M}  S:{a.S}  I:{a.I}  |  {a.Skills}",
                                new Vector2(rightX, topY + 26f + i * 82f), colW);
            int idx = i;
            card.Pressed += () => { _selectedArchetype = Archetypes[idx].Name; RefreshCards(); RefreshPreview(); };
            _archCards.Add(card);
            AddChild(card);
        }

        // Preview panel (right of race cards, left of archetype cards)
        float previewX = leftX + colW + _vw * 0.02f;
        float previewW = rightX - previewX - _vw * 0.01f;
        BuildPreviewPanel(previewX, topY + 26f, previewW);

        // BEGIN button
        var beginBtn = MakeBeginButton();
        beginBtn.Position = new Vector2(_vw * 0.5f - 130f, _vh - 64f);
        beginBtn.Pressed += OnBeginPressed;
        AddChild(beginBtn);
    }

    private void MakeSectionLabel(string text, Vector2 pos)
    {
        var lbl = new Label();
        lbl.Text = text;
        lbl.AddThemeColorOverride("font_color", new Color(0.88f, 0.65f, 0.20f));
        lbl.AddThemeFontSizeOverride("font_size", 15);
        lbl.Position = pos;
        AddChild(lbl);
    }

    private Button MakeCard(string title, string lore, string stat, Vector2 pos, float width)
    {
        var btn = new Button();
        btn.Position = pos;
        btn.Size = new Vector2(width, 78f);
        btn.Text = $"{title}\n{stat}\n{Truncate(lore, 62)}";
        btn.ClipText = false;
        btn.AddThemeColorOverride("font_color", new Color(0.88f, 0.80f, 0.60f));
        btn.AddThemeFontSizeOverride("font_size", 11);
        btn.AddThemeStyleboxOverride("normal",  CardStyle(false));
        btn.AddThemeStyleboxOverride("hover",   CardStyle(true));
        btn.AddThemeStyleboxOverride("pressed", CardStyle(true));
        return btn;
    }

    private static StyleBoxFlat CardStyle(bool highlight)
    {
        var s = new StyleBoxFlat();
        s.BgColor     = highlight
            ? new Color(0.18f, 0.10f, 0.04f, 0.92f)
            : new Color(0.09f, 0.06f, 0.03f, 0.88f);
        s.BorderColor = highlight
            ? new Color(0.90f, 0.65f, 0.18f, 1.00f)
            : new Color(0.40f, 0.28f, 0.10f, 0.70f);
        s.SetBorderWidthAll(2);
        s.SetCornerRadiusAll(4);
        s.ContentMarginLeft = s.ContentMarginRight = 8f;
        s.ContentMarginTop  = s.ContentMarginBottom = 5f;
        return s;
    }

    private static StyleBoxFlat SelectedCardStyle()
    {
        var s = new StyleBoxFlat();
        s.BgColor     = new Color(0.22f, 0.12f, 0.04f, 0.95f);
        s.BorderColor = new Color(0.96f, 0.74f, 0.18f, 1.00f);
        s.SetBorderWidthAll(3);
        s.SetCornerRadiusAll(4);
        s.ContentMarginLeft = s.ContentMarginRight = 8f;
        s.ContentMarginTop  = s.ContentMarginBottom = 5f;
        return s;
    }

    private void BuildPreviewPanel(float x, float y, float w)
    {
        float panelH = 400f;
        var panel = new ColorRect();
        panel.Color    = new Color(0.07f, 0.05f, 0.03f, 0.85f);
        panel.Position = new Vector2(x, y);
        panel.Size     = new Vector2(w, panelH);
        AddChild(panel);

        // Character sprite preview
        _previewSprite = new CharacterSprite();
        _previewSprite.CharacterRace = CharacterSprite.Race.Human;
        _previewSprite.Facing        = CharacterSprite.Dir.Down;
        _previewSprite.Position      = new Vector2(x + w * 0.5f, y + 90f);
        AddChild(_previewSprite);

        var previewTitle = new Label();
        previewTitle.Text = "PREVIEW";
        previewTitle.AddThemeColorOverride("font_color", new Color(0.65f, 0.50f, 0.25f));
        previewTitle.AddThemeFontSizeOverride("font_size", 12);
        previewTitle.HorizontalAlignment = HorizontalAlignment.Center;
        previewTitle.Size     = new Vector2(w, 16f);
        previewTitle.Position = new Vector2(x, y + 6f);
        AddChild(previewTitle);

        float statY = y + 150f;
        float lx    = x + 10f;

        _previewMight = MakeStatLabel(lx, statY,       "Might",     new Color(0.90f, 0.30f, 0.25f));
        _previewSpeed = MakeStatLabel(lx, statY + 28f, "Speed",     new Color(0.35f, 0.80f, 0.40f));
        _previewIntellect = MakeStatLabel(lx, statY + 56f, "Intellect", new Color(0.35f, 0.55f, 0.90f));

        _previewRaceBonus = new Label();
        _previewRaceBonus.AddThemeColorOverride("font_color", new Color(0.80f, 0.70f, 0.45f));
        _previewRaceBonus.AddThemeFontSizeOverride("font_size", 11);
        _previewRaceBonus.Position = new Vector2(lx, statY + 90f);
        _previewRaceBonus.Size     = new Vector2(w - 16f, 40f);
        _previewRaceBonus.AutowrapMode = TextServer.AutowrapMode.Word;
        AddChild(_previewRaceBonus);

        _previewSkills = new Label();
        _previewSkills.AddThemeColorOverride("font_color", new Color(0.75f, 0.65f, 0.40f));
        _previewSkills.AddThemeFontSizeOverride("font_size", 11);
        _previewSkills.Position = new Vector2(lx, statY + 140f);
        _previewSkills.Size     = new Vector2(w - 16f, 40f);
        _previewSkills.AutowrapMode = TextServer.AutowrapMode.Word;
        AddChild(_previewSkills);
    }

    private Label MakeStatLabel(float x, float y, string name, Color color)
    {
        var lbl = new Label();
        lbl.AddThemeColorOverride("font_color", color);
        lbl.AddThemeFontSizeOverride("font_size", 13);
        lbl.Position = new Vector2(x, y);
        lbl.Size     = new Vector2(160f, 22f);
        AddChild(lbl);
        return lbl;
    }

    private static Button MakeBeginButton()
    {
        var btn = new Button();
        btn.Text = "BEGIN YOUR STORY";
        btn.Size = new Vector2(260f, 52f);
        btn.AddThemeColorOverride("font_color", new Color(0.10f, 0.07f, 0.02f));
        btn.AddThemeFontSizeOverride("font_size", 20);

        var s = new StyleBoxFlat();
        s.BgColor = new Color(0.90f, 0.65f, 0.15f);
        s.SetBorderWidthAll(0);
        s.SetCornerRadiusAll(6);
        btn.AddThemeStyleboxOverride("normal", s);

        var sh = new StyleBoxFlat();
        sh.BgColor = new Color(1.00f, 0.80f, 0.25f);
        sh.SetBorderWidthAll(0);
        sh.SetCornerRadiusAll(6);
        btn.AddThemeStyleboxOverride("hover",   sh);
        btn.AddThemeStyleboxOverride("pressed", sh);
        return btn;
    }

    // ── State updates ─────────────────────────────────────────

    private void RefreshCards()
    {
        for (int i = 0; i < _raceCards.Count; i++)
        {
            bool sel = Races[i].Name == _selectedRace;
            _raceCards[i].AddThemeStyleboxOverride("normal", sel ? SelectedCardStyle() : CardStyle(false));
            _raceCards[i].AddThemeColorOverride("font_color",
                sel ? new Color(1.0f, 0.9f, 0.6f) : new Color(0.88f, 0.80f, 0.60f));
        }
        for (int i = 0; i < _archCards.Count; i++)
        {
            bool sel = Archetypes[i].Name == _selectedArchetype;
            _archCards[i].AddThemeStyleboxOverride("normal", sel ? SelectedCardStyle() : CardStyle(false));
            _archCards[i].AddThemeColorOverride("font_color",
                sel ? new Color(1.0f, 0.9f, 0.6f) : new Color(0.88f, 0.80f, 0.60f));
        }
    }

    private void RefreshPreview()
    {
        // Find archetype data
        (string Name, string Desc, int M, int S, int I, string Skills) arch = default;
        foreach (var a in Archetypes)
            if (a.Name == _selectedArchetype) { arch = a; break; }

        var (rm, rs, ri) = RaceBonus.GetValueOrDefault(_selectedRace, (0, 0, 0));

        _previewMight.Text     = $"Might:     {arch.M + rm}";
        _previewSpeed.Text     = $"Speed:     {arch.S + rs}";
        _previewIntellect.Text = $"Intellect: {arch.I + ri}";

        // Race lore bonus line
        foreach (var r in Races)
            if (r.Name == _selectedRace) { _previewRaceBonus.Text = r.Bonus; break; }

        _previewSkills.Text = "Skills: " + arch.Skills;

        // Update sprite race
        foreach (var r in Races)
            if (r.Name == _selectedRace) { _previewSprite.CharacterRace = r.SpriteRace; break; }

        if (IsInsideTree()) _previewSprite.QueueRedraw();
    }

    private void OnBeginPressed()
    {
        EmitSignal(SignalName.CharacterConfirmed, _selectedRace, _selectedArchetype);
    }

    // ── Helpers ───────────────────────────────────────────────

    private static string Truncate(string s, int max)
        => s.Length <= max ? s : s[..max] + "…";
}
