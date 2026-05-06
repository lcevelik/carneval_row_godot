using Godot;

/// Journal overlay — displays accumulated journal entries.
public partial class JournalUI : Node
{
    private VBoxContainer _entryList = null!;

    public override void _Ready()
    {
        _entryList = GetNode<VBoxContainer>("JournalScroll/JournalEntries");
        GameState.Instance.JournalAdded += OnJournalAdded;
        RefreshEntries();
    }

    public void RefreshEntries()
    {
        foreach (Node child in _entryList.GetChildren())
            child.QueueFree();

        var journal = GameState.Instance.GetJournal();
        if (journal.Count == 0)
        {
            var empty = new Label();
            empty.Text = "Nothing yet. The page is blank.";
            empty.AddThemeColorOverride("font_color", new Color(0.55f, 0.50f, 0.60f));
            _entryList.AddChild(empty);
            return;
        }

        foreach (var (title, body) in journal)
        {
            var titleLabel = new Label();
            titleLabel.Text = $"— {title} —";
            titleLabel.AddThemeColorOverride("font_color", new Color(0.85f, 0.75f, 0.55f));

            var bodyLabel = new Label();
            bodyLabel.Text = body;
            bodyLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            bodyLabel.CustomMinimumSize = new Vector2(900, 0);
            bodyLabel.AddThemeColorOverride("font_color", new Color(0.80f, 0.76f, 0.72f));

            var spacer = new Control();
            spacer.CustomMinimumSize = new Vector2(0, 12);

            _entryList.AddChild(titleLabel);
            _entryList.AddChild(bodyLabel);
            _entryList.AddChild(spacer);
        }
    }

    private void OnJournalAdded(string body, string title)
    {
        // Refresh happens on open; no live update needed
    }
}
