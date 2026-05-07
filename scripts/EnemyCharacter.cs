using Godot;

/// Hostile NPC — patrols, detects the player, chases, and attacks.
public partial class EnemyCharacter : CharacterBody2D
{
    public enum EnemyType { Chopper, BlackRaven, Constable, PactAgent }

    // ── Configuration set by spawner ──────────────────────────
    public EnemyType Type         = EnemyType.Chopper;
    public Vector2   PatrolLeft   = Vector2.Zero;
    public Vector2   PatrolRight  = Vector2.Zero;

    // ── Per-type stat tables ──────────────────────────────────
    private static readonly (int hp, int dmg, float speed, float detect, float attack)[] TypeStats =
    {
        // Chopper:    hp  dmg  speed  detectR  attackR
        (              20,  3,  60f,   110f,    28f ),
        // BlackRaven: hp  dmg  speed  detectR  attackR
        (              16,  4,  80f,   130f,    26f ),
        // Constable:  hp  dmg  speed  detectR  attackR
        (              24,  2,  55f,   100f,    30f ),
        // PactAgent:  hp  dmg  speed  detectR  attackR
        (              18,  5,  90f,   120f,    24f ),
    };

    // ── Runtime state ─────────────────────────────────────────
    private int   _hp;
    private int   _hpMax;
    private int   _damage;
    private float _speed;
    private float _detectRadius;
    private float _attackRadius;

    private enum State { Patrol, Chase, Attack, Dead }
    private State _state = State.Patrol;

    private bool _patrolRight = true; // moving toward PatrolRight?
    private float _attackCooldown;
    private float _hitFlashTimer;
    private bool  _flashWhite;

    private CharacterSprite _sprite = null!;
    private PlayerCharacter? _player;

    // ── Colors per type ───────────────────────────────────────
    private static readonly (Color skin, Color hair, Color cloth, Color legs)[] TypeColors =
    {
        // Chopper — rough brownish thug
        ( new Color(0.72f, 0.50f, 0.36f), new Color(0.20f, 0.14f, 0.08f),
          new Color(0.28f, 0.18f, 0.10f), new Color(0.16f, 0.10f, 0.06f) ),
        // BlackRaven — dark garb
        ( new Color(0.60f, 0.42f, 0.30f), new Color(0.10f, 0.08f, 0.06f),
          new Color(0.08f, 0.08f, 0.10f), new Color(0.06f, 0.06f, 0.08f) ),
        // Constable — blue uniform
        ( new Color(0.80f, 0.62f, 0.48f), new Color(0.28f, 0.18f, 0.08f),
          new Color(0.22f, 0.30f, 0.55f), new Color(0.18f, 0.24f, 0.44f) ),
        // PactAgent — pale & sinister
        ( new Color(0.90f, 0.82f, 0.76f), new Color(0.50f, 0.40f, 0.30f),
          new Color(0.14f, 0.10f, 0.20f), new Color(0.10f, 0.08f, 0.16f) ),
    };

    // ── Lifecycle ─────────────────────────────────────────────

    public override void _Ready()
    {
        int ti = (int)Type;
        (_hpMax, _damage, _speed, _detectRadius, _attackRadius) = TypeStats[ti];
        _hp = _hpMax;

        // Collision shape
        var col = new CollisionShape2D();
        var circle = new CircleShape2D();
        circle.Radius = 10f;
        col.Shape = circle;
        col.Position = new Vector2(0f, -10f);
        AddChild(col);

        // Sprite
        var (sk, hr, cl, lg) = TypeColors[ti];
        _sprite = new CharacterSprite();
        _sprite.CharacterRace = CharacterSprite.Race.Human;
        _sprite.SkinColor  = sk;
        _sprite.HairColor  = hr;
        _sprite.ClothColor = cl;
        _sprite.LegColor   = lg;
        AddChild(_sprite);

        // Detection area — wakes enemy when player enters
        var detect = new Area2D();
        detect.CollisionLayer = 0;
        detect.CollisionMask  = 1;
        var dc = new CollisionShape2D();
        var ds = new CircleShape2D();
        ds.Radius = _detectRadius;
        dc.Shape = ds;
        detect.AddChild(dc);
        detect.BodyEntered += OnBodyEntered;
        detect.BodyExited  += OnBodyExited;
        AddChild(detect);

        CollisionLayer = 2;
        CollisionMask  = 1 | 4;

        if (PatrolLeft == Vector2.Zero && PatrolRight == Vector2.Zero)
        {
            PatrolLeft  = GlobalPosition + new Vector2(-80f, 0f);
            PatrolRight = GlobalPosition + new Vector2(80f,  0f);
        }
    }

    // ── Detection callbacks ───────────────────────────────────

