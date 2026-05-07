using Godot;
using System.Collections.Generic;

/// Autoload singleton — handles player attacks, hit flash, level-up popup, death/respawn.
public partial class CombatManager : Node
{
    public static CombatManager? Instance { get; private set; }

    // ── Events for other systems ──────────────────────────────
    [Signal] public delegate void PlayerDiedEventHandler();
    [Signal] public delegate void LevelUpEventHandler(int newLevel);

    private PlayerCharacter? _player;
    private Node?            _enemyContainer;
    private CanvasLayer?     _combatFxLayer;
    private Label?           _popupLabel;

    private float _playerFlashTimer;
    private float _popupTimer;
    private int   _lastLevel = 1;

    // Attack registration (set by SceneDirector when room loads)
    public void Register(PlayerCharacter player, Node enemyContainer)
    {
        _player         = player;
        _enemyContainer = enemyContainer;
    }

    public override void _Ready()
    {
        Instance = this;

        // Combat FX canvas layer (above HUD = 12)
        _combatFxLayer = new CanvasLayer();
        _combatFxLayer.Layer = 12;
        AddChild(_combatFxLayer);

        // Popup label for level-up / XP gain messages
        _popupLabel = new Label();
        _popupLabel.AddThemeColorOverride("font_color", new Color(0.98f, 0.88f, 0.22f));
        _popupLabel.AddThemeFontSizeOverride("font_size", 22);
        _popupLabel.HorizontalAlignment = HorizontalAlignment.Center;
        _popupLabel.Size     = new Vector2(400f, 36f);
        _popupLabel.Position = new Vector2(440f, 280f);
        _popupLabel.Visible  = false;
        _combatFxLayer.AddChild(_popupLabel);

        // Register Q as attack action
        if (!InputMap.HasAction("combat_attack"))
            InputMap.AddAction("combat_attack");
        if (!InputMap.HasAction("combat_attack"))
            return;
        var ev = new InputEventKey();
        ev.Keycode = Key.Q;
        InputMap.ActionAddEvent("combat_attack", ev);
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;

        // Check level-up
        var stats = GameState.Instance.Stats;
        if (stats.Level > _lastLevel)
        {
            _lastLevel = stats.Level;
            ShowPopup($"LEVEL UP!  Lv.{stats.Level}", 2.2f);
            EmitSignal(SignalName.LevelUp, stats.Level);
            AudioManager.Instance?.PlaySfx(AudioManager.SfxType.LevelUp);
        }

        // Fade player flash
        if (_playerFlashTimer > 0f)
        {
            _playerFlashTimer -= dt;
            if (_player != null && IsInstanceValid(_player))
                _player.Modulate = new Color(1f, 0.25f, 0.25f, 1f);
        }
        else
        {
            if (_player != null && IsInstanceValid(_player))
                _player.Modulate = new Color(1f, 1f, 1f, 1f);
        }

        // Fade popup
        if (_popupTimer > 0f)
        {
            _popupTimer -= dt;
            if (_popupLabel != null)
            {
                float a = Mathf.Clamp(_popupTimer * 1.5f, 0f, 1f);
                _popupLabel.Modulate = new Color(1f, 1f, 1f, a);
                if (_popupTimer <= 0f) _popupLabel.Visible = false;
            }
        }

        // Check player death
        if (stats.IsIncapacitated && _player != null && IsInstanceValid(_player))
            HandlePlayerDeath();
    }

    // ── Input ─────────────────────────────────────────────────

    public override void _Input(InputEvent ev)
    {
        if (!ev.IsActionPressed("combat_attack")) return;
        if (_player == null || !IsInstanceValid(_player)) return;
        if (DialogueEngine.Instance.IsActive) return;

        TryAttackNearestEnemy();
    }

    private void TryAttackNearestEnemy()
    {
        if (_enemyContainer == null || !IsInstanceValid(_enemyContainer)) return;

        EnemyCharacter? nearest = null;
        float bestDist = 80f; // attack range in pixels

        foreach (var child in _enemyContainer.GetChildren())
        {
            if (child is not EnemyCharacter e) continue;
            float d = _player!.GlobalPosition.DistanceTo(e.GlobalPosition);
            if (d < bestDist) { bestDist = d; nearest = e; }
        }

        if (nearest == null) return;

        var stats = GameState.Instance.Stats;
        int baseDmg = 3 + stats.Level;
        // Speed bonus: every 5 points of Speed above 10 adds 1 damage
        int speedBonus = Mathf.Max(0, (stats.SpeedCurrent - 10) / 5);
        nearest.TakeDamage(baseDmg + speedBonus);
        ShowPopup($"-{baseDmg + speedBonus}", 0.7f);
        AudioManager.Instance?.PlaySfx(AudioManager.SfxType.Hit);
    }

    // ── Callbacks from enemies ────────────────────────────────

    public void OnPlayerHit()
    {
        _playerFlashTimer = 0.22f;
        AudioManager.Instance?.PlaySfx(AudioManager.SfxType.PlayerHit);
    }

    public void OnEnemyDied(int xpGained)
    {
        ShowPopup($"+{xpGained} XP", 1.2f);
    }

    // ── Death & respawn ───────────────────────────────────────

    private bool _dyingInProgress;

    private void HandlePlayerDeath()
    {
        if (_dyingInProgress) return;
        _dyingInProgress = true;

        EmitSignal(SignalName.PlayerDied);
        GameState.Instance.Stats.RestoreAll();

        // Fade to black, then respawn at room entry (same room)
        var sd = GetTree().CurrentScene?.GetNodeOrNull<SceneDirector>(".");
        sd ??= GetTree().Root.GetNodeOrNull<SceneDirector>("Main");

        // Trigger via tween — fade out, emit reset, fade in
        if (sd != null)
        {
            sd.CallDeferred(SceneDirector.MethodName.RespawnPlayer);
        }
        else
        {
            GameState.Instance.Stats.RestoreAll();
            _dyingInProgress = false;
        }
    }

    public void ResetDying() => _dyingInProgress = false;

    public void ShowItemUsePopup(string itemName) => ShowPopup($"Used: {itemName}", 1.4f);

    // ── Helpers ───────────────────────────────────────────────

    private void ShowPopup(string text, float duration)
    {
        if (_popupLabel == null) return;
        _popupLabel.Text    = text;
        _popupLabel.Visible = true;
        _popupLabel.Modulate = new Color(1f, 1f, 1f, 1f);
        _popupTimer = duration;
    }
}
