using Godot;

/// Visible doorway/archway placed in a room. Player walks into it to change rooms.
public partial class ExitZone : Node2D
{
    [Signal] public delegate void ExitTriggeredEventHandler(int targetRoomId);

    public string ExitLabel = "";
    public int TargetRoom;          // cast to RoomScene.RoomId by caller

    private bool _playerInside;

    public override void _Ready()
    {
        var area = new Area2D();
        area.CollisionLayer = 0;
        area.CollisionMask  = 1;
        var shape = new CollisionShape2D();
        var rect  = new RectangleShape2D();
        rect.Size = new Vector2(40f, 52f);
        shape.Shape = rect;
        area.AddChild(shape);
        area.BodyEntered += OnBodyEntered;
        area.BodyExited  += OnBodyExited;
        AddChild(area);
    }

    public override void _Draw()
    {
        // Archway frame
        var archColor  = new Color(0.55f, 0.42f, 0.20f);
        var glowColor  = new Color(0.80f, 0.65f, 0.25f, 0.35f);
        var innerColor = new Color(0.12f, 0.08f, 0.20f, 0.85f);

        // Soft glow behind the arch
        DrawRect(new Rect2(-24f, -34f, 48f, 60f), glowColor);

        // Inner dark portal
        DrawRect(new Rect2(-18f, -30f, 36f, 52f), innerColor);

        // Left pillar
        DrawRect(new Rect2(-24f, -30f, 6f, 52f), archColor);
        // Right pillar
        DrawRect(new Rect2(18f, -30f, 6f, 52f), archColor);
        // Top lintel
        DrawRect(new Rect2(-24f, -36f, 48f, 6f), archColor);

        // Animated shimmer line (uses position as seed for stable flicker)
        float t = (float)(Time.GetTicksMsec() % 2000) / 2000f;
        float shimmerY = Mathf.Lerp(-28f, 18f, t);
        DrawLine(new Vector2(-16f, shimmerY), new Vector2(16f, shimmerY),
                 new Color(1f, 0.90f, 0.50f, 0.25f), 1.5f);

        // Label
        if (ExitLabel.Length > 0)
        {
            DrawString(ThemeDB.FallbackFont, new Vector2(-20f, -40f), ExitLabel,
                       HorizontalAlignment.Left, -1, 10,
                       new Color(0.85f, 0.78f, 0.55f));
        }
    }

    public override void _Process(double delta)
    {
        if (_playerInside && IsInsideTree())
            QueueRedraw(); // keep shimmer animating
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is not PlayerCharacter) return;
        _playerInside = true;
        EmitSignal(SignalName.ExitTriggered, TargetRoom);
    }

    private void OnBodyExited(Node2D body)
    {
        if (body is not PlayerCharacter) return;
        _playerInside = false;
    }
}
