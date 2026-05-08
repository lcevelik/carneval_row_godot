# Carnival Row — RPG Expansion Plan

## PDF Source: Carnival Row Role-Playing Guide (Cypher System)
Key material absorbed: 6 races, Cypher stat pools, canonical NPCs (Philo, Vignette, Aofie, Mabel, etc.),
locations (Apothecary, Tetterby Hotel, Finistere Crossing, Precinct 6, Black Ravens HQ), Cypher System
mechanics adapted for top-down action RPG.

---

## Architecture (expanded)
```
main.tscn [SceneDirector]
├── World (Node2D)
│   ├── Room [RoomScene]
│   ├── NPCs [NpcCharacter nodes]
│   ├── Enemies [EnemyCharacter nodes]  ← NEW
│   └── Player [PlayerCharacter]
├── GameUI (CanvasLayer 10) [DialogueUI]
├── JournalLayer (CanvasLayer 20) [JournalUI]
├── StatsHUD (CanvasLayer 11)            ← NEW  health/speed/intellect bars
├── MainMenuLayer (CanvasLayer 200)      ← NEW  title screen
└── CharCreateLayer (CanvasLayer 190)    ← NEW  character selection
```

## Stat System (Cypher-inspired)
| Pool     | Meaning                        | Combat role         |
|----------|-------------------------------|---------------------|
| Might    | health / brawn / endurance    | takes damage here   |
| Speed    | agility / reflexes / stealth  | attack modifier     |
| Intellect| mind / persuasion / lore      | dialogue checks     |

### Races (PDF Ch. 1)
| Race   | Bonus                                  | Special               |
|--------|----------------------------------------|-----------------------|
| Human  | +2 Intellect                          | Adaptable (any skill) |
| Faerie | +3 Speed                              | Flight (faster move)  |
| Trow   | +4 Might                              | Strong (+1 dmg)       |
| Faun   | +2 Might +1 Speed                     | Resilient (+1 armor)  |
| Kobold | +3 Speed                              | Small (evasive)       |

### Archetypes (base pools before race bonus)
| Archetype | Might | Speed | Intellect | Skills               |
|-----------|-------|-------|-----------|----------------------|
| Inspector | 12    | 10    | 16        | Persuasion, Detection|
| Smuggler  | 10    | 16    | 10        | Stealth, Blade       |
| Soldier   | 18    | 12    | 8         | Combat, Endurance    |
| Mima      | 12    | 8     | 18        | Healing, Lore        |
| Constable | 14    | 12    | 12        | Law, Combat          |

---

