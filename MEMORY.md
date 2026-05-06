# Memory

## Toolchain
- Godot 4.3.stable.mono → config_version=5, Godot.NET.Sdk/4.3.0
- dotnet 8.0.407 → TargetFramework net8.0

## Discoveries
- **DOTNET_ROOT required**: Godot 4.3 mono crashes (signal 11, gd_mono.cpp:399) unless `DOTNET_ROOT=/snap/dotnet-sdk/256` is set. Snap dotnet isn't in default hostfxr search path.
- **run_godot wrapper**: Use `.capture/run_godot` with DOTNET_ROOT exported inside it. With DISPLAY=:0 set in the calling shell, no xvfb-run is needed.
- **BuildMain SetScript order**: SetScript on children (background, gameUI) disposes their C# wrappers. SetOwnerOnNewNodes still works because GetChildren() returns fresh wrappers. Root: call SetScript while root is still in temp parent, then re-obtain via temp.GetChild(0).
- **CallDeferred with private methods**: `MethodName.DeferredShowChoices` compiled fine — Godot 4.3 source generator creates MethodName entries for all methods.
- **Presentation.cs choice detection**: `dialogueEngine.Get("_waitingForChoice")` returns empty Variant for private C# fields. Workaround: call both Advance() and SelectChoice(0) — each checks its own guard condition and one will be a no-op.
