using Godot;

/// Hostile NPC — patrols, detects the player, chases, and attacks.
public partial class EnemyCharacter : CharacterBody2D
{
    public enum EnemyType { Chopper, BlackRaven, Constable, PactAgent, Vampire, Marrok, DreamSallow }

    // ── Configuration set by spawner ──────────────────────────
    public EnemyType Type         = EnemyType.Chopper;
    public Vector2   PatrolLeft   = Vector2.Zero;
    public Vector2   PatrolRight  = Vector2.Zero;

    // ── Per-type stat tables ──────────────────────────────────
    private static readonly (int hp, int dmg, float speed, float detect, float attack)[] TypeStats =
    {
        // Chopper:      hp  dmg  speed  detectR  attackR
        (                20,  3,  60f,   110f,    28f ),
        // BlackRaven:   hp  dmg  speed  detectR  attackR
        (                16,  4,  80f,   130f,    26f ),
        // Constable:    hp  dmg  speed  detectR  attackR
        (                24,  2,  55f,   100f,    30f ),
        // PactAgent:    hp  dmg  speed  detectR  attackR
        (                18,  5,  90f,   120f,    24f ),
        // Vampire:      hp  dmg  speed  detectR  attackR
        (                22,  6, 100f,   140f,    26f ),
        // Marrok:       hp  dmg  speed  detectR  attackR
        (                40,  8,  70f,    95f,    36f ),
        // DreamSallow:  hp  dmg  speed  detectR  attackR  (dmg hits Intellect)
        (                14,  4,  95f,   150f,    22f ),
    };

    // ── Runtime state ─────────────────────────────────────────
    private int   _hp;
    private int   _hpMax;
    private int   _damage;
    private float _speed;
    private float _detectRadius;
    private float _attackRadius;

    private enum State { Patrol, Chase, Attack, Dead, Stunned }
    private State _state = State.Patrol;

    private bool _patrolRight = true; // moving toward PatrolRight?
    private float _attackCooldown;
    private float _hitFlashTimer;
    private bool  _flashWhite;
    private float _chargeTimer;   // Marrok charge burst cooldown
    private bool  _charging;
    private float _stunTimer;
    private State _preStunState = State.Patrol;

    private CharacterSprite _sprite = null!;
    private PlayerCharacter? _player;

    private struct FloatText { public Vector2 Pos; public float Life; public string Text; }
    private readonly System.Collections.Generic.List<FloatText> _floatTexts = new();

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
        // Vampire — ashen, dark eyes, crimson coat
        ( new Color(0.92f, 0.88f, 0.84f), new Color(0.06f, 0.04f, 0.06f),
          new Color(0.45f, 0.06f, 0.06f), new Color(0.10f, 0.06f, 0.08f) ),
        // Marrok — tawny fur, amber eyes, shredded cloth
        ( new Color(0.55f, 0.38f, 0.18f), new Color(0.35f, 0.22f, 0.08f),
          new Color(0.22f, 0.14f, 0.06f), new Color(0.18f, 0.10f, 0.04f) ),
        // DreamSallow — spectral blue-violet, barely corporeal
        ( new Color(0.65f, 0.72f, 0.95f), new Color(0.50f, 0.55f, 0.85f),
          new Color(0.30f, 0.20f, 0.55f), new Color(0.22f, 0.15f, 0.42f) ),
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
        _sprite.CharacterRace = Type switch
        {
            EnemyType.Marrok => CharacterSprite.Race.Trow,   // bulky frame
            EnemyType.DreamSallow => CharacterSprite.Race.Pix, // ethereal/winged
            _ => CharacterSprite.Race.Human,
        };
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
        _chargeTimer    -= dt;

        // Tick floating damage numbers
        for (int i = _floatTexts.Count - 1; i >= 0; i--)
        {
            var ft = _floatTexts[i];
            ft.Life -= dt;
            ft.Pos  = new Vector2(ft.Pos.X, ft.Pos.Y - 28f * dt);
            _floatTexts[i] = ft;
            if (ft.Life <= 0f) _floatTexts.RemoveAt(i);
        }

