using Godot;
using System.Collections.Generic;

/// Manages the dialogue box: portrait, speaker name, typewriter text, and choice buttons.
public partial class DialogueUI : Node
{
    private Panel _dialogueBox = null!;
    private Panel _portraitBox = null!;
    private Label _portraitLabel = null!;
    private TextureRect _portraitImage = null!;
    private Label _speakerLabel = null!;
    private RichTextLabel _dialogueText = null!;
    private Label _advanceLabel = null!;
    private Panel _choicePanel = null!;
    private VBoxContainer _choiceList = null!;

    private static readonly Dictionary<string, string> PortraitAsset = new()
    {
        ["mira"]        = "player_mira",
        ["inspector"]   = "player_inspector",
        ["smuggler"]    = "player_smuggler",
        ["soldier"]     = "player_soldier",
        ["constable"]   = "player_constable",
        ["mima"]        = "player_mima",
        ["krill"]       = "npc_krill",
        ["torin"]       = "npc_torin",
        ["verity"]      = "npc_verity",
        ["crane"]       = "npc_crane",
        ["aofie"]       = "npc_aofie",
        ["tourmaline"]  = "npc_tourmaline",
        ["mabel"]       = "npc_mabel",
        ["philo"]       = "npc_philo",
        ["bottom"]      = "npc_bottom",
        ["moonshadow"]  = "npc_moonshadow",
    };

    private static Texture2D? TryLoadPortrait(string assetName)
    {
        var absPath = ProjectSettings.GlobalizePath($"res://assets/generated/{assetName}.png");
        try
        {
            var img = Image.LoadFromFile(absPath);
            return img != null ? ImageTexture.CreateFromImage(img) : null;
        }
        catch { return null; }
    }

    private string _fullText = "";
    private float _typeTimer;
    private int _visibleChars;
    private bool _textComplete;
    private bool _waitingForChoice;
    private string[]? _pendingChoices;

    private const float TypeSpeed = 0.008f;  // ~125 chars/sec — snappy but still readable

    private static readonly Dictionary<string, (Color bg, Color fg, string symbol)> Portraits = new()
    {
        ["narrator"]    = (new Color(0.05f, 0.03f, 0.12f), new Color(0.7f, 0.6f, 0.8f), "◆"),
        ["mira"]        = (new Color(0.55f, 0.32f, 0.06f), new Color(1f, 0.9f, 0.6f), "M"),
        ["inspector"]   = (new Color(0.10f, 0.14f, 0.28f), new Color(0.65f, 0.75f, 1.0f), "I"),
        ["smuggler"]    = (new Color(0.22f, 0.10f, 0.32f), new Color(0.85f, 0.65f, 1.0f), "S"),
        ["soldier"]     = (new Color(0.22f, 0.12f, 0.08f), new Color(0.85f, 0.70f, 0.50f), "W"),
        ["verity"]      = (new Color(0.28f, 0.10f, 0.42f), new Color(0.85f, 0.65f, 1f), "V"),
        ["torin"]       = (new Color(0.22f, 0.26f, 0.32f), new Color(0.75f, 0.80f, 0.88f), "T"),
        ["krill"]       = (new Color(0.08f, 0.12f, 0.30f), new Color(0.6f, 0.70f, 1f), "K"),
        ["crane"]       = (new Color(0.35f, 0.03f, 0.03f), new Color(1f, 0.55f, 0.50f), "C"),
        ["aofie"]       = (new Color(0.08f, 0.20f, 0.12f), new Color(0.55f, 0.88f, 0.62f), "A"),
        ["tourmaline"]  = (new Color(0.30f, 0.08f, 0.40f), new Color(0.90f, 0.70f, 1.0f), "T"),
        ["mabel"]       = (new Color(0.28f, 0.18f, 0.08f), new Color(0.88f, 0.74f, 0.52f), "M"),
        ["philo"]       = (new Color(0.10f, 0.16f, 0.28f), new Color(0.60f, 0.72f, 0.92f), "P"),
        ["bottom"]      = (new Color(0.10f, 0.14f, 0.35f), new Color(0.65f, 0.72f, 0.95f), "B"),
        ["moonshadow"]  = (new Color(0.08f, 0.04f, 0.18f), new Color(0.60f, 0.45f, 0.90f), "F"),
        ["constable"]   = (new Color(0.08f, 0.12f, 0.22f), new Color(0.55f, 0.68f, 0.90f), "C"),
        ["mima"]        = (new Color(0.10f, 0.22f, 0.14f), new Color(0.62f, 0.88f, 0.55f), "H"),
    };

