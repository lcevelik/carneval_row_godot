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

    // Set to true for ambient (non-story) NPCs so they wander their spawn area.
    public bool WanderEnabled = false;

    [Signal] public delegate void DialogueRequestedEventHandler(string nodeId);

    private Label _interactLabel = null!;
    private CharacterSprite _sprite = null!;
    private bool _talking;

    // ── Wander state ──────────────────────────────────────
    private const float WanderRadius = 80f;
    private const float WanderSpeed  = 22f;
    private Vector2 _homePos;
    private Vector2 _wanderVel;
    private float   _wanderTimer;
    private static readonly System.Random _wRng = new();

    // ── Indicator state ───────────────────────────────────
    private float _indicatorTime;
    private bool  _showIndicator;  // "!" visible when true

    public override void _Draw()
    {
        if (_talking)
        {
            DrawCircle(new Vector2(0f, -20f), 24f, new Color(1f, 0.88f, 0.35f, 0.18f));
            DrawArc(new Vector2(0f, -20f), 24f, 0f, Mathf.Tau, 32, new Color(1f, 0.88f, 0.35f, 0.70f), 2.5f);
        }

        if (_showIndicator && !_talking && !string.IsNullOrEmpty(DialogueId))
        {
            float bobY  = -68f + Mathf.Sin(_indicatorTime * 3.0f) * 4f;
            var bgColor = new Color(0.10f, 0.06f, 0.02f, 0.80f);
            var diColor = new Color(1.0f,  0.85f, 0.20f, 0.92f);

            // Diamond background
            DrawPolygon(new Vector2[] {
                new Vector2(0f,   bobY - 9f),
                new Vector2(8f,   bobY),
                new Vector2(0f,   bobY + 9f),
                new Vector2(-8f,  bobY),
            }, new Color[] { bgColor, bgColor, bgColor, bgColor });

            // "!" stem
            DrawRect(new Rect2(-1.5f, bobY - 5.5f, 3f, 6.5f), diColor);
            // "!" dot
            DrawCircle(new Vector2(0f, bobY + 3f), 1.6f, diColor);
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

        DialogueEngine.Instance.DialogueEnded += OnGlobalDialogueEnded;

        _homePos      = Position;
        _wanderTimer  = (float)(_wRng.NextDouble() * 2.0 + 0.3); // stagger initial moves
        _showIndicator = !string.IsNullOrEmpty(DialogueId);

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

    private void OnGlobalDialogueEnded()
    {
        _talking = false;
        if (IsInsideTree()) QueueRedraw();
    }

    public override void _ExitTree()
    {
        DialogueEngine.Instance.DialogueEnded -= OnGlobalDialogueEnded;
    }

    public override void _Process(double delta)
    {
        if (WanderEnabled && !DialogueEngine.Instance.IsActive)
            UpdateWander((float)delta);

        if (_showIndicator && !string.IsNullOrEmpty(DialogueId))
        {
            _indicatorTime += (float)delta;
            if (IsInsideTree()) QueueRedraw();
        }
    }

    private void UpdateWander(float dt)
    {
        _wanderTimer -= dt;
        if (_wanderTimer <= 0f)
        {
            if (_wRng.NextDouble() < 0.60)
            {
                float angle = (float)(_wRng.NextDouble() * Mathf.Tau);
                _wanderVel   = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * WanderSpeed;
                _wanderTimer = (float)(_wRng.NextDouble() * 1.5 + 1.0);
            }
            else
            {
                _wanderVel   = Vector2.Zero;
                _wanderTimer = (float)(_wRng.NextDouble() * 1.5 + 0.5);
            }
        }

        if (_wanderVel == Vector2.Zero)
        {
            _sprite.SetMoving(false);
            return;
        }

        // Redirect toward home when straying too far
        if ((Position - _homePos).Length() > WanderRadius)
            _wanderVel = (_homePos - Position).Normalized() * WanderSpeed;

        Position += _wanderVel * dt;
        _sprite.SetMoving(true);

        // Face direction of travel
        if (Mathf.Abs(_wanderVel.X) > Mathf.Abs(_wanderVel.Y))
            _sprite.Facing = _wanderVel.X > 0f ? CharacterSprite.Dir.Right : CharacterSprite.Dir.Left;
        else
            _sprite.Facing = _wanderVel.Y > 0f ? CharacterSprite.Dir.Down : CharacterSprite.Dir.Up;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is PlayerCharacter p)
        {
            // Only register as interactive if this NPC actually has dialogue.
            if (!string.IsNullOrEmpty(DialogueId))
            {
                p.NearbyNpc = this;
                _interactLabel.Visible = true;
                _showIndicator = false;
            }
            // Always stop wandering when player is adjacent — prevents physics jitter.
            _wanderVel   = Vector2.Zero;
            _wanderTimer = 2.0f; // brief pause before wandering again after player leaves
            if (IsInsideTree()) QueueRedraw();
        }
    }

    private void OnBodyExited(Node2D body)
    {
        if (body is PlayerCharacter p && p.NearbyNpc == this)
        {
            p.NearbyNpc = null;
            _interactLabel.Visible = false;
            _showIndicator = !string.IsNullOrEmpty(DialogueId);
            if (IsInsideTree()) QueueRedraw();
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
