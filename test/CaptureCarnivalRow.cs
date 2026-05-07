using Godot;

/// Jumps straight to CarnivalRow, waits for lamp glow and market stalls to render.
public partial class CaptureCarnivalRow : SceneTree
{
    private int _frame;
    private bool _sceneReady;

    public override void _Initialize()
    {
        var scene = GD.Load<PackedScene>("res://scenes/main.tscn");
        Root.AddChild(scene.Instantiate());
    }

    public override bool _Process(double delta)
    {
        _frame++;

        // After 30 frames, set flags to unlock CarnivalRow and teleport there
        if (_frame == 30 && !_sceneReady)
        {
            _sceneReady = true;
            var gs = GameState.Instance;
            if (gs != null)
            {
                gs.SetFlag("game_started");
                gs.SetFlag("act1_complete");
                gs.SetFlag("at_carnival_row");
                gs.SetFlag("visited_mira_apartment"); // suppress apt dialogue
            }
            // Find SceneDirector and trigger room change
            var sd = FindDirector();
            if (sd != null)
            {
                sd.Call("DeferredFadeToRoom", (int)RoomScene.RoomId.CarnivalRow);
            }
        }

        if (_frame == 180) // 3 seconds total
        {
            var img = Root.GetTexture().GetImage();
            img.SavePng("/tmp/carnival_row_art.png");
            GD.Print("CarnivalRow screenshot saved");
            Quit();
        }
        return false;
    }

    private Node? FindDirector()
    {
        var scene = Root.GetChild(0);
        if (scene == null) return null;
        foreach (var c in scene.GetChildren())
            if (c is SceneDirector sd) return sd;
        return null;
    }
}
