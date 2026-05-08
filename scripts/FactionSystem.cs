using Godot;
using System.Collections.Generic;

/// Autoload singleton — tracks player reputation with The Burgue's three power factions.
/// Listens to GameState.FlagSet and updates rep automatically; no changes needed in StoryContent.
public partial class FactionSystem : Node
{
    public enum Faction { Constabulary = 0, BlackRavens = 1, Community = 2 }

    [Signal] public delegate void ReputationChangedEventHandler(int faction, int newValue);

    public static FactionSystem Instance { get; private set; } = null!;

    private readonly int[] _rep = new int[3]; // clamped -100..100

    // ── Flag → reputation deltas ──────────────────────────────
    // Keyed on the flag name set by StoryContent / SceneDirector.
    // Each entry is an array of (faction, delta) pairs.
    private static readonly Dictionary<string, (Faction f, int d)[]> FlagMap = new()
    {
        // Act 1 — Apartment choices
        ["map_shown"]              = new[] { (Faction.Constabulary, +10), (Faction.BlackRavens,  -5) },
        ["map_hidden"]             = new[] { (Faction.BlackRavens,  +10), (Faction.Constabulary,  -5) },

        // Carnival Row — Torin
        ["torin_helped"]           = new[] { (Faction.Community,   +15) },
        ["torin_ignored"]          = new[] { (Faction.Community,   -10) },

        // Carnival Row — Verity
        ["trusts_verity"]          = new[] { (Faction.Community,   +20), (Faction.BlackRavens, +10) },
        ["met_verity"]             = new[] { (Faction.Community,    +5) },

        // Docklands — node raid / crane
        ["node_raided"]            = new[] { (Faction.Community,   -20), (Faction.Constabulary, +10) },
        ["pursued_crane"]          = new[] { (Faction.Constabulary, +5), (Faction.BlackRavens, -10) },
        ["crane_escaped"]          = new[] { (Faction.BlackRavens,  +10), (Faction.Constabulary, -5) },
        ["confronted_crane"]       = new[] { (Faction.BlackRavens,  -10) },

        // Black Row — community choice
        ["community_informed"]     = new[] { (Faction.Community,   +20) },
        ["community_kept_secret"]  = new[] { (Faction.Constabulary,+10), (Faction.Community, -10) },

        // Black Row — Krill alliance
        ["krill_ally"]             = new[] { (Faction.Constabulary,+20) },

        // New rooms — canonical NPCs
        ["bottom_bribed"]          = new[] { (Faction.Constabulary,-10), (Faction.BlackRavens,  +5) },
        ["moonshadow_contacted"]   = new[] { (Faction.BlackRavens,  +20) },
        ["moonshadow_allied"]      = new[] { (Faction.BlackRavens,  +30) },
        ["tetterby_safehouse_known"] = new[] { (Faction.BlackRavens,+15) },
        ["aofie_gave_medicine"]    = new[] { (Faction.Community,   +10) },
        ["aofie_item_given"]       = new[] { (Faction.Community,    +5) },

        // Precinct interaction
        ["bottom_item_given"]      = new[] { (Faction.Constabulary, -5) },

        // Investigation — cross-path convergence
        ["philo_murders_discussed"]  = new[] { (Faction.Constabulary, +5) },
        ["philo_knows_crane"]        = new[] { (Faction.Constabulary, +10), (Faction.Community, +5) },
        ["mabel_testimony_given"]    = new[] { (Faction.Community, +10), (Faction.Constabulary, +5) },
        ["smuggler_intel_given"]     = new[] { (Faction.BlackRavens, +5), (Faction.Community, +5) },
        ["faerie_pact_seen"]         = new[] { (Faction.Community, +8) },
        ["crane_investigated"]       = new[] { (Faction.Constabulary, +5) },
        ["constable_took_file"]      = new[] { (Faction.Constabulary, -5), (Faction.Community, +10) },
        ["tourmaline_testimony_sent"]    = new[] { (Faction.Community, +12), (Faction.BlackRavens, +5) },
        ["tourmaline_testimony_hidden"]  = new[] { (Faction.Community, +8), (Faction.BlackRavens, +8) },
        ["tourmaline_testimony_burned"]  = new[] { (Faction.Community, +5) },
        ["moonshadow_war_bond"]          = new[] { (Faction.BlackRavens, +15) },
        ["verity_testimony_received"]    = new[] { (Faction.Community, +5), (Faction.BlackRavens, +5) },

        // Combat — room clearing
        ["market_thugs_defeated"]       = new[] { (Faction.Community,     +8) },
        ["dock_ravens_defeated"]        = new[] { (Faction.Community,     +8), (Faction.BlackRavens, -8) },
        ["vampire_beneath_defeated"]    = new[] { (Faction.Community,     +5) },
        ["marrok_blackrow_defeated"]    = new[] { (Faction.Community,     +8) },
        ["dreamsallow_finistere_defeated"] = new[] { (Faction.Constabulary, +5), (Faction.Community, +5) },
    };