    public override void _Ready()
    {
        _dialogueBox  = GetNode<Panel>("DialogueBox");
        _portraitBox  = GetNode<Panel>("DialogueBox/PortraitBox");
        _portraitLabel= GetNode<Label>("DialogueBox/PortraitBox/PortraitLabel");
        _speakerLabel = GetNode<Label>("DialogueBox/TextBox/SpeakerLabel");
        _dialogueText = GetNode<RichTextLabel>("DialogueBox/TextBox/DialogueText");
        _advanceLabel = GetNode<Label>("DialogueBox/TextBox/AdvanceLabel");
        _choicePanel  = GetNode<Panel>("ChoicePanel");
        _choiceList   = GetNode<VBoxContainer>("ChoicePanel/ChoiceList");

        // Portrait image overlay (added at runtime; sits above letter label)
        _portraitImage = new TextureRect();
        _portraitImage.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
        _portraitImage.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;
        _portraitImage.AnchorRight = 1f; _portraitImage.AnchorBottom = 1f;
        _portraitImage.Visible = false;
        _portraitBox.AddChild(_portraitImage);

        _dialogueBox.Visible = false;
        _choicePanel.Visible = false;
        _advanceLabel.Visible = false;

        DialogueEngine.Instance.NodeChanged += OnNodeChanged;
        DialogueEngine.Instance.ChoicesAvailable += OnChoicesAvailable;  // no-arg — fetches data via GetCurrentChoiceTexts()
        DialogueEngine.Instance.DialogueEnded += OnDialogueEnded;
        DialogueEngine.Instance.SceneChangeRequested += _ => OnDialogueEnded();
    }