    private void OnBodyEntered(Node2D body)
    {
        if (body is PlayerCharacter p && _state != State.Dead)
        {
            _player = p;
            _state  = State.Chase;
        }
    }

    private void OnBodyExited(Node2D body)
    {
        if (body is PlayerCharacter && _state == State.Chase)
        {
            _player = null;
            _state  = State.Patrol;
        }
    }

    // ── Physics ───────────────────────────────────────────────

    public override void _PhysicsProcess(double delta)
    {
        if (_state == State.Dead) return;

        float dt = (float)delta;
        _attackCooldown -= dt;
        _hitFlashTimer  -= dt;

        UpdateSprite();
        ApplyFlash();

        switch (_state)
        {
            case State.Patrol: DoPatrol(dt);  break;
            case State.Chase:  DoChase(dt);   break;
            case State.Attack: DoAttack(dt);  break;
        }
    }

    private void DoPatrol(float dt)
    {
        Vector2 target = _patrolRight ? PatrolRight : PatrolLeft;
        Vector2 dir    = (target - GlobalPosition);
        if (dir.Length() < 8f)
        {
            _patrolRight = !_patrolRight;
            return;
        }
        Velocity = dir.Normalized() * (_speed * 0.5f);
        MoveAndSlide();
    }

    private void DoChase(float dt)
    {
        if (_player == null || !IsInstanceValid(_player)) { _state = State.Patrol; return; }

        Vector2 dir  = _player.GlobalPosition - GlobalPosition;
        float   dist = dir.Length();

        if (dist <= _attackRadius)
        {
            Velocity = Vector2.Zero;
            _state = State.Attack;
            return;
        }

        Velocity = dir.Normalized() * _speed;
        MoveAndSlide();
    }

    private void DoAttack(float dt)
    {
        if (_player == null || !IsInstanceValid(_player)) { _state = State.Patrol; return; }

        float dist = (_player.GlobalPosition - GlobalPosition).Length();
        if (dist > _attackRadius * 1.4f) { _state = State.Chase; return; }

        if (_attackCooldown <= 0f)
        {
            _attackCooldown = 1.2f;
            GameState.Instance.Stats.TakeDamage(_damage);
            // Flash player red via CombatManager
            CombatManager.Instance?.OnPlayerHit();
        }
        Velocity = Vector2.Zero;
    }

    // ── Public interface ──────────────────────────────────────

    public void TakeDamage(int amount)
    {
        if (_state == State.Dead) return;
        _hp -= amount;
        _hitFlashTimer = 0.18f;
        _flashWhite    = true;

        if (_hp <= 0)
        {
            _hp    = 0;
            _state = State.Dead;
            Velocity = Vector2.Zero;
            // Give XP to player
            int xp = 10 + (int)Type * 5;
            GameState.Instance.Stats.AddXP(xp);
            CombatManager.Instance?.OnEnemyDied(xp);
            QueueFree();
        }
    }

    // ── Visual helpers ────────────────────────────────────────

    private void UpdateSprite()
    {
        bool moving = Velocity.LengthSquared() > 4f;
        _sprite.SetMoving(moving);
        if (moving)
        {
            if (Mathf.Abs(Velocity.X) >= Mathf.Abs(Velocity.Y))
                _sprite.Facing = Velocity.X > 0f ? CharacterSprite.Dir.Right : CharacterSprite.Dir.Left;
            else
                _sprite.Facing = Velocity.Y > 0f ? CharacterSprite.Dir.Down : CharacterSprite.Dir.Up;
        }
    }

    private void ApplyFlash()
    {
        if (_hitFlashTimer > 0f)
            Modulate = new Color(1f, 1f, 1f, 1f); // white flash handled by modulate
        else
        {
            _flashWhite = false;
            Modulate = new Color(1f, 1f, 1f, 1f);
        }
    }

    public override void _Draw()
    {
        if (_state == State.Dead) return;

        // Health bar above sprite
        float pct = (float)_hp / _hpMax;
        float bw = 28f;
        float bh = 4f;
        float bx = -bw * 0.5f;
        float by = -38f;

        DrawRect(new Rect2(bx, by, bw, bh), new Color(0.12f, 0.06f, 0.04f));
        DrawRect(new Rect2(bx, by, bw * pct, bh), new Color(0.85f, 0.18f, 0.10f));
        DrawRect(new Rect2(bx, by, bw, bh), new Color(0.35f, 0.14f, 0.08f), false, 1f);

        // Alert indicator when chasing
        if (_state == State.Chase || _state == State.Attack)
        {
            DrawCircle(new Vector2(0f, -46f), 5f, new Color(0.95f, 0.18f, 0.10f, 0.90f));
        }
    }

    public override void _Process(double _d)
    {
        if (IsInsideTree()) QueueRedraw();
    }
}
