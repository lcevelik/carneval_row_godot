using Godot;
using System.Collections.Generic;
using System.Linq;

/// Autoload singleton — traverses the story dialogue graph and emits display signals.
public partial class DialogueEngine : Node
{
    [Signal] public delegate void NodeChangedEventHandler(string nodeId, string speaker, string text, string portrait);
    [Signal] public delegate void ChoicesAvailableEventHandler();   // UI fetches texts via GetCurrentChoiceTexts()
    [Signal] public delegate void DialogueEndedEventHandler();
    [Signal] public delegate void SceneChangeRequestedEventHandler(string locationKey);

    private Dictionary<string, DialogueNode> _nodes = null!;
    private DialogueNode? _current;
    private bool _waitingForChoice;

    public static DialogueEngine Instance { get; private set; } = null!;
    public bool IsActive => _current != null;

    public override void _Ready()
    {
        Instance = this;
        _nodes = StoryContent.BuildData();
    }

    public void StartDialogue(string nodeId)
    {
        _waitingForChoice = false;
        ShowNode(nodeId);
    }

    public void Advance()
    {
        if (_current == null || _waitingForChoice) return;

        if (!string.IsNullOrEmpty(_current.SceneChange))
        {
            var scene = _current.SceneChange;
            _current = null;
            EmitSignal(SignalName.SceneChangeRequested, scene);
            return;
        }

        if (!string.IsNullOrEmpty(_current.AutoNext))
            ShowNode(_current.AutoNext);
        else
            EndDialogue();
    }

    public void SelectChoice(int index)
    {
        if (_current == null || !_waitingForChoice) return;
        var choices = GetAvailableChoices();
        if (index < 0 || index >= choices.Count) return;

        var choice = choices[index];
        foreach (var f in choice.SetFlags) GameState.Instance.SetFlag(f);
        if (!string.IsNullOrEmpty(choice.JournalEntry))
            GameState.Instance.AddJournalEntry(choice.JournalEntryTitle ?? "Note", choice.JournalEntry);

        _waitingForChoice = false;

        // Skill check resolution
        string nextId = choice.NextId;
        if (!string.IsNullOrEmpty(choice.RequireSkill))
        {
            bool hasSkill = GameState.Instance.Stats.HasSkill(choice.RequireSkill);
            bool passed   = true;
            if (!hasSkill && !string.IsNullOrEmpty(choice.FailNextId))
            {
                // Untrained: 60% fail chance
                if (GD.Randf() < 0.60f) { nextId = choice.FailNextId; passed = false; }
            }
            if (passed) GameState.Instance.SetFlag("skill_check_passed");
        }

        ShowNode(nextId);
    }

    private void ShowNode(string nodeId)
    {
        if (!_nodes.TryGetValue(nodeId, out var node))
        {
            GD.PushWarning($"DialogueEngine: unknown node '{nodeId}'");
            EndDialogue();
            return;
        }

        if (!string.IsNullOrEmpty(node.RequireFlag) && !GameState.Instance.HasFlag(node.RequireFlag))
        {
            ShowNode(node.FallbackId ?? "");
            return;
        }
        if (!string.IsNullOrEmpty(node.RequireNotFlag) && GameState.Instance.HasFlag(node.RequireNotFlag))
        {
            ShowNode(node.FallbackId ?? "");
            return;
        }

        _current = node;
        foreach (var f in node.SetFlags) GameState.Instance.SetFlag(f);
        if (!string.IsNullOrEmpty(node.JournalEntry))
            GameState.Instance.AddJournalEntry(node.JournalEntryTitle ?? "Note", node.JournalEntry);

        EmitSignal(SignalName.NodeChanged, node.Id, node.Speaker, node.Text, node.Portrait);

        var choices = GetAvailableChoices();
        if (choices.Count > 0)
        {
            _waitingForChoice = true;
            EmitSignal(SignalName.ChoicesAvailable);  // UI calls GetCurrentChoiceTexts() to get data
        }
    }

    /// Called by DialogueUI to fetch choice texts (includes skill-check hints).
    public string[] GetCurrentChoiceTexts()
    {
        if (!_waitingForChoice) return System.Array.Empty<string>();
        return GetAvailableChoices().Select(c =>
        {
            if (string.IsNullOrEmpty(c.RequireSkill)) return c.Text;
            bool has = GameState.Instance.Stats.HasSkill(c.RequireSkill);
            string diff = c.SkillCheckDifficulty.Length > 0 ? c.SkillCheckDifficulty : "Trained";
            string hint = has
                ? $" [✓ {c.RequireSkill}]"
                : $" [? {c.RequireSkill} — {diff}]";
            return c.Text + hint;
        }).ToArray();
    }

    private List<DialogueChoice> GetAvailableChoices()
    {
        if (_current == null) return new();
        return _current.Choices.Where(c =>
        {
            if (!string.IsNullOrEmpty(c.RequireFlag) && !GameState.Instance.HasFlag(c.RequireFlag)) return false;
            if (!string.IsNullOrEmpty(c.RequireNotFlag) && GameState.Instance.HasFlag(c.RequireNotFlag)) return false;
            return true;
        }).ToList();
    }

    private void EndDialogue()
    {
        _current = null;
        _waitingForChoice = false;
        EmitSignal(SignalName.DialogueEnded);
    }
}

public class DialogueNode
{
    public string Id { get; set; } = "";
    public string Speaker { get; set; } = "";
    public string Text { get; set; } = "";
    public string Portrait { get; set; } = "narrator";
    public string AutoNext { get; set; } = "";
    public string SceneChange { get; set; } = "";
    public string RequireFlag { get; set; } = "";
    public string RequireNotFlag { get; set; } = "";
    public string FallbackId { get; set; } = "";
    public string JournalEntry { get; set; } = "";
    public string JournalEntryTitle { get; set; } = "";
    public string[] SetFlags { get; set; } = System.Array.Empty<string>();
    public List<DialogueChoice> Choices { get; set; } = new();
}

public class DialogueChoice
{
    public string Text { get; set; } = "";
    public string NextId { get; set; } = "";
    public string RequireFlag { get; set; } = "";
    public string RequireNotFlag { get; set; } = "";
    public string JournalEntry { get; set; } = "";
    public string JournalEntryTitle { get; set; } = "";
    public string[] SetFlags { get; set; } = System.Array.Empty<string>();

    // Skill check fields (optional)
    public string RequireSkill          { get; set; } = ""; // e.g. "Persuasion"
    public string SkillCheckDifficulty  { get; set; } = ""; // e.g. "Trained" | "Expert"
    public string FailNextId            { get; set; } = ""; // node if skill check fails
}
