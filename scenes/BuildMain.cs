using Godot;

/// Builds main.tscn — top-down RPG scene.
/// Run: dotnet build && godot --headless --script scenes/BuildMain.cs
public partial class BuildMain : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Building main.tscn (top-down)...");

        var temp = new Node();
        var root = new Node2D();
        root.Name = "Main";
        temp.AddChild(root);

        // ── World node (contains room + npcs + player) ──
        var world = new Node2D();
        world.Name = "World";
        root.AddChild(world);

        // Room (RoomScene script applied below)
        var room = new Node2D();
        room.Name = "Room";
        world.AddChild(room);

        // NPC container
        var npcs = new Node();
        npcs.Name = "NPCs";
        world.AddChild(npcs);

        // Player (PlayerCharacter script applied below)
        var player = new CharacterBody2D();
        player.Name = "Player";
        world.AddChild(player);

        // ── Game UI (CanvasLayer 10 — dialogue overlay) ──
        var gameUI = new CanvasLayer();
        gameUI.Name = "GameUI";
        gameUI.Layer = 10;
        root.AddChild(gameUI);

        // Location label (top-left)
        var locationLabel = new Label();
        locationLabel.Name = "LocationLabel";
        locationLabel.Position = new Vector2(16, 12);
        locationLabel.Text = "";
        locationLabel.AddThemeColorOverride("font_color", new Color(0.65f, 0.60f, 0.55f));
        gameUI.AddChild(locationLabel);

        // Journal button (top-right)
        var journalBtn = new Button();
        journalBtn.Name = "JournalBtn";
        journalBtn.Position = new Vector2(1080, 8);
        journalBtn.Size = new Vector2(185, 36);
        journalBtn.Text = "JOURNAL  [J]";
        ApplyButtonStyle(journalBtn);
        gameUI.AddChild(journalBtn);

        // Dialogue Box (bottom strip)
        var dialogueBox = new Panel();
        dialogueBox.Name = "DialogueBox";
        dialogueBox.Position = new Vector2(0, 520);
        dialogueBox.Size = new Vector2(1280, 200);
        var dbStyle = new StyleBoxFlat();
        dbStyle.BgColor = new Color(0.05f, 0.03f, 0.10f, 0.93f);
        dbStyle.BorderColor = new Color(0.30f, 0.22f, 0.45f);
        dbStyle.BorderWidthTop = 2;
        dialogueBox.AddThemeStyleboxOverride("panel", dbStyle);
        gameUI.AddChild(dialogueBox);

        // Portrait box
        var portraitBox = new Panel();
        portraitBox.Name = "PortraitBox";
        portraitBox.Position = new Vector2(10, 10);
        portraitBox.Size = new Vector2(175, 175);
        var pbStyle = new StyleBoxFlat();
        pbStyle.BgColor = new Color(0.08f, 0.05f, 0.15f);
        pbStyle.BorderColor = new Color(0.35f, 0.25f, 0.50f);
        pbStyle.BorderWidthLeft = pbStyle.BorderWidthRight = pbStyle.BorderWidthTop = pbStyle.BorderWidthBottom = 2;
        portraitBox.AddThemeStyleboxOverride("panel", pbStyle);
        dialogueBox.AddChild(portraitBox);

        var portraitLabel = new Label();
        portraitLabel.Name = "PortraitLabel";
        portraitLabel.Position = new Vector2(0, 0);
        portraitLabel.Size = new Vector2(175, 175);
        portraitLabel.HorizontalAlignment = HorizontalAlignment.Center;
        portraitLabel.VerticalAlignment = VerticalAlignment.Center;
        portraitLabel.Text = "◆";
        portraitLabel.AddThemeColorOverride("font_color", new Color(0.6f, 0.5f, 0.75f));
        portraitLabel.AddThemeFontSizeOverride("font_size", 48);
        portraitBox.AddChild(portraitLabel);

        // Text box
        var textBox = new Panel();
        textBox.Name = "TextBox";
        textBox.Position = new Vector2(196, 10);
        textBox.Size = new Vector2(1070, 175);
        textBox.AddThemeStyleboxOverride("panel", new StyleBoxEmpty());
        dialogueBox.AddChild(textBox);

        var speakerLabel = new Label();
        speakerLabel.Name = "SpeakerLabel";
        speakerLabel.Position = new Vector2(4, 4);
        speakerLabel.Size = new Vector2(1060, 28);
        speakerLabel.AddThemeColorOverride("font_color", new Color(0.85f, 0.75f, 0.55f));
        speakerLabel.AddThemeFontSizeOverride("font_size", 18);
        textBox.AddChild(speakerLabel);

        var dialogueText = new RichTextLabel();
        dialogueText.Name = "DialogueText";
        dialogueText.Position = new Vector2(4, 36);
        dialogueText.Size = new Vector2(1060, 110);
        dialogueText.BbcodeEnabled = false;
        dialogueText.ScrollActive = false;
        dialogueText.AddThemeColorOverride("default_color", new Color(0.90f, 0.87f, 0.82f));
        dialogueText.AddThemeFontSizeOverride("normal_font_size", 17);
        textBox.AddChild(dialogueText);

        var advanceLabel = new Label();
        advanceLabel.Name = "AdvanceLabel";
        advanceLabel.Position = new Vector2(0, 145);
        advanceLabel.Size = new Vector2(1060, 28);
        advanceLabel.Text = "▼  Click or press SPACE to continue  ▼";
        advanceLabel.HorizontalAlignment = HorizontalAlignment.Center;
        advanceLabel.AddThemeColorOverride("font_color", new Color(0.70f, 0.62f, 0.85f));
        advanceLabel.AddThemeFontSizeOverride("font_size", 15);
        textBox.AddChild(advanceLabel);

        // Choice Panel
        var choicePanel = new Panel();
        choicePanel.Name = "ChoicePanel";
        choicePanel.Position = new Vector2(290, 220);
        choicePanel.Size = new Vector2(700, 280);
        choicePanel.Visible = false;
        var cpStyle = new StyleBoxFlat();
        cpStyle.BgColor = new Color(0.04f, 0.02f, 0.09f, 0.95f);
        cpStyle.BorderColor = new Color(0.35f, 0.25f, 0.50f);
        cpStyle.BorderWidthLeft = cpStyle.BorderWidthRight = cpStyle.BorderWidthTop = cpStyle.BorderWidthBottom = 2;
        cpStyle.ContentMarginLeft = cpStyle.ContentMarginRight = cpStyle.ContentMarginTop = cpStyle.ContentMarginBottom = 12;
        choicePanel.AddThemeStyleboxOverride("panel", cpStyle);
        gameUI.AddChild(choicePanel);

        var choiceList = new VBoxContainer();
        choiceList.Name = "ChoiceList";
        choiceList.Position = new Vector2(12, 12);
        choiceList.Size = new Vector2(676, 256);
        choiceList.AddThemeConstantOverride("separation", 10);
        choicePanel.AddChild(choiceList);

        // ── Journal Layer (CanvasLayer 20) ──
        var journalLayer = new CanvasLayer();
        journalLayer.Name = "JournalLayer";
        journalLayer.Layer = 20;
        journalLayer.Visible = false;
        root.AddChild(journalLayer);

        var journalPanel = new Panel();
        journalPanel.Name = "JournalPanel";
        journalPanel.Position = new Vector2(0, 0);
        journalPanel.Size = new Vector2(1280, 720);
        var jpStyle = new StyleBoxFlat();
        jpStyle.BgColor = new Color(0.04f, 0.03f, 0.08f, 0.96f);
        journalPanel.AddThemeStyleboxOverride("panel", jpStyle);
        journalLayer.AddChild(journalPanel);

        var journalTitle = new Label();
        journalTitle.Name = "JournalTitle";
        journalTitle.Position = new Vector2(160, 24);
        journalTitle.Size = new Vector2(960, 40);
        journalTitle.Text = "MIRA'S JOURNAL";
        journalTitle.HorizontalAlignment = HorizontalAlignment.Center;
        journalTitle.AddThemeColorOverride("font_color", new Color(0.85f, 0.75f, 0.55f));
        journalTitle.AddThemeFontSizeOverride("font_size", 24);
        journalPanel.AddChild(journalTitle);

        var divider = new ColorRect();
        divider.Name = "Divider";
        divider.Position = new Vector2(80, 72);
        divider.Size = new Vector2(1120, 2);
        divider.Color = new Color(0.30f, 0.22f, 0.40f);
        journalPanel.AddChild(divider);

        var journalHint = new Label();
        journalHint.Name = "JournalHint";
        journalHint.Position = new Vector2(160, 56);
        journalHint.Size = new Vector2(960, 20);
        journalHint.Text = "Press J or ESC to close";
        journalHint.HorizontalAlignment = HorizontalAlignment.Center;
        journalHint.AddThemeColorOverride("font_color", new Color(0.45f, 0.40f, 0.55f));
        journalHint.AddThemeFontSizeOverride("font_size", 13);
        journalPanel.AddChild(journalHint);

        var journalScroll = new ScrollContainer();
        journalScroll.Name = "JournalScroll";
        journalScroll.Position = new Vector2(80, 84);
        journalScroll.Size = new Vector2(1120, 570);
        journalPanel.AddChild(journalScroll);

        var journalEntries = new VBoxContainer();
        journalEntries.Name = "JournalEntries";
        journalEntries.AddThemeConstantOverride("separation", 8);
        journalScroll.AddChild(journalEntries);

        var journalClose = new Button();
        journalClose.Name = "JournalClose";
        journalClose.Position = new Vector2(1100, 14);
        journalClose.Size = new Vector2(145, 36);
        journalClose.Text = "CLOSE  [ESC]";
        ApplyButtonStyle(journalClose);
        journalPanel.AddChild(journalClose);

        // ── Attach scripts (SetScript disposes C# wrappers) ──
        room.SetScript(GD.Load("res://scripts/RoomScene.cs"));
        player.SetScript(GD.Load("res://scripts/PlayerCharacter.cs"));
        gameUI.SetScript(GD.Load("res://scripts/DialogueUI.cs"));
        journalPanel.SetScript(GD.Load("res://scripts/JournalUI.cs"));

        root.SetScript(GD.Load("res://scripts/SceneDirector.cs"));
        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/main.tscn");
    }

    private static void ApplyButtonStyle(Button btn)
    {
        var normal = new StyleBoxFlat();
        normal.BgColor = new Color(0.08f, 0.05f, 0.14f, 0.90f);
        normal.BorderColor = new Color(0.35f, 0.26f, 0.50f);
        normal.BorderWidthLeft = normal.BorderWidthRight = normal.BorderWidthTop = normal.BorderWidthBottom = 1;
        normal.ContentMarginLeft = normal.ContentMarginRight = 12;
        normal.ContentMarginTop = normal.ContentMarginBottom = 6;
        btn.AddThemeStyleboxOverride("normal", normal);

        var hover = new StyleBoxFlat();
        hover.BgColor = new Color(0.16f, 0.10f, 0.26f, 0.95f);
        hover.BorderColor = new Color(0.55f, 0.42f, 0.75f);
        hover.BorderWidthLeft = hover.BorderWidthRight = hover.BorderWidthTop = hover.BorderWidthBottom = 1;
        hover.ContentMarginLeft = hover.ContentMarginRight = 12;
        hover.ContentMarginTop = hover.ContentMarginBottom = 6;
        btn.AddThemeStyleboxOverride("hover", hover);

        btn.AddThemeColorOverride("font_color", new Color(0.75f, 0.70f, 0.85f));
        btn.AddThemeColorOverride("font_hover_color", new Color(0.95f, 0.90f, 1f));
    }
}
