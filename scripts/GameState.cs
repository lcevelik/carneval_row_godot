using Godot;
using System.Collections.Generic;
using System.Linq;

/// Autoload singleton — stores all persistent story state: flags, journal entries, current location.
public partial class GameState : Node
{
    [Signal] public delegate void FlagSetEventHandler(string flag);
    [Signal] public delegate void JournalAddedEventHandler(string entry, string title);

    private HashSet<string> _flags = new();
    private List<(string Title, string Body)> _journal = new();

    public string CurrentLocation  { get; set; } = "mira_apartment";
    public string CurrentObjective { get; set; } = "";
    public PlayerStats Stats { get; set; } = new();
    public List<CypherItem> Inventory { get; set; } = new();
    public int KillCount { get; set; } = 0;

    public static GameState Instance { get; private set; } = null!;

    public override void _Ready()
    {
        Instance = this;
    }

    public void SetFlag(string flag)
    {
        // "obj:<text>" flags update the current objective display without being stored as story flags.
        if (flag.StartsWith("obj:"))
        {
            CurrentObjective = flag.Substring(4);
            return;
        }
        if (_flags.Add(flag))
            EmitSignal(SignalName.FlagSet, flag);
    }

    public bool HasFlag(string flag) => _flags.Contains(flag);

    public void ClearFlag(string flag) => _flags.Remove(flag);

    public void AddJournalEntry(string title, string body)
    {
        _journal.Add((title, body));
        EmitSignal(SignalName.JournalAdded, body, title);
    }

    public IReadOnlyList<(string Title, string Body)> GetJournal() => _journal;
    public IEnumerable<string> GetAllFlags() => _flags;

    public void Reset()
    {
        _flags.Clear();
        _journal.Clear();
        CurrentLocation  = "mira_apartment";
        CurrentObjective = "";
        Stats = new();
        Inventory.Clear();
        KillCount = 0;
    }

    public bool TryAddItem(CypherItem item)
    {
        if (Inventory.Count >= InventoryUI.MaxItems) return false;
        Inventory.Add(CypherItem.Clone(item));
        return true;
    }
}