    // ── Tier labels and colours ───────────────────────────────
    private static readonly (string label, Color color)[] Tiers =
    {
        ("Hostile",  new Color(0.85f, 0.18f, 0.12f)),
        ("Neutral",  new Color(0.60f, 0.55f, 0.35f)),
        ("Friendly", new Color(0.35f, 0.75f, 0.30f)),
        ("Trusted",  new Color(0.25f, 0.55f, 0.90f)),
    };

    // ── Faction display names ─────────────────────────────────
    public static readonly string[] FactionNames = { "Constabulary", "Ravens", "Community" };

    // ── Lifecycle ─────────────────────────────────────────────

    public override void _Ready()
    {
        Instance = this;
        GameState.Instance.FlagSet += OnFlagSet;
    }

    public override void _ExitTree()
    {
        GameState.Instance.FlagSet -= OnFlagSet;
    }

    // ── Event handler ─────────────────────────────────────────

    private void OnFlagSet(string flag)
    {
        if (!FlagMap.TryGetValue(flag, out var changes)) return;
        foreach (var (faction, delta) in changes)
            ChangeReputation(faction, delta);
    }

    // ── Public API ────────────────────────────────────────────

    public int GetReputation(Faction f) => _rep[(int)f];

    public void ChangeReputation(Faction f, int delta)
    {
        _rep[(int)f] = Mathf.Clamp(_rep[(int)f] + delta, -100, 100);
        EmitSignal(SignalName.ReputationChanged, (int)f, _rep[(int)f]);
        UpdateDominantFlags();
    }

    // Keep GameState faction-dominant flags in sync with current rep so
    // StoryContent can route the faction epilogue with RequireFlag.
    private void UpdateDominantFlags()
    {
        if (GameState.Instance == null) return;
        const int MinRep = 20; // must be at least Neutral-positive to lead

        int c = _rep[(int)Faction.Constabulary];
        int r = _rep[(int)Faction.BlackRavens];
        int m = _rep[(int)Faction.Community];

        // Community wins ties
        Faction? dominant = null;
        if (m >= MinRep && m >= c && m >= r)          dominant = Faction.Community;
        else if (r >= MinRep && r > c && r > m)       dominant = Faction.BlackRavens;
        else if (c >= MinRep && c > r && c > m)       dominant = Faction.Constabulary;

        GameState.Instance.ClearFlag("faction_constabulary_dominant");
        GameState.Instance.ClearFlag("faction_ravens_dominant");
        GameState.Instance.ClearFlag("faction_community_dominant");

        if (dominant == Faction.Constabulary)
            GameState.Instance.SetFlag("faction_constabulary_dominant");
        else if (dominant == Faction.BlackRavens)
            GameState.Instance.SetFlag("faction_ravens_dominant");
        else if (dominant == Faction.Community)
            GameState.Instance.SetFlag("faction_community_dominant");
    }

    public string GetTier(Faction f)
    {
        int r = _rep[(int)f];
        if (r >=  80) return "Trusted";
        if (r >=  40) return "Friendly";
        if (r >= -39) return "Neutral";
        return "Hostile";
    }

    public Color GetTierColor(Faction f)
    {
        return GetTier(f) switch
        {
            "Hostile"  => Tiers[0].color,
            "Friendly" => Tiers[2].color,
            "Trusted"  => Tiers[3].color,
            _          => Tiers[1].color,
        };
    }

    // Whether a specific faction is actively hostile to the player
    public bool IsHostile(Faction f) => _rep[(int)f] <= -40;

    // For save/load
    public int[] Snapshot() => (int[])_rep.Clone();

    public void Restore(int[] saved)
    {
        for (int i = 0; i < 3 && i < saved.Length; i++)
            _rep[i] = Mathf.Clamp(saved[i], -100, 100);
        UpdateDominantFlags();
    }
}
