using Godot;
using System.Collections.Generic;

/// Root script for main.tscn — orchestrates scene transitions, journal toggle, and game start.
public partial class SceneDirector : Node2D
{
    private ColorRect _fadeRect = null!;
    private CanvasLayer _journalLayer = null!;
    private Label _locationLabel = null!;
    private Node2D _farLayer = null!, _midLayer = null!, _nearLayer = null!;

    private LocationScene? _locationScene;
    private DialogueUI? _dialogueUI;
    private JournalUI? _journalUI;

    private static readonly Dictionary<string, string> LocationNames = new()
    {
        ["mira_apartment"] = "Mira's Apartment — Evening",
        ["carnival_row"] = "Carnival Row — The Market",
        ["docklands"] = "The Docklands — Dawn",
        ["black_row"] = "The Black Row",
        ["underneath"] = "The Underneath"
    };

    public override void _Ready()
    {
        _fadeRect = GetNode<ColorRect>("FadeRect");
        _journalLayer = GetNode<CanvasLayer>("JournalLayer");
        _locationLabel = GetNode<Label>("GameUI/LocationLabel");
        _farLayer = GetNode<Node2D>("Background/FarLayer");
        _midLayer = GetNode<Node2D>("Background/MidLayer");
        _nearLayer = GetNode<Node2D>("Background/NearLayer");

        _locationScene = GetNode<LocationScene>("Background");
        _dialogueUI = GetNode<DialogueUI>("GameUI");
        _journalUI = GetNode<JournalUI>("JournalLayer/JournalPanel");

        DialogueEngine.Instance.SceneChangeRequested += OnSceneChangeRequested;
        DialogueEngine.Instance.DialogueEnded += OnDialogueEnded;

        GetNode<Button>("GameUI/JournalBtn").Pressed += OnJournalToggle;
        GetNode<Button>("JournalLayer/JournalPanel/JournalClose").Pressed += OnJournalClose;

        _fadeRect.Color = new Color(0, 0, 0, 1);
        LoadScene("mira_apartment", startDialogue: "intro");
        FadeIn();
    }

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("journal_toggle"))
        {
            if (_journalLayer.Visible)
                OnJournalClose();
            else
                OnJournalToggle();
        }
    }

    private void LoadScene(string locationKey, string? startDialogue = null)
    {
        GameState.Instance.CurrentLocation = locationKey;
        _locationLabel.Text = LocationNames.GetValueOrDefault(locationKey, locationKey);
        _locationScene?.SetLocation(locationKey);

        if (startDialogue != null)
            DialogueEngine.Instance.StartDialogue(startDialogue);
    }

    private void OnSceneChangeRequested(string locationKey)
    {
        var tween = CreateTween();
        tween.TweenProperty(_fadeRect, "color:a", 1.0f, 0.6f);
        tween.TweenCallback(Callable.From(() => {
            string nextDialogue = locationKey switch {
                "carnival_row" => "market_arrive",
                "docklands" => "dock_arrive",
                "black_row" => "blackrow_arrive",
                "underneath" => "underneath_enter",
                _ => ""
            };
            LoadScene(locationKey, nextDialogue.Length > 0 ? nextDialogue : null);
            FadeIn();
        }));
    }

    private void OnDialogueEnded()
    {
        // game_complete flag triggers restart hint — the credits node handles restart via AdvanceLabel
    }

    private void OnJournalToggle()
    {
        _journalLayer.Visible = true;
        _journalUI?.RefreshEntries();
    }

    private void OnJournalClose()
    {
        _journalLayer.Visible = false;
    }

    private void FadeIn()
    {
        var tween = CreateTween();
        tween.TweenProperty(_fadeRect, "color:a", 0.0f, 0.6f);
    }
}
