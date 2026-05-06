using Godot;

/// Presentation capture script — auto-advances dialogue for proof bundle recording.
/// Run via: .capture/run_godot --write-movie screenshots/result/1/frame.png --fixed-fps 30 --quit-after 450 --script test/Presentation.cs
public partial class Presentation : SceneTree
{
    private double _elapsed;
    private double _advanceInterval = 2.5;
    private double _lastAdvance;
    private int _autoAdvanceCount;
    private Node? _mainScene;

    public override void _Initialize()
    {
        var scene = GD.Load<PackedScene>("res://scenes/main.tscn");
        _mainScene = scene.Instantiate();
        Root.AddChild(_mainScene);
        GD.Print("Presentation: scene loaded");
    }

    public override bool _Process(double delta)
    {
        _elapsed += delta;

        // Auto-advance dialogue at regular intervals
        if (_elapsed - _lastAdvance >= _advanceInterval)
        {
            _lastAdvance = _elapsed;
            _autoAdvanceCount++;

            // Find DialogueEngine and advance / select choice
            var dialogueEngine = FindAutoload("DialogueEngine");
            if (dialogueEngine != null)
            {
                var isWaiting = dialogueEngine.Get("_waitingForChoice").AsBool();
                if (isWaiting)
                    dialogueEngine.Call("SelectChoice", 0);  // always pick first choice
                else
                    dialogueEngine.Call("Advance");

                GD.Print($"Presentation: auto-advance #{_autoAdvanceCount} at {_elapsed:F1}s");
            }

            // Slow down mid-story to let scenes render fully
            _advanceInterval = _autoAdvanceCount < 5 ? 2.5 : 2.0;
        }

        return false; // keep running until --quit-after
    }

    private Node? FindAutoload(string name)
    {
        foreach (var child in Root.GetChildren())
        {
            if (child.Name == name)
                return child;
        }
        return null;
    }
}