        // Stun countdown
        if (_state == State.Stunned)
        {
            _stunTimer -= dt;
            Velocity = Vector2.Zero;
            QueueRedraw();
            if (_stunTimer <= 0f)
                _state = _preStunState == State.Dead ? State.Patrol : _preStunState;
            return;
        }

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
            _charging = false;
            Velocity  = Vector2.Zero;
            _state    = State.Attack;
            return;
        }

        // Marrok: periodic charge burst (2× speed for 0.4 s every 4 s)
        float effectiveSpeed = _speed;
        if (Type == EnemyType.Marrok)
        {
            if (_chargeTimer <= 0f) { _charging = true; _chargeTimer = 4.0f; }
            if (_charging)
            {
                effectiveSpeed = _speed * 2.0f;
                if (_chargeTimer < 3.6f) _charging = false; // burst lasts 0.4 s
            }
        }

        Velocity = dir.Normalized() * effectiveSpeed;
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
            var stats = GameState.Instance.Stats;

            if (Type == EnemyType.DreamSallow)
            {
                // Drains Intellect instead of Might
                stats.IntellectCurrent = Mathf.Max(0, stats.IntellectCurrent - _damage);
            }
            else
            {
                stats.TakeDamage(_damage);
            }

            // Vampire leeches HP on hit
            if (Type == EnemyType.Vampire)
                _hp = Mathf.Min(_hp + 2, _hpMax);

            CombatManager.Instance?.OnPlayerHit();
        }
        Velocity = Vector2.Zero;
    }

    // ── Public interface ──────────────────────────────────────

    public void Stun(float duration)
    {
        if (_state == State.Dead || _state == State.Stunned) return;
        _preStunState = _state;
        _stunTimer    = duration;
        _state        = State.Stunned;
        Velocity      = Vector2.Zero;
        QueueRedraw();
    }

    public void TakeDamage(int amount)
    {
        if (_state == State.Dead) return;
        _hp -= amount;
        _hitFlashTimer = 0.22f;
        _flashWhite    = true;

        // Floating damage number above the hit point
        float xJitter = (float)(GD.Randf() * 14f - 7f);
        _floatTexts.Add(new FloatText { Pos = new Vector2(xJitter, -42f), Life = 0.75f, Text = $"-{amount}" });

        if (_hp <= 0)
        {
            _hp    = 0;
            _state = State.Dead;
            Velocity = Vector2.Zero;
            // Give XP to player
            int xp = Type switch
            {
                EnemyType.Chopper     => 10,
                EnemyType.BlackRaven  => 15,
                EnemyType.Constable   => 12,
                EnemyType.PactAgent   => 20,
                EnemyType.Vampire     => 35,
                EnemyType.Marrok      => 50,
                EnemyType.DreamSallow => 30,
                _                     => 10,
            };
            GameState.Instance.Stats.AddXP(xp);
            CombatManager.Instance?.OnEnemyDied(xp);

            // Achievement tracking flags
            var gs = GameState.Instance;
            gs.SetFlag("first_enemy_killed");
            if (Type == EnemyType.Vampire)  gs.SetFlag("vampire_killed");
            gs.KillCount++;
            if (gs.KillCount >= 10) gs.SetFlag("kills_10");

            // Death: fade + slight scale-up, then free
            var tw = CreateTween();
            tw.TweenProperty(this, "modulate:a", 0f, 0.38f);
            tw.Parallel().TweenProperty(this, "scale", new Vector2(1.25f, 1.25f), 0.25f);
            tw.TweenCallback(Callable.From(QueueFree));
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
        // Only reset alpha here; the white overlay is drawn in _Draw() for clarity
        if (_hitFlashTimer <= 0f) _flashWhite = false;
    }

    public override void _Draw()
    {
        if (_state == State.Dead) return;

        // ── Health bar ────────────────────────────────────────
        float pct = (float)_hp / _hpMax;
        float bw  = Type == EnemyType.Marrok ? 44f : 32f;
        float bh  = 6f;
        float bx  = -bw * 0.5f;
        float by  = -40f;

        // Colour shifts red→orange→yellow as HP drops
        Color barFill = Type switch
        {
            EnemyType.Vampire     => new Color(0.60f, 0.08f, 0.12f),
            EnemyType.Marrok      => new Color(0.70f, 0.40f, 0.10f),
            EnemyType.DreamSallow => new Color(0.40f, 0.30f, 0.80f),
            _ => pct > 0.5f
                ? new Color(0.85f, 0.18f, 0.10f)
                : pct > 0.25f
                    ? new Color(0.90f, 0.55f, 0.08f)
                    : new Color(1.00f, 0.90f, 0.10f),
        };

        DrawRect(new Rect2(bx - 1, by - 1, bw + 2, bh + 2), new Color(0.06f, 0.03f, 0.02f));  // shadow
        DrawRect(new Rect2(bx, by, bw, bh),          new Color(0.18f, 0.06f, 0.04f));           // empty bg
        DrawRect(new Rect2(bx, by, bw * pct, bh),    barFill);                                   // filled
        DrawRect(new Rect2(bx, by, bw, bh),           new Color(0.50f, 0.22f, 0.10f), false, 1f); // border

        // HP number inside bar
        DrawString(ThemeDB.FallbackFont,
                   new Vector2(bx + 2f, by + bh - 1f),
                   $"{_hp}/{_hpMax}",
                   HorizontalAlignment.Left, bw, 6,
                   new Color(1f, 1f, 1f, 0.85f));

        // ── Hit flash overlay ─────────────────────────────────
        if (_hitFlashTimer > 0f)
        {
            float a = (_hitFlashTimer / 0.22f) * 0.70f;
            DrawRect(new Rect2(-14f, -34f, 28f, 36f), new Color(1f, 1f, 1f, a));
        }

        // ── Floating damage numbers ───────────────────────────
        foreach (var ft in _floatTexts)
        {
            float a = Mathf.Clamp(ft.Life / 0.75f, 0f, 1f);
            DrawString(ThemeDB.FallbackFont, ft.Pos,
                       ft.Text,
                       HorizontalAlignment.Center, -1, 12,
                       new Color(1f, 0.88f, 0.18f, a));
            // Thin dark outline for readability
            DrawString(ThemeDB.FallbackFont, ft.Pos + new Vector2(1f, 1f),
                       ft.Text,
                       HorizontalAlignment.Center, -1, 12,
                       new Color(0.1f, 0.05f, 0f, a * 0.7f));
        }

        // ── DreamSallow spectral aura ─────────────────────────
        if (Type == EnemyType.DreamSallow)
        {
            float pulse = Mathf.Sin((float)Time.GetTicksMsec() * 0.004f) * 0.15f + 0.25f;
            DrawArc(Vector2.Zero, 18f, 0f, Mathf.Tau, 32,
                    new Color(0.40f, 0.30f, 0.90f, pulse), 2.5f);
        }

        // ── Stun indicator: grey smoke swirl above head ───────
        if (_state == State.Stunned)
        {
            float t   = (float)Time.GetTicksMsec() * 0.003f;
            float rem = Mathf.Clamp(_stunTimer / 3.0f, 0f, 1f);
            Color sc  = new Color(0.65f, 0.65f, 0.70f, 0.85f * rem);
            // Three revolving smoke circles
            for (int k = 0; k < 3; k++)
            {
                float ang = t + k * Mathf.Tau / 3f;
                float ox  = Mathf.Cos(ang) * 8f;
                float oy  = Mathf.Sin(ang) * 4f - 50f;
                DrawCircle(new Vector2(ox, oy), 4.5f, sc);
            }
            // "zz" text
            DrawString(ThemeDB.FallbackFont, new Vector2(-6f, -60f),
                       "zz", HorizontalAlignment.Left, -1, 10,
                       new Color(0.75f, 0.75f, 0.80f, rem));
        }

        // ── Alert dot when chasing / attacking ───────────────
        if (_state == State.Chase || _state == State.Attack)
        {
            Color alertCol = Type == EnemyType.DreamSallow
                ? new Color(0.50f, 0.30f, 0.95f, 0.90f)
                : new Color(0.95f, 0.18f, 0.10f, 0.90f);
            DrawCircle(new Vector2(0f, -50f), 5f, alertCol);
            DrawCircle(new Vector2(0f, -50f), 5f, new Color(0.05f, 0.02f, 0f), false, 1f);
        }
    }

    public override void _Process(double _d)
    {
        if (IsInsideTree()) QueueRedraw();
    }
}
