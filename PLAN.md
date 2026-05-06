# Game Plan: Carnival Row — The Cartographer's Daughter

## Risk Tasks

*(None — no procedural generation, no character animation, no physics, no shaders, no dynamic nav. Straight to main build.)*

## Main Build

A 2.5D pixel-art visual novel set in The Burgue. Player controls MIRA VANE, a cartographer's apprentice who discovers her late father secretly built an underground refugee network. Four major branching choices produce 16+ unique path combinations across 3 acts and 5 locations.

### Systems
- **GameState** autoload: story flags, journal entries, current scene tracking
- **DialogueEngine** autoload: node graph traversal, flag evaluation, signal emission
- **StoryContent** static class: ~55 dialogue nodes with full branching story text
- **SceneDirector**: fade transitions, scene switching, journal toggle
- **DialogueUI**: dialogue box, typewriter text effect, choice buttons, portrait rendering
- **LocationScene**: per-location parallax background drawing (_Draw + mouse parallax)
- **JournalUI**: scrollable journal overlay with all collected entries

### Locations (5)
1. Mira's Apartment — warm interior, Act 1 opening
2. Carnival Row Market — night market, Act 1 second half
3. The Docklands — grey fogscape, Act 2 first half
4. The Black Row — cramped ghetto, Act 2 second half
5. The Underneath — dark tunnels, Act 3 climax

### Story Structure
- Act 1 (~20 nodes): Find the map, meet Krill, meet Verity
- Act 2 (~20 nodes): Raided safe house, Torin alliance, community choice
- Act 3 (~15 nodes): Underground confrontation, final choice, 3 epilogues

### Characters (6 portraits)
NARRATOR, MIRA, VERITY (Pix elder), TORIN (Trow dock worker), KRILL (human constable), CRANE (Pact operative)

### Verify
- Dialogue advances on Space/Enter
- Choice buttons appear and are keyboard-navigable
- Flags set correctly (map_shown, torin_helped, etc.) and gate future nodes
- All 3 epilogues reachable through valid flag paths
- Scene transitions fade smoothly between all 5 locations
- Journal accumulates entries throughout playthrough
- Parallax backgrounds respond to mouse movement
- No missing resources, no compiler errors
- Gameplay flow matches game description
- reference.png consistency: dark palette, storybook geometric art, VN layout
- **Presentation proof bundle:** `screenshots/result/1/` with `video.mp4` and raw frames

## Status
- [x] TASK-01: Scaffold (project.godot, .csproj, stubs, BuildMain)
- [x] TASK-02: GameState + DialogueEngine systems
- [x] TASK-03: StoryContent full text (55+ nodes, 3 acts, 4 branching choices, 3 epilogues)
- [x] TASK-04: SceneDirector + LocationScene (5 backgrounds)
- [x] TASK-05: DialogueUI (box, portrait, choices, typewriter)
- [x] TASK-06: JournalUI overlay
- [x] TASK-07: Integration + scene transitions
- [x] TASK-08: Final proof bundle — screenshots/result/1/video.mp4 (15s, 30fps, 450 frames)
