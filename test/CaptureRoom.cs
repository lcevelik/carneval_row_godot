using Godot;

public partial class CaptureRoom : SceneTree
{
    private int _frame;

    public override void _Initialize()
    {
        var scene = GD.Load<PackedScene>("res://scenes/main.tscn");
        Root.AddChild(scene.Instantiate());
    }

    public override bool _Process(double delta)
    {
        _frame++;
        if (_frame == 180)
        {
            var img = Root.GetTexture().GetImage();
            img.SavePng("/tmp/room_art.png");
            GD.Print("Screenshot saved to /tmp/room_art.png");
            Quit();
        }
        return false;
    }
}