## Completed (prior work) ✓
- [x] CharacterSprite.cs — Human/Pix/Trow with 4-dir walk animation
- [x] PlayerCharacter.cs — WASD movement, Camera2D, E-key NPC interact
- [x] NpcCharacter.cs — Area2D proximity, "[E] Talk" prompt, "!" indicator
- [x] RoomScene.cs — 5 rooms procedural tile system
- [x] SceneDirector.cs — room management, NPC placement, dialogue lock/unlock
- [x] DialogueEngine.cs — full branching dialogue graph
- [x] StoryContent.cs — full 3-act story (Mira/Cartographer's Daughter)
- [x] Save/load system — user://save.json
- [x] Animated tiles, room decorations, minimap
- [x] Art style overhaul — reddish brick, gas lamp halos, Pix wing shimmer
- [x] Rain weather overlay — RainUI.cs outdoor rooms
- [x] NPC "!" proximity indicator
- [x] Movement unlock fix — entry dialogues now end, player walks to NPC

---

## Phase 1 — RPG Foundation (execute now)

### TASK 1: PlayerStats + GameState ✓ DONE
**File:** `scripts/PlayerStats.cs` (new) + `scripts/GameState.cs` (update)
- `PlayerStats`: race, archetype, mightMax/current, speedMax/current, intellectMax/current, skills[], level, xp
- Methods: TakeDamage(int), Heal(int), SpendSpeed(int), RestoreAll(), HasSkill(string), AddXP(int)
- GameState gains `PlayerStats Stats` property; Save/Load updated to include stats
- **Verify:** `dotnet build` passes

### TASK 2: Main Menu (CanvasLayer 200) ✓ DONE
**File:** `scripts/MainMenuScene.cs` (new)
- Atmospheric background drawn procedurally (dark rooftops, gas lamp glow, rain suggestion)
- "CARNIVAL ROW" title text (large, amber)
- Buttons: NEW GAME / CONTINUE (greyed if no save) / QUIT
- Signals: `NewGameRequested`, `ContinueRequested`
- SceneDirector creates it at layer 200 in `_Ready()`, subscribes to signals
- NEW GAME → show CharCreateLayer → hide MainMenuLayer
- CONTINUE → hide MainMenuLayer → load save → start game
- **Verify:** Build passes; menu appears on launch; buttons functional

### TASK 3: Character Creation (CanvasLayer 190) ✓ DONE
**File:** `scripts/CharacterCreateScene.cs` (new)
- Left panel: Race selection (5 cards: Human / Faerie / Trow / Faun / Kobold)
  - Each card: race name, lore blurb (2 lines from PDF), stat bonus, CharacterSprite preview
- Right panel: Archetype selection (5 cards: Inspector / Smuggler / Soldier / Mima / Constable)
  - Each card: archetype name, description, Might/Speed/Intellect values, starting skills
- Bottom: combined stat preview + "BEGIN YOUR STORY" button
- On confirm: sets `GameState.Instance.Stats`, emits `CharacterConfirmed`
- SceneDirector listens: hides CharCreate, starts new game
- **Verify:** All 5 races + 5 archetypes selectable; stats preview updates correctly; game starts

### TASK 4: Stats HUD (CanvasLayer 11) ✓ DONE
**File:** `scripts/StatsHUD.cs` (new)
- Three horizontal bars (red=Might, green=Speed, blue=Intellect) top-left
- Bar labels: M / S / I with current/max numbers
- Character race+archetype shown as small text
- Updates on any stat change (poll in _Process or signal-driven)
- SceneDirector creates it; hidden during MainMenu/CharCreate
- **Verify:** Bars visible in-game; update when stats change

---

## Phase 2 — Combat System

### TASK 5: Enemy Characters ✓ DONE
**File:** `scripts/EnemyCharacter.cs` (new)
- Extends CharacterBody2D (same as player)
- `EnemyType`: Chopper (human thug), BlackRaven, Constable, PactAgent
- Stats: health, damage, speed, detection radius, attack radius
- States: Patrol → Detect → Chase → Attack
- Patrol: oscillates between two points (patrolLeft, patrolRight)
- Detect: player enters detection circle → switches to Chase
- Chase: moves toward player at chase speed
- Attack: if adjacent → swing animation + deal damage to player Might
- Visual: CharacterSprite with enemy colors; red health bar above
- Placed by SceneDirector in rooms with conflict
- **Verify:** Enemies patrol; detect and chase player; deal damage visible in HUD

### TASK 6: Combat Manager ✓ DONE
**File:** `scripts/CombatManager.cs` (new singleton, autoload)
- Player attacks: Left-click on enemy OR press Q near enemy → deal Speed-scaled damage
- Enemy attacks: collision/timer → deal type-scaled damage to player Might
- Hit flash: enemy flashes white briefly; player flashes red
- Death: enemy QueueFree + drop XP; player → incapacitated → fade to black + respawn at room entry
- XP → level up → all pools +2, shown as "Level Up!" flash
- **Verify:** Player can kill enemy; enemy kills player triggers respawn

---

## Phase 3 — New World Content (PDF locations + NPCs)

### TASK 7: Three New Rooms ✓ DONE
**File:** `scripts/RoomScene.cs` (extend)
- `RoomId.Apothecary` — Aofie Tsigani's shop: potion bottles, herbs, candlelight
- `RoomId.TetterbyHotel` — Madame Moira's establishment: red velvet, chandelier, stage
- `RoomId.FinistereCrossing` — Wealthy human district: marble pillars, park, carriages
- `RoomId.Precinct6` — Constabulary: iron bars, booking desk, constable offices
- Add tile maps + exits in SceneDirector RoomExits/RoomNpcs
- Add audio in AudioManager (different themes per room)
- **Verify:** All 4 new rooms render and are accessible

### TASK 8: Canonical NPCs from PDF ✓ DONE
**File:** `scripts/SceneDirector.cs` (add NPC defs) + `scripts/StoryContent.cs` (new dialogue)
New NPCs placed in rooms:
- **Philo Philostrate** (Inspector) — CarnivalRow, dialogue: investigates Pact murders
- **Aofie Tsigani** (Haruspex) — Apothecary, sells cyphers/potions, reads fortune
- **Mabel Sulleypond** (Faun nanny/spy) — BlackRow, runs fae info network
- **Officer Bottom** (Corrupt constable) — Precinct6, can be bribed or confronted
- **Tourmaline Larou** (Poet) — TetterbyHotel, provides safe house intel
- **Moonshadow Foxglove** (Black Ravens) — Underneath, offers alliance or conflict
New story beats: 8-10 new dialogue nodes using PDF character personalities
- **Verify:** NPCs appear in correct rooms; dialogue plays; choices have consequences

### TASK 9: Skill Checks in Dialogue ✓ DONE
**File:** `scripts/DialogueEngine.cs` + `scripts/StoryContent.cs` + `scripts/DialogueUI.cs`
- `DialogueChoice` gains `RequireSkill` and `SkillCheckDifficulty` fields
- DialogueUI renders: "(Requires: Persuasion — Trained)" hint on affected choices
- If player has skill → auto-success; if not → 60% fail chance (shown as roll)
- Success/fail lead to different next nodes
- Several existing choices upgraded to skill checks
- **Verify:** Skill check choices visible; trained player succeeds; untrained sometimes fails

### TASK 10: Item / Cypher System ✓ DONE
**File:** `scripts/ItemSystem.cs` (new) + `scripts/GameState.cs` (update)
- `CypherItem` type: Name, Description, Effect (heal Might/Speed/Intellect, temp skill)
- Items: Restorative Draught (+8 Might), Pix Dust (+6 Speed), Haruspex Charm (temp Persuasion)
- Aofie sells 3 cyphers (cost: story flag or XP)
- Player inventory: up to 3 cyphers at once
- Use item: hotkey I → inventory panel → click to use
- **Verify:** Items purchasable; appear in inventory; apply effects; consumed on use

---

## Phase 4 — Protagonist Choice (PDF-inspired)

### TASK 11: Character-Specific Story Intros ✓ DONE
**File:** `scripts/StoryContent.cs` (major additions)
Based on CharacterData, different opening story:
- Inspector/Human → Philo's investigation path (starts at Constabulary, murder case)
- Smuggler/Faerie → Vignette's escape path (starts at docks, refugees to save)
- Mira (Human/any) → original Cartographer's Daughter story
- All paths converge at CarnivalRow Act 2 via different routes
New node chains: `inspector_opening`, `smuggler_opening`, etc.
- **Verify:** Three distinct opening sequences play based on character choice

---

## Post-session polish (2026-05-07) ✓ DONE
- [x] Room enemy clearing: CombatManager emits RoomCleared → SceneDirector sets room defeat flags
- [x] Pause menu (Esc): CanvasLayer 180, ProcessMode=Always, dim overlay, RESUME + SAVE&QUIT buttons
- [x] Combat feedback: floating damage numbers, white hit-flash rect, tween death fade, HP shown in bar
- [x] Enemy health bar: 6px, color-shifts red→orange→yellow, HP/Max numbers inside
- [x] Attack prompt on player: ⚔ [Q/Space] shows when enemy within 90px
- [x] Room clearing grants faction rep via FlagMap (community/constabulary adjustments per room)
- [x] Moonshadow alliance: defeat dock ravens + contact her → moonshadow_allied (+30 Ravens rep)
- [x] Inspector investigation convergence: Bottom's intel → Philo connects to Underneath threat
- [x] Post-combat NPC dialogue: Torin (Row+Docks), Verity (BlackRow) react to cleared rooms
- [x] Archetype navigation fix: Inspector/Smuggler/Faerie/Soldier set act1_complete + visited_Apartment
- [x] Inspector path objectives: explicit "go to Tetterby Hotel" guidance at path endings
- [x] Controls hint in StatsHUD: "E Talk · Q Atk · I Items · Esc Pause"
- [x] Game ending fix: game_complete now reloads scene → main menu (not fade to apartment)

## Possible Future Items
- [ ] Gemini image generation — gen_assets.py ready; retry when quota resets
- [x] Sound effects for combat hits, item use, level up ✓ DONE
  - AudioManager.PlaySfx(SfxType): Hit, PlayerHit, LevelUp, ItemUse
  - Pre-baked AudioStreamWav data synthesized in _Ready() (no files)
  - Wired: CombatManager (attack/hit/level-up), ItemSystem (use)
- [x] Inventory visual (drawn item icons using _Draw) ✓ DONE
  - Panel: 420px wide, dynamic height, gold double-border + header
  - Per-item 52×52 icon cell: Restorative Draught (red potion bottle with liquid fill + cork),
    Pix Dust (iridescent orb with 8 sparkle rays + floating motes),
    Haruspex Charm (medallion with arcane eye: iris/pupil/runes),
    Coal Smoke Bomb (iron sphere with fuse, ember tip, smoke wisps)
  - Effect tag row (red/green/blue/gold per stat type)
  - Hover highlight + "← USE" hint; click-to-use added alongside keyboard 1/2/3
- [x] More enemy types from PDF: Vampire, Werewolf/Marrok, Dream Sallow ✓ DONE
  - Vampire (ashen, fast, leeches 2hp/hit, 35XP) — spawns in Underneath
  - Marrok (Trow-frame, high HP, periodic charge burst, 50XP) — spawns in BlackRow
  - DreamSallow (Pix-frame, drains Intellect not Might, spectral aura, 30XP) — spawns in FinistereCrossing
- [x] Faction reputation system (Constabulary / Black Ravens / Community) ✓ DONE
  - FactionSystem.cs autoload, FlagMap reacts to story flags, tier colors
  - StatsHUD shows C/R/F colored dots; save/load via SceneDirector
- [x] Achievement system via GameState flags ✓ DONE
  - AchievementSystem.cs autoload singleton, 14 achievements, popup notification (amber border, top-right)
  - Tracks: first_steps, full_tour, inspector/contraband paths, first_blood, vampire_slayer, veteran (10 kills)
  - Tracks: well_supplied (item used), silver_tongue (skill check), rising_power (lv5), storyteller (ending)
  - Tracks: full_house (met all 6 NPCs), pillar (faction rep≥8), pack_rat (3 cyphers)
  - Kill counter in GameState.KillCount; flags: first_enemy_killed, vampire_killed, kills_10
  - NPC "talked" flags on intro nodes: philo_talked, aofie_talked, mabel_talked, tourmaline_talked, bottom_talked, foxglove_talked
  - Skill check passes set skill_check_passed; item use sets item_used
  - Popup: 3.8s display, 0.8s fade-out, queued for back-to-back unlocks

## Session polish (2026-05-07, continued session)

- [x] Aofie shop expansion ✓ DONE
  - aofie_pixdust: Pix Dust item (RequireFlag: trusts_verity, RequireNotFlag: aofie_pixdust_given)
  - aofie_charm: Haruspex Charm item (RequireFlag: philo_murders_discussed, RequireNotFlag: aofie_charm_given)
  - SceneDirector item grants: aofie_pixdust_granted / aofie_charm_granted one-shot guard pattern
- [x] Smuggler convergence arc ✓ DONE
  - smuggler_elder_name: Sireen gives Senna's Pact disc → sets pact_symbol_seen + smuggler_intel_given
  - smuggler_pact_recognition: identifies Haruspex symbol from murder reports → new investigation objective
- [x] Faerie convergence arc ✓ DONE
  - faerie_verity_meeting: Verity recognizes disc from Orin's room → sets pact_symbol_seen
  - faerie_verity_crane: Verity places Pact courier at Crane's private entrance → crane_investigated
  - faerie_crane_revelation: player resolves to find proof → new investigation objective
- [x] Archetype-specific closing monologues ✓ DONE
  - Chain dispatch via RequireFlag+FallbackId: smuggler → faerie → soldier → Mira default
  - Each path has 2-node closing that reflects that character's arc and themes
  - All converge on shared credits node
- [x] Skill checks wired into three key dialogue moments ✓ DONE
  - Bottom (Law, Trained): success = free dossier + bottom_gave_intel; fail = Law Society redirect
  - Philo (Detection, Trained): success = spotted hidden dossier → full crane intel path; fail = polite chat
  - Krill (Persuasion, Trained): success = unofficial alliance (krill_unofficial); fail = standard refusal
  - silver_tongue achievement now actually earnable
- [x] Faction hooks for new story flags ✓ DONE
  - smuggler_intel_given → +5 BlackRavens +5 Community
  - faerie_pact_seen → +8 Community; crane_investigated → +5 Constabulary
- Total dialogue nodes: 183 (up from 168 at session start)

## Session polish (2026-05-07, session 3)

- [x] ComfyUI portrait generation — player_mima.png generated; all archetypes now have portraits ✓ DONE
  - gen_assets_comfy.py updated with all 7 player portraits + npc_moonshadow definitions
  - DialogueUI: constable + mima added to PortraitAsset + Portraits dicts
  - Archetype substitution fixed: mima archetype now gets player_mima portrait
- [x] Tourmaline safehouse quest chain ✓ DONE
  - tourmaline_check2/check chain: quest_done, safehouse_known, else intro
  - Quest: coded witness testimonies hidden as poetry, Crane's people came looking
  - 3 choices: journalist (+12 Community), Underneath archive (+8 C/R), burn (+5 Community)
  - tourmaline_loop_closed: return to Tourmaline after Verity receives testimony
  - verity_testimony_delivery: full delivery scene with Verity receipt
  - Moonshadow, Tourmaline holding_up + music_good ambient post-quest dialogue
- [x] Moonshadow skill checks + dock route ✓ DONE
  - Combat check (Trained): veteran bonding over Tirnanoc front
  - moonshadow_veteran_bond: Tirnanoc recognition, Anoun retreat
  - moonshadow_dock_cleared: flag-gated "you solved our internal problem" path
  - moonshadow_war_bond → +15 BlackRavens; verity_testimony_received → +5 each
- [x] 2 new achievements (19 total) ✓ DONE
  - archivist "The Record Keeper": Tourmaline testimonies preserved (any outcome)
  - all_archetypes "Every Path Walked": all 5 archetype openings encountered
- Total dialogue nodes: 215 (up from 200 at session start)

## Session polish (2026-05-07, session 4)

- [x] Brannagh journalist NPC at Finistere Crossing ✓ DONE
  - Appears when tourmaline_testimony_sent; accepts delivery of coded testimonies
  - FallbackId chain: brannagh_check (post-run) → brannagh_pre_delivery (delivery) → brannagh_idle
  - brannagh_receives/brannagh_aftermath close the journalist arc; press_contact_made flag set
  - brannagh_idle: ambient journalist scene for players who visit without the quest
- [x] Inspector archetype closing monologue ✓ DONE
  - final_monologue_check_inspector inserted into FallbackId chain (after mima, before Mira)
  - 2-node closing: case closed → trust-earning reflection on investigation vs. institution
  - Inspector no longer gets the Cartographer's Daughter (Mira) speech
- [x] Constable closing monologue portrait fix ✓ DONE
  - final_monologue_check_constable and constable_2 now use portrait "constable" not "inspector"
- [x] World map navigator UI ✓ DONE
  - WorldMapUI.cs: bottom-right CanvasLayer 12 panel, 148×148px
  - 9 rooms shown as labeled boxes; connection lines between rooms
  - Visited rooms lit amber, current room highlighted gold with dot, unknowns dimmed
  - Reads at_* visit flags from GameState + CurrentRoom from SceneDirector.Instance
  - SceneDirector.Instance (public static) + CurrentRoom (public property) added
- Total dialogue nodes: 227 (Brannagh arc: 12 new nodes)

## Session polish (2026-05-08, session 5)

- [x] Coal Smoke Bomb — tactical combat use ✓ DONE
  - EnemyCharacter: Stunned state (stops AI, revolving smoke-swirl + "zz" indicator, fades out)
  - CombatManager.UseSmokeBomb(radius=160, duration): stuns all enemies in range of player
  - ItemSystem: EffectType "smoke", UseItem handles smoke case, EffectTag shows grey stun label
  - StoryContent: aofie_smokebomb node added to Aofie's shop (RequireFlag=at_black_row)
  - SceneDirector: aofie_smokebomb_granted one-shot item delivery (same as pixdust/charm)
  - Still obtainable via bottom_bribed path (already granted CoalSmokeBomb there)
- Total dialogue nodes: 228 (aofie_smokebomb node)

## Session polish (2026-05-08, session 6)

- [x] Faction ending variations ✓ DONE
  - FactionSystem.UpdateDominantFlags(): called on every ChangeReputation() + Restore()
  - Community wins ties; requires rep >= 20 to be considered dominant
  - Sets exactly one of: faction_constabulary_dominant / faction_ravens_dominant / faction_community_dominant
  - StoryContent: all 7 closing-monologue _2 nodes redirected from credits to faction_epilogue
  - 4-way FallbackId chain: constabulary → ravens → community → balanced → credits
  - Each ending is 2 nodes; balanced fires when no faction is dominant enough
- [x] Godot 4.6 compatibility upgrade ✓ DONE
  - CarnivalRowVN.csproj: Godot.NET.Sdk 4.3.0 → 4.6.2
  - project.godot config/features: "4.3" → "4.6"
  - All C# API calls unchanged; build clean with 0 warnings

## Possible future work
- Room background variety — currently 9 generated images, could vary per mood/time
- Day/night cycle affecting NPC availability or room tone
- New quest: Philo asks for help following the second murder (uses philo_knows_crane flag)
- Difficulty setting at character creation (affects enemy damage/HP)
- Second playthrough awareness — if game_complete flag exists, prologue acknowledges prior run
