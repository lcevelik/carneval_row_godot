# Carnival Row: The Cartographer's Daughter

## Dimension: 2D

## Input Actions

| Action | Keys |
|--------|------|
| ui_advance | Space, Enter |
| ui_up | Up, W |
| ui_down | Down, S |
| ui_accept | Enter |
| ui_cancel | Escape |
| journal_toggle | J |

## Autoloads

| Name | Script | Purpose |
|------|--------|---------|
| GameState | res://scripts/GameState.cs | Story flags, journal, current scene |
| DialogueEngine | res://scripts/DialogueEngine.cs | Dialogue graph traversal, signals |

## Scenes

### Main
- **File:** res://scenes/main.tscn
- **Root type:** Node2D
- **Root name:** Main
- **Script:** res://scripts/SceneDirector.cs
- **Children:**
  - Background (Node2D) — location background root
    - FarLayer (Node2D) — parallax layer 0 (slowest, script draws sky/distant)
    - MidLayer (Node2D) — parallax layer 1 (buildings, environment)
    - NearLayer (Node2D) — parallax layer 2 (foreground elements)
  - FadeRect (ColorRect) — full-screen black overlay for transitions, alpha=0
  - GameUI (CanvasLayer, layer=10)
    - LocationLabel (Label) — top-left location name
    - JournalBtn (Button) — top-right "JOURNAL [J]"
    - DialogueBox (Panel) — bottom strip 1280×200 at y=520
      - PortraitBox (Panel) — left 180×180, character portrait
        - PortraitLabel (Label) — character symbol/initial
      - TextBox (Panel) — right area 1060×180
        - SpeakerLabel (Label) — character name
        - DialogueText (RichTextLabel) — wrapping dialogue text
        - AdvanceLabel (Label) — "▶ SPACE to continue"
    - ChoicePanel (Panel) — center screen, hidden when no choices
      - ChoiceList (VBoxContainer) — dynamic choice buttons
  - JournalLayer (CanvasLayer, layer=20, visible=false)
    - JournalPanel (Panel) — full screen dark overlay
      - JournalTitle (Label)
      - JournalScroll (ScrollContainer)
        - JournalEntries (VBoxContainer)
      - JournalClose (Button)

## Scripts

### GameState
- **File:** res://scripts/GameState.cs
- **Extends:** Node (autoload singleton)
- **Signals emitted:** FlagSet, JournalAdded
- **Key state:** HashSet<string> _flags, List<string> _journal, string CurrentLocation

### DialogueEngine
- **File:** res://scripts/DialogueEngine.cs
- **Extends:** Node (autoload singleton)
- **Signals emitted:** NodeChanged, ChoicesAvailable, DialogueEnded, SceneChangeRequested
- **Uses:** GameState, StoryContent

### StoryContent
- **File:** res://scripts/StoryContent.cs
- **Extends:** N/A (static class)
- **Returns:** Dictionary<string, DialogueNode> with full story

### SceneDirector
- **File:** res://scripts/SceneDirector.cs
- **Extends:** Node2D
- **Attaches to:** Main:Main
- **Signals received:** DialogueEngine.SceneChangeRequested, DialogueEngine.DialogueEnded
- **Manages:** FadeRect transitions, LocationScene activation, JournalLayer toggle

### DialogueUI
- **File:** res://scripts/DialogueUI.cs
- **Extends:** Node
- **Attaches to:** Main:GameUI (as an autoload-style child, or via SceneDirector)
- **Signals received:** DialogueEngine.NodeChanged, DialogueEngine.ChoicesAvailable
- **Manages:** DialogueBox visibility, portrait color, text typewriter, choice buttons

### LocationScene
- **File:** res://scripts/LocationScene.cs
- **Extends:** Node2D
- **Attaches to:** Main:Background
- **Uses:** GameState.CurrentLocation
- **Draws:** Procedural 2.5D background via _Draw() per layer, mouse parallax in _Process()

### JournalUI
- **File:** res://scripts/JournalUI.cs
- **Extends:** Node
- **Attaches to:** Main:JournalLayer:JournalPanel
- **Signals received:** GameState.JournalAdded
- **Manages:** Journal entry list, open/close toggle

## Signal Map

- DialogueEngine.NodeChanged -> DialogueUI.OnNodeChanged
- DialogueEngine.ChoicesAvailable -> DialogueUI.OnChoicesAvailable
- DialogueEngine.DialogueEnded -> SceneDirector.OnDialogueEnded
- DialogueEngine.SceneChangeRequested -> SceneDirector.OnSceneChangeRequested
- GameState.JournalAdded -> JournalUI.OnJournalAdded
- JournalBtn.Pressed -> SceneDirector.OnJournalToggle
- JournalClose.Pressed -> SceneDirector.OnJournalClose

## Data Classes (pure C#, non-Node)

### DialogueNode
- string Id, Speaker, Text, Portrait, AutoNext, SceneChange, JournalEntry, MusicCue
- string RequireFlag, RequireNotFlag
- string[] SetFlags
- List<DialogueChoice> Choices

### DialogueChoice
- string Text, NextId, RequireFlag, RequireNotFlag, JournalEntry
- string[] SetFlags

## Build Order

1. dotnet build
2. scenes/BuildMain.cs → scenes/main.tscn

## Asset Hints

All art is procedurally drawn — no external image assets needed.