    public override void _Process(double delta)
    {
        if (_textComplete || _fullText.Length == 0) return;

        _typeTimer += (float)delta;
        while (_typeTimer >= TypeSpeed && _visibleChars < _fullText.Length)
        {
            _typeTimer -= TypeSpeed;
            _visibleChars++;
            _dialogueText.VisibleCharacters = _visibleChars;
        }
        if (_visibleChars >= _fullText.Length)
        {
            _textComplete = true;
            if (_pendingChoices != null)
            {
                ShowChoices(_pendingChoices);
                _pendingChoices = null;
            }
            else if (!_waitingForChoice)
            {
                _advanceLabel.Visible = true;
            }
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        // Keyboard shortcuts for choices: 1-4 or A-D
        if (_waitingForChoice)
        {
            int choiceIdx = -1;
            if (@event is InputEventKey key && key.Pressed && !key.Echo)
            {
                choiceIdx = key.Keycode switch
                {
                    Key.Key1 or Key.A => 0,
                    Key.Key2 or Key.B => 1,
                    Key.Key3 or Key.C => 2,
                    Key.Key4 or Key.D => 3,
                    _ => -1
                };
            }
            if (choiceIdx >= 0)
            {
                var btns = _choiceList.GetChildren();
                if (choiceIdx < btns.Count)
                {
                    OnChoicePressed(choiceIdx);
                    GetViewport().SetInputAsHandled();
                }
            }
            return;
        }

        if (!DialogueEngine.Instance.IsActive) return;

        bool isAdvance = @event.IsActionPressed("ui_advance") ||
                         (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.Pressed);

        if (isAdvance)
        {
            if (!_textComplete)
            {
                // First press: skip typewriter
                _visibleChars = _fullText.Length;
                _dialogueText.VisibleCharacters = -1;
                _textComplete = true;
                if (_pendingChoices != null)
                {
                    ShowChoices(_pendingChoices);
                    _pendingChoices = null;
                }
                else
                {
                    _advanceLabel.Visible = true;
                }
            }
            else
            {
                DialogueEngine.Instance.Advance();
            }
            GetViewport().SetInputAsHandled();
        }
    }

    private void OnNodeChanged(string nodeId, string speaker, string text, string portrait)
    {
        _dialogueBox.Visible = true;
        _waitingForChoice = false;
        _pendingChoices = null;
        _choicePanel.Visible = false;
        ClearChoices();

        _speakerLabel.Text = speaker;
        _fullText = text.Replace("\\n", "\n");
        _visibleChars = 0;
        _typeTimer = 0;
        _textComplete = false;
        _advanceLabel.Visible = false;
        _dialogueText.Text = _fullText;
        _dialogueText.VisibleCharacters = 0;

        string portraitKey = portrait.ToLower();
        // When a "mira" portrait appears for any non-Mira archetype, show their own portrait
        if (portraitKey == "mira")
        {
            var arch = GameState.Instance.Stats.Archetype.ToLower();
            if (PortraitAsset.ContainsKey(arch))
                portraitKey = arch;
        }
        if (Portraits.TryGetValue(portraitKey, out var p))
        {
            var style = new StyleBoxFlat();
            style.BgColor = p.bg;
            style.BorderColor = new Color(p.fg, 0.4f);
            style.BorderWidthLeft = style.BorderWidthRight = style.BorderWidthTop = style.BorderWidthBottom = 2;
            _portraitBox.AddThemeStyleboxOverride("panel", style);
            _portraitLabel.Text = p.symbol;
            _portraitLabel.AddThemeColorOverride("font_color", p.fg);
        }

        // Try to show generated portrait image
        _portraitImage.Visible = false;
        if (PortraitAsset.TryGetValue(portraitKey, out var assetName))
        {
            var tex = TryLoadPortrait(assetName);
            if (tex != null)
            {
                _portraitImage.Texture = tex;
                _portraitImage.Visible = true;
                _portraitLabel.Visible = false;
            }
            else
            {
                _portraitLabel.Visible = true;
            }
        }
        else
        {
            _portraitLabel.Visible = true;
        }
    }

    private void OnChoicesAvailable()
    {
        // Fetch texts directly from engine — avoids string[] Godot signal marshaling issues
        var texts = DialogueEngine.Instance.GetCurrentChoiceTexts();
        _waitingForChoice = true;
        _advanceLabel.Visible = false;

        if (_textComplete)
            ShowChoices(texts);
        else
            _pendingChoices = texts;
    }

    private void ShowChoices(string[] texts)
    {
        _choicePanel.Visible = true;
        ClearChoices();
        for (int i = 0; i < texts.Length; i++)
        {
            int idx = i;
            var btn = new Button();
            btn.Text = $"{(char)('A' + i)}. {texts[i]}";
            btn.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            btn.CustomMinimumSize = new Vector2(600, 50);
            btn.Pressed += () => OnChoicePressed(idx);
            ApplyChoiceStyle(btn);
            _choiceList.AddChild(btn);
        }
    }

    private void OnChoicePressed(int index)
    {
        _choicePanel.Visible = false;
        ClearChoices();
        _waitingForChoice = false;
        DialogueEngine.Instance.SelectChoice(index);
    }

    private void OnDialogueEnded()
    {
        _dialogueBox.Visible = false;
        _choicePanel.Visible = false;
        ClearChoices();
        _waitingForChoice = false;
    }

    private void ClearChoices()
    {
        foreach (Node child in _choiceList.GetChildren())
            child.QueueFree();
    }

    private static void ApplyChoiceStyle(Button btn)
    {
        var normal = new StyleBoxFlat();
        normal.BgColor = new Color(0.08f, 0.06f, 0.15f, 0.92f);
        normal.BorderColor = new Color(0.4f, 0.3f, 0.6f);
        normal.BorderWidthLeft = normal.BorderWidthRight = normal.BorderWidthTop = normal.BorderWidthBottom = 2;
        normal.ContentMarginLeft = normal.ContentMarginRight = 16;
        normal.ContentMarginTop = normal.ContentMarginBottom = 8;
        btn.AddThemeStyleboxOverride("normal", normal);

        var hover = new StyleBoxFlat();
        hover.BgColor = new Color(0.20f, 0.15f, 0.35f, 0.95f);
        hover.BorderColor = new Color(0.6f, 0.5f, 0.9f);
        hover.BorderWidthLeft = hover.BorderWidthRight = hover.BorderWidthTop = hover.BorderWidthBottom = 2;
        hover.ContentMarginLeft = hover.ContentMarginRight = 16;
        hover.ContentMarginTop = hover.ContentMarginBottom = 8;
        btn.AddThemeStyleboxOverride("hover", hover);

        btn.AddThemeColorOverride("font_color", new Color(0.9f, 0.85f, 1f));
        btn.AddThemeColorOverride("font_hover_color", new Color(1f, 0.95f, 1f));
    }
}
