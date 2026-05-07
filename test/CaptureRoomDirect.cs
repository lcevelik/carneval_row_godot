using Godot;

/// Directly renders a RoomScene (no full game) to capture the art style.
public partial class CaptureRoomDirect : SceneTree
{
    private int _frame;
    private RoomScene.RoomId _targetRoom = RoomScene.RoomId.CarnivalRow;

    public override void _Initialize()
    {
        // Viewport matches game resolution
        Root.ContentScaleFactor = 1f;

        var world = new Node2D();
        world.Name = "World";
        Root.AddChild(world);

        // Room
        var room = new RoomScene();
        room.Name = "Room";
        world.AddChild(room);
        room.LoadRoom(_targetRoom);

        // Camera centered on the room
        var cam = new Camera2D();
        cam.Zoom = new Vector2(2f, 2f);
        cam.Position = new Vector2(
            room.RoomWidthPx  / 2f,
            room.RoomHeightPx / 2f);
        world.AddChild(cam);

        // NPCs sample — add Verity (Pix) and Torin (Trow) to show characters
        var verity = new NpcCharacter();
        verity.DisplayName  = "Verity";
        verity.DialogueId   = "";
        verity.Race         = CharacterSprite.Race.Pix;
        verity.FacingDir    = CharacterSprite.Dir.Down;
        verity.SkinColor    = new Color(0.72f, 0.58f, 0.82f);
        verity.HairColor    = new Color(0.42f, 0.20f, 0.60f);
        verity.ClothColor   = new Color(0.50f, 0.20f, 0.72f);
        verity.LegColor     = new Color(0.30f, 0.10f, 0.45f);
        verity.Position     = new Vector2(12 * 32f, 7 * 32f);
        verity.WanderEnabled = false;
        world.AddChild(verity);

        var torin = new NpcCharacter();
        torin.DisplayName  = "Torin";
        torin.DialogueId   = "";
        torin.Race         = CharacterSprite.Race.Trow;
        torin.FacingDir    = CharacterSprite.Dir.Down;
        torin.SkinColor    = new Color(0.55f, 0.60f, 0.65f);
        torin.HairColor    = new Color(0.35f, 0.38f, 0.42f);
        torin.ClothColor   = new Color(0.28f, 0.30f, 0.32f);
        torin.LegColor     = new Color(0.18f, 0.20f, 0.22f);
        torin.Position     = new Vector2(8 * 32f, 5 * 32f);
        torin.WanderEnabled = false;
        world.AddChild(torin);
    }

    public override bool _Process(double delta)
    {
        _frame++;
        if (_frame == 120) // 2 seconds — enough for wing shimmer to start
        {
            var img = Root.GetTexture().GetImage();
            img.SavePng("/tmp/carnival_direct.png");
            GD.Print("Direct capture saved");
            Quit();
        }
        return false;
    }
}
