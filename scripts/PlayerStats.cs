using System;
using System.Collections.Generic;

/// Cypher-inspired three-pool stat block for the player character.
public class PlayerStats
{
    // ── Identity ──────────────────────────────────────────────
    public string Race      = "Human";
    public string Archetype = "Inspector";

    // ── Pools ─────────────────────────────────────────────────
    public int MightMax      = 12;
    public int MightCurrent  = 12;
    public int SpeedMax      = 10;
    public int SpeedCurrent  = 10;
    public int IntellectMax     = 16;
    public int IntellectCurrent = 16;

    // ── Progression ───────────────────────────────────────────
    public List<string> Skills = new();
    public int Level = 1;
    public int XP    = 0;

    // ── Tables ────────────────────────────────────────────────
    private static readonly Dictionary<string, (int m, int s, int i)> RaceBonuses = new()
    {
        ["Human"]  = (0, 0, 2),
        ["Faerie"] = (0, 3, 0),
        ["Trow"]   = (4, 0, 0),
        ["Faun"]   = (2, 1, 0),
        ["Kobold"] = (0, 3, 0),
    };

    private static readonly Dictionary<string, (int m, int s, int i, string[] skills)> ArchetypeBase = new()
    {
        ["Inspector"] = (12, 10, 16, new[] { "Persuasion", "Detection" }),
        ["Smuggler"]  = (10, 16, 10, new[] { "Stealth", "Blade" }),
        ["Soldier"]   = (18, 12,  8, new[] { "Combat", "Endurance" }),
        ["Mima"]      = (12,  8, 18, new[] { "Healing", "Lore" }),
        ["Constable"] = (14, 12, 12, new[] { "Law", "Combat" }),
    };

    // ── Factory ───────────────────────────────────────────────
    public static PlayerStats Create(string race, string archetype)
    {
        var ps = new PlayerStats { Race = race, Archetype = archetype };

        var (rm, rs, ri) = RaceBonuses.GetValueOrDefault(race, (0, 0, 0));
        if (!ArchetypeBase.TryGetValue(archetype, out var ab))
            ab = (12, 10, 16, Array.Empty<string>());

        ps.MightMax      = ps.MightCurrent     = ab.m + rm;
        ps.SpeedMax      = ps.SpeedCurrent     = ab.s + rs;
        ps.IntellectMax  = ps.IntellectCurrent = ab.i + ri;
        ps.Skills        = new List<string>(ab.skills);
        return ps;
    }

    // ── Queries ───────────────────────────────────────────────
    public bool IsIncapacitated => MightCurrent <= 0;
    public bool HasSkill(string skill) => Skills.Contains(skill);

    // ── Mutations ─────────────────────────────────────────────
    public void TakeDamage(int amount)
        => MightCurrent = Math.Max(0, MightCurrent - amount);

    public void Heal(int amount)
        => MightCurrent = Math.Min(MightMax, MightCurrent + amount);

    public void SpendSpeed(int amount)
        => SpeedCurrent = Math.Max(0, SpeedCurrent - amount);

    public void RecoverSpeed(int amount)
        => SpeedCurrent = Math.Min(SpeedMax, SpeedCurrent + amount);

    public void RestoreAll()
    {
        MightCurrent     = MightMax;
        SpeedCurrent     = SpeedMax;
        IntellectCurrent = IntellectMax;
    }

    public void AddXP(int amount)
    {
        XP += amount;
        if (XP >= Level * 100)
        {
            Level++;
            MightMax     += 2; MightCurrent     = Math.Min(MightCurrent     + 2, MightMax);
            SpeedMax     += 2; SpeedCurrent     = Math.Min(SpeedCurrent     + 2, SpeedMax);
            IntellectMax += 2; IntellectCurrent = Math.Min(IntellectCurrent + 2, IntellectMax);
        }
    }
}
