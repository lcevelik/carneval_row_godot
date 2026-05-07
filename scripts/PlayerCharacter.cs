using Godot;

public partial class PlayerCharacter : CharacterBody2D
{
    private const float Speed = 150f;
    private const float ArrivalRadius = 10f;

    private CharacterSprite _sprite = null!;
    private Node2D _clickMarker = null!;
    public Camera2D Camera { get; private set; } = null!;

    public bool DialogueLocked { get; set; }
    public NpcCharacter? NearbyNpc { get; set; }

    private Vector2? _moveTarget;
    private Label _attackPrompt = null!;

    public override void _Ready()
    {
        // Add WASD to existing ui_* movement actions
        AddKeyToAction("ui_up",    Key.W);
        AddKeyToAction("ui_down",  Key.S);
        AddKeyToAction("ui_left",  Key.A);
        AddKeyToAction("ui_right", Key.D);

        // Register E/F as interact
        if (!InputMap.HasAction("ui_interact"))
            InputMap.AddAction("ui_interact");
        AddKeyToAction("ui_interact", Key.E);
        AddKeyToAction("ui_interact", Key.F);

        // Collision shape
        var col = new CollisionShape2D();
        var cap = new CapsuleShape2D();
        cap.Radius = 7f;
        cap.Height = 18f;
        col.Shape = cap;
        col.Position = new Vector2(0f, -9f);
        AddChild(col);

        // Character sprite (Mira — amber/brown human)
        _sprite = new CharacterSprite();
        _sprite.CharacterRace = CharacterSprite.Race.Human;
        _sprite.SkinColor  = new Color(0.83f, 0.59f, 0.42f);
        _sprite.HairColor  = new Color(0.36f, 0.20f, 0.09f);
        _sprite.ClothColor = new Color(0.60f, 0.38f, 0.16f);
        _sprite.LegColor   = new Color(0.22f, 0.14f, 0.06f);
        AddChild(_sprite);

        // Click marker — small diamond shown at move target
        _clickMarker = new Node2D();
        _clickMarker.Visible = false;
        (GetTree().CurrentScene ?? GetTree().Root).CallDeferred(Node.MethodName.AddChild, _clickMarker);

        // Camera
        Camera = new Camera2D();
        Camera.PositionSmoothingEnabled = true;
        Camera.PositionSmoothingSpeed   = 6f;
        Camera.Zoom = new Vector2(2f, 2f);
        AddChild(Camera);

        // Attack prompt label (world space, floats above player)
        _attackPrompt = new Label();
        _attackPrompt.Text = "⚔ [Q/Space] Attack";
        _attackPrompt.AddThemeColorOverride("font_color", new Color(1f, 0.35f, 0.2f));
        _attackPrompt.AddThemeFontSizeOverride("font_size", 9);
        _attackPrompt.Position = new Vector2(-36f, -48f);
        _attackPrompt.Visible = false;
        AddChild(_attackPrompt);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (DialogueLocked)
        {
            _sprite.SetMoving(false);
            _moveTarget = null;
            _clickMarker.Visible = false;
            Velocity = Vector2.Zero;
            return;
        }

        // Keyboard input (WASD + arrows)
        var keyDir = Vector2.Zero;
        if (Input.IsActionPressed("ui_right")) keyDir.X += 1f;
        if (Input.IsActionPressed("ui_left"))  keyDir.X -= 1f;
        if (Input.IsActionPressed("ui_down"))  keyDir.Y += 1f;
        if (Input.IsActionPressed("ui_up"))    keyDir.Y -= 1f;

        if (keyDir.LengthSquared() > 0f)
        {
            // Keyboard overrides mouse target
            _moveTarget = null;
            _clickMarker.Visible = false;
            Move(keyDir.Normalized());
        }
        else if (_moveTarget.HasValue)
        {
            var toTarget = _moveTarget.Value - GlobalPosition;
            if (toTarget.Length() < ArrivalRadius)
            {
                _moveTarget = null;
                _clickMarker.Visible = false;
                _sprite.SetMoving(false);
                Velocity = Vector2.Zero;
            }
            else
            {
                Move(toTarget.Normalized());
            }
        }
        else
        {
            _sprite.SetMoving(false);
            Velocity = Vector2.Zero;
        }

        MoveAndSlide();

        // Show attack prompt when an enemy is within range
        bool enemyNear = CombatManager.Instance?.NearestEnemy != null;
        _attackPrompt.Visible = enemyNear && !DialogueLocked;
    }

    private void Move(Vector2 dir)
    {
        _sprite.Facing = dir.X > 0.3f  ? CharacterSprite.Dir.Right
                       : dir.X < -0.3f ? CharacterSprite.Dir.Left
                       : dir.Y > 0f    ? CharacterSprite.Dir.Down
                                       : CharacterSprite.Dir.Up;
        _sprite.SetMoving(true);
        Velocity = dir * Speed;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (DialogueLocked) return;

        // E/F key — only interact if NPC has dialogue
        if (@event.IsActionPressed("ui_interact")
            && NearbyNpc != null
            && !string.IsNullOrEmpty(NearbyNpc.DialogueId))
        {
            NearbyNpc.TriggerDialogue();
            GetViewport().SetInputAsHandled();
            return;
        }

        // Mouse click (left OR right) — attack / talk / move
        if (@event is InputEventMouseButton mb && mb.Pressed
            && (mb.ButtonIndex == MouseButton.Left || mb.ButtonIndex == MouseButton.Right))
        {
            // Left-click attacks nearest enemy if one is in range
            if (mb.ButtonIndex == MouseButton.Left
                && CombatManager.Instance?.NearestEnemy != null)
            {
                CombatManager.Instance.TryAttack();
                GetViewport().SetInputAsHandled();
                return;
            }

            if (NearbyNpc != null && !string.IsNullOrEmpty(NearbyNpc.DialogueId))
            {
                NearbyNpc.TriggerDialogue();
                GetViewport().SetInputAsHandled();
                return;
            }
            // Only left-click sets a move target; right-click just interacts (no move).
            if (mb.ButtonIndex == MouseButton.Left)
            {
                _moveTarget = GetGlobalMousePosition();
                _clickMarker.GlobalPosition = _moveTarget.Value;
                _clickMarker.Visible = true;
            }
            GetViewport().SetInputAsHandled();
        }
    }

    public override void _Draw()
    {
        // Draw a small X at click target for visual feedback (drawn in world space via marker)
    }

    private static void AddKeyToAction(string action, Key key)
    {
        if (!InputMap.HasAction(action)) InputMap.AddAction(action);
        foreach (var e in InputMap.ActionGetEvents(action))
            if (e is InputEventKey k && k.PhysicalKeycode == key) return;
        var ev = new InputEventKey();
        ev.PhysicalKeycode = key;
        InputMap.ActionAddEvent(action, ev);
    }
}
