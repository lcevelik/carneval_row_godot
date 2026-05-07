using Godot;

/// A character placed in the world. Player approaches and presses E to trigger dialogue.
public partial class NpcCharacter : Node2D
{
    public string DisplayName = "NPC";
    public string DialogueId  = "";
    public CharacterSprite.Race Race      = CharacterSprite.Race.Human;
    public CharacterSprite.Dir  FacingDir = CharacterSprite.Dir.Down;
    public Color SkinColor  = new Color(0.83f, 0.59f, 0.42f);
    public Color HairColor  = new Color(0.36f, 0.20f, 0.09f);
    public Color ClothColor = new Color(0.30f, 0.30f, 0.40f);
    public Color LegColor   = new Color(0.18f, 0.18f, 0.25f);

    [Signal] public delegate void DialogueRequestedEventHandler(string nodeId);

    private Label _interactLabel = null!;
    private CharacterSprite _sprite = null!;
    private bool _talking;

    public override void _Draw()
    {
        if (_talking)
        {
            DrawCircle(new Vector2(0f, -20f), 24f, new Color(1f, 0.88f, 0.35f, 0.18f));
            DrawArc(new Vector2(0f, -20f), 24f, 0f, Mathf.Tau, 32, new Color(1f, 0.88f, 0.35f, 0.70f), 2.5f);
        }
    }

    public override void _Ready()
    {
        // Sprite
        _sprite = new CharacterSprite();
        _sprite.CharacterRace = Race;
        _sprite.Facing     = FacingDir;
        _sprite.SkinColor  = SkinColor;
        _sprite.HairColor  = HairColor;
        _sprite.ClothColor = ClothColor;
        _sprite.LegColor   = LegColor;
        AddChild(_sprite);

        DialogueEngine.Instance.DialogueEnded += () => { _talking = false; QueueRedraw(); };

        // Name label (floats above character)
        var nameLabel = new Label();
        nameLabel.Text = DisplayName;
        nameLabel.Position = new Vector2(-60f, -62f);
        nameLabel.Size = new Vector2(120f, 20f);
        nameLabel.HorizontalAlignment = HorizontalAlignment.Center;
        nameLabel.AddThemeColorOverride("font_color", new Color(0.90f, 0.85f, 0.70f));
        nameLabel.AddThemeFontSizeOverride("font_size", 12);
        AddChild(nameLabel);

        // Interact hint
        _interactLabel = new Label();
        _interactLabel.Text = "[E]/Click";
        _interactLabel.Position = new Vector2(-30f, -78f);
        _interactLabel.Size = new Vector2(60f, 18f);
        _interactLabel.HorizontalAlignment = HorizontalAlignment.Center;
        _interactLabel.AddThemeColorOverride("font_color", new Color(1f, 0.95f, 0.5f));
        _interactLabel.AddThemeFontSizeOverride("font_size", 11);
        _interactLabel.Visible = false;
        AddChild(_interactLabel);

        // Proximity area
        var area = new Area2D();
        area.CollisionLayer = 0;
        area.CollisionMask  = 1;
        var areaCol = new CollisionShape2D();
        var circle  = new CircleShape2D();
        circle.Radius = 60f;
        areaCol.Shape = circle;
        area.AddChild(areaCol);
        area.BodyEntered += OnBodyEntered;
        area.BodyExited  += OnBodyExited;
        AddChild(area);

        // Physical blocker (player can't walk through NPC)
        var body    = new StaticBody2D();
        var bodyCol = new CollisionShape2D();
        var bodyShape = new CircleShape2D();
        bodyShape.Radius = 12f;
        bodyCol.Shape = bodyShape;
        bodyCol.Position = new Vector2(0f, -12f);
        body.AddChild(bodyCol);
        AddChild(body);
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is PlayerCharacter p)
        {
            p.NearbyNpc = this;
            _interactLabel.Visible = !string.IsNullOrEmpty(DialogueId);
        }
    }

    private void OnBodyExited(Node2D body)
    {
        if (body is PlayerCharacter p && p.NearbyNpc == this)
        {
            p.NearbyNpc = null;
            _interactLabel.Visible = false;
        }
    }

    public void TriggerDialogue()
    {
        if (!string.IsNullOrEmpty(DialogueId))
        {
            _talking = true;
            QueueRedraw();
            EmitSignal(SignalName.DialogueRequested, DialogueId);
        }
    }
}
