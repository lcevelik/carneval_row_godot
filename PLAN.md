# Carnival Row — Top-Down RPG (Current State)

## Completed ✓
- [x] CharacterSprite.cs — Human/Pix/Trow with 4-dir walk animation
- [x] PlayerCharacter.cs — WASD movement, Camera2D, E-key NPC interact
- [x] NpcCharacter.cs — Area2D proximity, "[E] Talk" prompt, dialogue signal
- [x] RoomScene.cs — 5 rooms (Apartment/CarnivalRow/Docklands/BlackRow/Underneath) with tile collision
- [x] SceneDirector.cs — room management, NPC placement, dialogue lock/unlock, scene key mapping fixed
- [x] BuildMain.cs — top-down scene structure with World/Room/NPCs/Player
- [x] Scene key mapping fixed: "carnival_row"→CarnivalRow, "docklands"→Docklands, etc.
- [x] Entry dialogue IDs fixed: market_arrive, dock_arrive, blackrow_arrive, underneath_enter
- [x] NPC RequireFlags fixed: game_started, at_carnival_row, at_docklands, at_black_row, at_underneath
- [x] Duplicate node ID bug fixed (epilogue_krill_arrives)
- [x] Choice buttons working (_UnhandledInput + 1-4 keyboard)

## Architecture
```
Main (Node2D) [SceneDirector]
├── World (Node2D)
│   ├── Room (Node2D) [RoomScene]      ← 32px tiles, procedural
│   ├── NPCs (Node2D)                   ← NpcCharacter nodes, flag-gated
│   └── Player (CharacterBody2D) [PlayerCharacter]
├── GameUI (CanvasLayer 10) [DialogueUI]
└── JournalLayer (CanvasLayer 20) [JournalUI]
```

## Controls
- WASD / Arrow keys — move Mira
- E or F — talk to nearby NPC
- SPACE / Click — advance dialogue
- 1/2/3/4 or A/B/C/D — choose dialogue options
- J — journal, ESC — close

## Story Flow (per room)
| Room | Entry dialogue | NPCs |
|------|---------------|------|
| Apartment | "intro" (auto, once) | Krill (RequireFlag: game_started) |
| CarnivalRow | "market_arrive" (auto, once) | Torin (at_carnival_row), Verity (met_verity), ambient crowd |
| Docklands | "dock_arrive" (auto, once) | Torin (at_docklands), ambient workers |
| BlackRow | "blackrow_arrive" (auto, once) | Verity (at_black_row), Krill (krill_ally) |
| Underneath | "underneath_enter" (auto, once) | Verity (at_underneath), Crane (at_underneath) |

## Possible Next Improvements
- [x] NPC wandering — ambient NPCs drift in 80px radius around spawn; timer-based dir changes, face direction of travel, pause during dialogue
- [x] Story flow wired — EntryDialogue added for all 5 rooms; auto-entry narrations play on first visit; game_complete → reset + restart from Apartment
- [x] Animated tiles — H (hearth) and O (brazier) flames flicker per-brazier using independent sin phases; ~ (water) ripple lines shift and pulse; only active in rooms with animated tiles
- [x] Save/load system — auto-save to user://save.json (System.Text.Json) after each room fade and dialogue end; auto-load on startup; save deleted on game_complete + reset
- [x] New Game button + save indicator — red "NEW GAME" button (two-click confirm) in journal panel; green "✓ saved" fades in/out after each auto-save
- [x] Exit zone objects — ExitZone.cs: animated archway portal, Area2D detect, flag-gated per room
- [x] Fade transition between rooms — black ColorRect on CanvasLayer 99, 0.25s out / 0.4s in via Tween
- [x] Player walk animation direction sprites — front/back/side profiles per race, arm swing, leg alternation
- [x] Background music / ambient sfx per room — AudioManager.cs: procedural synth (AudioStreamGenerator), 5-oscillator + pink noise per room, 1.5 s cross-fade on room change
- [x] Room decoration pass — 7 new tiles (H hearth, O brazier, M map board, X chest, A anchor, G railing, r rug, v rubble, q dock edge); all 5 rooms redesigned with story-relevant props; row widths validated to pixel-perfect 24/26/28
- [x] Minimap or location indicator — MiniMapUI.cs: live top-right overlay, 3px tiles, blinking player dot, gold exit markers, cyan/grey NPC dots, room label
- [x] Art style overhaul — dark blue-gray palette (reference-accurate); 3-pass rendering (floor base+cobblestone, light halos, props); large amber gas-lamp glow pools; brick mortar wall texture; iridescent animated Pix wings (WingShimmer cycling cyan→violet→magenta); AtmosphereUI.cs coal-smoke fog wisps + vignette on CanvasLayer 5
- [x] Rain weather overlay — RainUI.cs on CanvasLayer 6: 220 angled drop structs + 24 puddle splashes; Active/Intensity props; enabled for CarnivalRow and Docklands rooms
- [x] NPC "!" proximity indicator — bobbing amber diamond with exclamation mark above story NPCs; hides on player approach (interact label shows instead), restores on exit; driven by _indicatorTime in _Process
- [ ] Gemini image generation — gen_assets.py ready; Imagen 4.0 room backgrounds + character sprites; blocked on API quota; retry when limits reset
