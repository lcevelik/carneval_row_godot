using Godot;

/// Draws a character with geometric shapes. Origin = feet. Draws upward (negative Y).
/// Each race has direction-specific views: front (Down), back (Up), side profile (Left/Right).
public partial class CharacterSprite : Node2D
{
    public enum Race { Human, Pix, Trow }
    public enum Dir  { Down, Up, Left, Right }

    public Race CharacterRace = Race.Human;
    public Color SkinColor  = new Color(0.83f, 0.59f, 0.42f);
    public Color HairColor  = new Color(0.36f, 0.20f, 0.09f);
    public Color ClothColor = new Color(0.55f, 0.37f, 0.24f);
    public Color LegColor   = new Color(0.24f, 0.15f, 0.08f);
    public Dir   Facing     = Dir.Down;

    private float _walk;
    private float _time;
    private bool  _moving;

    public void SetMoving(bool v)
    {
        if (_moving == v) return;
        _moving = v;
        if (!v) { _walk = 0f; if (IsInsideTree()) QueueRedraw(); }
    }

    public override void _Process(double delta)
    {
        _time += (float)delta;
        if (!IsInsideTree()) return;
        // Pix wings shimmer even while standing still
        bool needDraw = _moving || CharacterRace == Race.Pix;
        if (!needDraw) return;
        if (_moving) _walk += (float)delta * 8f;
        QueueRedraw();
    }

    // Full-spectrum iridescent wing colour (reference image shows cyan→green→yellow→magenta rainbow)
    // baseHue: 0.0–1.0 position on the colour wheel; _time adds slow shimmer drift
    private Color WingShimmer(float baseHue)
    {
        float h = (baseHue + _time * 0.06f) % 1.0f;
        // HSV → RGB (S=0.85, V=0.90)
        float sector = h * 6f;
        int   si     = (int)sector % 6;
        float frac   = sector - Mathf.Floor(sector);
        float p = 0.90f * (1f - 0.85f);
        float q = 0.90f * (1f - 0.85f * frac);
        float t2 = 0.90f * (1f - 0.85f * (1f - frac));
        float r, g, b;
        switch (si)
        {
            case 0:  r = 0.90f; g = t2;   b = p;    break;
            case 1:  r = q;     g = 0.90f; b = p;   break;
            case 2:  r = p;     g = 0.90f; b = t2;  break;
            case 3:  r = p;     g = q;     b = 0.90f; break;
            case 4:  r = t2;    g = p;     b = 0.90f; break;
            default: r = 0.90f; g = p;     b = q;   break;
        }
        return new Color(r, g, b, 0.52f);
    }

    public override void _Draw()
    {
        float bob  = _moving ? Mathf.Sin(_walk) * 1.5f  : 0f;
        float legA = _moving ? Mathf.Sin(_walk) * 5f    : 0f;  // front leg / left leg
        float legB = _moving ? -Mathf.Sin(_walk) * 5f   : 0f;  // back leg / right leg
        float armA = _moving ? Mathf.Cos(_walk) * 5f    : 0f;  // arm swings opposite to leg
        float armB = _moving ? -Mathf.Cos(_walk) * 5f   : 0f;

        switch (CharacterRace)
        {
            case Race.Trow: DrawTrow(bob, legA, legB, armA, armB); break;
            case Race.Pix:  DrawPix(bob, legA, legB, armA, armB);  break;
            default:        DrawHuman(bob, legA, legB, armA, armB); break;
        }
    }

    // ════════════════════════════════════════════════════════
    // HUMAN
    // ════════════════════════════════════════════════════════
    private void DrawHuman(float bob, float legA, float legB, float armA, float armB)
    {
        switch (Facing)
        {
            case Dir.Down:  DrawHumanFront(bob, legA, legB, armA, armB); break;
            case Dir.Up:    DrawHumanBack (bob, legA, legB, armA, armB); break;
            case Dir.Left:  DrawHumanSide (bob, legA, legB, armA, armB, -1); break;
            case Dir.Right: DrawHumanSide (bob, legA, legB, armA, armB,  1); break;
        }
    }

    private void DrawHumanFront(float bob, float legA, float legB, float armA, float armB)
    {
        var shoe = LegColor * 0.55f;
        // Back arm (draw behind body)
        DrawRect(new Rect2(-13f, -28f + bob + armB, 5f, 11f), SkinColor * 0.80f);
        // Legs
        DrawRect(new Rect2(-7f, -15f + legA, 5f, 15f), LegColor);
        DrawRect(new Rect2( 2f, -15f + legB, 5f, 15f), LegColor);
        DrawRect(new Rect2(-8f, -1f + legA, 7f, 3f), shoe);
        DrawRect(new Rect2( 1f, -1f + legB, 7f, 3f), shoe);
        // Body
        DrawRect(new Rect2(-8f, -30f + bob, 16f, 16f), ClothColor);
        DrawRect(new Rect2(-3f, -30f + bob, 6f, 4f), HairColor * 0.55f); // collar
        // Front arm
        DrawRect(new Rect2( 8f, -28f + bob + armA, 5f, 11f), SkinColor);
        // Head
        DrawCircle(new Vector2(0f, -39f + bob), 9f, HairColor);
        DrawCircle(new Vector2(0f, -39f + bob), 8f, SkinColor);
        var eye = new Color(0.08f, 0.04f, 0.02f);
        DrawCircle(new Vector2(-3f, -40f + bob), 1.5f, eye);
        DrawCircle(new Vector2( 3f, -40f + bob), 1.5f, eye);
    }

    private void DrawHumanBack(float bob, float legA, float legB, float armA, float armB)
    {
        var shoe = LegColor * 0.55f;
        // Arms (both visible from back, draw behind body)
        DrawRect(new Rect2(-13f, -28f + bob + armA, 5f, 11f), ClothColor * 0.85f);
        // Legs
        DrawRect(new Rect2(-7f, -15f + legA, 5f, 15f), LegColor);
        DrawRect(new Rect2( 2f, -15f + legB, 5f, 15f), LegColor);
        DrawRect(new Rect2(-8f, -1f + legA, 7f, 3f), shoe);
        DrawRect(new Rect2( 1f, -1f + legB, 7f, 3f), shoe);
        // Body
        DrawRect(new Rect2(-8f, -30f + bob, 16f, 16f), ClothColor);
        DrawRect(new Rect2( 8f, -28f + bob + armB, 5f, 11f), ClothColor * 0.85f);
        // Head — hair only (back of head)
        DrawCircle(new Vector2(0f, -39f + bob), 9f, HairColor);
    }

    private void DrawHumanSide(float bob, float legA, float legB, float armA, float armB, int sign)
    {
        var shoe = LegColor * 0.55f;
        float sx = sign * 2f; // head offset toward facing direction

        // Back leg (slightly darker, drawn first)
        DrawRect(new Rect2(-3f, -15f + legB, 5f, 15f), LegColor * 0.70f);
        DrawRect(new Rect2(-4f, -1f  + legB, 6f,  3f), shoe * 0.70f);
        // Back arm
        DrawRect(new Rect2(-3f, -28f + bob + armB, 4f, 10f), SkinColor * 0.72f);
        // Body (narrower profile)
        DrawRect(new Rect2(-6f, -30f + bob, 12f, 16f), ClothColor);
        DrawRect(new Rect2(-2f, -30f + bob, 4f,  4f), HairColor * 0.55f); // collar
        // Front leg
        DrawRect(new Rect2(-3f, -15f + legA, 5f, 15f), LegColor);
        DrawRect(new Rect2(sign > 0 ? -2f : -4f, -1f + legA, 7f, 3f), shoe);
        // Front arm
        DrawRect(new Rect2(-3f + sign * 6f, -28f + bob + armA, 4f, 10f), SkinColor);
        // Head (offset slightly forward)
        DrawCircle(new Vector2(sx, -39f + bob), 9f, HairColor);
        DrawCircle(new Vector2(sx, -39f + bob), 8f, SkinColor);
        var eye = new Color(0.08f, 0.04f, 0.02f);
        DrawCircle(new Vector2(sx + sign * 4f, -40f + bob), 1.5f, eye);
    }

    // ════════════════════════════════════════════════════════
    // PIX  (fairy — slim body, semi-transparent wings)
    // ════════════════════════════════════════════════════════
    private void DrawPix(float bob, float legA, float legB, float armA, float armB)
    {
        switch (Facing)
        {
            case Dir.Down:  DrawPixFront(bob, legA, legB, armA, armB); break;
            case Dir.Up:    DrawPixBack (bob, legA, legB, armA, armB); break;
            case Dir.Left:  DrawPixSide (bob, legA, legB, armA, armB, -1); break;
            case Dir.Right: DrawPixSide (bob, legA, legB, armA, armB,  1); break;
        }
    }

    private void DrawPixFront(float bob, float legA, float legB, float armA, float armB)
    {
        var wing = new Color(ClothColor.R, ClothColor.G, ClothColor.B + 0.25f, 0.50f);
        // Wings behind
        DrawWingsFront(bob, wing);
        // Slim legs
        DrawRect(new Rect2(-5f, -13f + legA, 4f, 13f), LegColor);
        DrawRect(new Rect2( 1f, -13f + legB, 4f, 13f), LegColor);
        // Arms
        DrawRect(new Rect2(-10f, -26f + bob + armB, 4f, 9f), SkinColor * 0.80f);
        // Body
        DrawRect(new Rect2(-5f, -27f + bob, 10f, 14f), ClothColor);
        DrawRect(new Rect2( 6f,  -26f + bob + armA, 4f, 9f), SkinColor);
        // Head
        DrawCircle(new Vector2(0f, -36f + bob), 8f, HairColor);
        DrawCircle(new Vector2(0f, -36f + bob), 7f, SkinColor);
        var eye = new Color(0.05f, 0.02f, 0.18f);
        DrawCircle(new Vector2(-3f, -37f + bob), 2f, eye);
        DrawCircle(new Vector2( 3f, -37f + bob), 2f, eye);
    }

    private void DrawPixBack(float bob, float legA, float legB, float armA, float armB)
    {
        var wing = new Color(ClothColor.R, ClothColor.G, ClothColor.B + 0.25f, 0.50f);
        DrawWingsFront(bob, wing); // wings now in front for back view
        DrawRect(new Rect2(-5f, -13f + legA, 4f, 13f), LegColor);
        DrawRect(new Rect2( 1f, -13f + legB, 4f, 13f), LegColor);
        DrawRect(new Rect2(-5f, -27f + bob, 10f, 14f), ClothColor);
        DrawCircle(new Vector2(0f, -36f + bob), 8f, HairColor);
    }

    private void DrawPixSide(float bob, float legA, float legB, float armA, float armB, int sign)
    {
        var wUp  = WingShimmer(0.52f);
        var wMid = WingShimmer(0.32f);
        var wLo  = WingShimmer(0.82f);
        // Side wing — three lobes visible in profile (upper/mid/lower)
        DrawRect(new Rect2(-sign * 22f, -40f + bob, 16f, 18f), wUp);
        DrawCircle(new Vector2(-sign * 16f, -38f + bob), 9f, wUp);
        DrawRect(new Rect2(-sign * 20f, -24f + bob, 13f, 12f), wMid);
        DrawCircle(new Vector2(-sign * 14f, -22f + bob), 6f, wMid);
        DrawRect(new Rect2(-sign * 17f, -14f + bob, 10f, 10f), wLo);
        DrawCircle(new Vector2(-sign * 11f, -12f + bob), 5f, wLo);
        // Legs
        DrawRect(new Rect2(-2f, -13f + legB, 3f, 13f), LegColor * 0.70f);
        DrawRect(new Rect2(-2f, -13f + legA, 3f, 13f), LegColor);
        // Arms
        DrawRect(new Rect2(-2f, -25f + bob + armB, 3f, 8f), SkinColor * 0.72f);
        DrawRect(new Rect2(-5f, -27f + bob, 9f, 13f), ClothColor);
        DrawRect(new Rect2(-2f + sign * 4f, -25f + bob + armA, 3f, 8f), SkinColor);
        // Head
        float sx = sign * 2f;
        DrawCircle(new Vector2(sx, -35f + bob), 8f, HairColor);
        DrawCircle(new Vector2(sx, -35f + bob), 7f, SkinColor);
        DrawCircle(new Vector2(sx + sign * 3f, -36f + bob), 2f, new Color(0.05f, 0.02f, 0.18f));
    }

    private void DrawWingsFront(float bob, Color _ignored)
    {
        // Upper lobes — cyan-blue range (top of reference rainbow)
        var wUp = WingShimmer(0.52f);   // cyan
        DrawRect(new Rect2(-26f, -40f + bob, 16f, 18f), wUp);
        DrawCircle(new Vector2(-20f, -40f + bob), 10f, wUp);
        DrawRect(new Rect2(10f, -40f + bob, 16f, 18f), wUp);
        DrawCircle(new Vector2(20f, -40f + bob), 10f, wUp);

        // Mid lobes — green-yellow transition
        var wMid = WingShimmer(0.32f);  // green
        DrawRect(new Rect2(-24f, -26f + bob, 13f, 12f), wMid);
        DrawCircle(new Vector2(-18f, -24f + bob), 7f, wMid);
        DrawRect(new Rect2(11f, -26f + bob, 13f, 12f), wMid);
        DrawCircle(new Vector2(18f, -24f + bob), 7f, wMid);

        // Lower lobes — magenta (bottom of reference rainbow)
        var wLo = WingShimmer(0.82f);   // magenta
        DrawRect(new Rect2(-20f, -16f + bob, 10f, 10f), wLo);
        DrawCircle(new Vector2(-14f, -13f + bob), 5f, wLo);
        DrawRect(new Rect2(10f, -16f + bob, 10f, 10f), wLo);
        DrawCircle(new Vector2(14f, -13f + bob), 5f, wLo);

        // Gossamer wing veins
        var vein = new Color(0.70f, 0.90f, 0.95f, 0.20f);
        DrawLine(new Vector2(-20f, -40f + bob), new Vector2(-5f, -12f + bob), vein, 0.8f);
        DrawLine(new Vector2( 20f, -40f + bob), new Vector2( 5f, -12f + bob), vein, 0.8f);
        DrawLine(new Vector2(-20f, -40f + bob), new Vector2(-14f, -13f + bob), vein, 0.6f);
        DrawLine(new Vector2( 20f, -40f + bob), new Vector2( 14f, -13f + bob), vein, 0.6f);
    }

    // ════════════════════════════════════════════════════════
    // TROW  (stone-folk — bulky, heavy limbs)
    // ════════════════════════════════════════════════════════
    private void DrawTrow(float bob, float legA, float legB, float armA, float armB)
    {
        switch (Facing)
        {
            case Dir.Down:  DrawTrowFront(bob, legA, legB, armA, armB); break;
            case Dir.Up:    DrawTrowBack (bob, legA, legB, armA, armB); break;
            case Dir.Left:  DrawTrowSide (bob, legA, legB, armA, armB, -1); break;
            case Dir.Right: DrawTrowSide (bob, legA, legB, armA, armB,  1); break;
        }
    }

    private void DrawTrowFront(float bob, float legA, float legB, float armA, float armB)
    {
        var dark = LegColor * 0.50f;
        // Back arms
        DrawRect(new Rect2(-17f, -32f + bob + armB, 7f, 14f), SkinColor * 0.75f);
        // Thick legs
        DrawRect(new Rect2(-10f, -18f + legA, 8f, 18f), LegColor);
        DrawRect(new Rect2(  2f, -18f + legB, 8f, 18f), LegColor);
        DrawRect(new Rect2(-11f, -1f + legA, 10f, 4f), dark);
        DrawRect(new Rect2(  1f, -1f + legB, 10f, 4f), dark);
        // Wide body
        DrawRect(new Rect2(-12f, -34f + bob, 24f, 18f), ClothColor);
        // Front arms
        DrawRect(new Rect2( 10f, -32f + bob + armA, 7f, 14f), SkinColor);
        // Large head
        DrawCircle(new Vector2(0f, -45f + bob), 12f, HairColor);
        DrawCircle(new Vector2(0f, -45f + bob), 11f, SkinColor);
        var eye = new Color(0.05f, 0.08f, 0.18f);
        DrawCircle(new Vector2(-4f, -46f + bob), 2.5f, eye);
        DrawCircle(new Vector2( 4f, -46f + bob), 2.5f, eye);
    }

    private void DrawTrowBack(float bob, float legA, float legB, float armA, float armB)
    {
        var dark = LegColor * 0.50f;
        DrawRect(new Rect2(-17f, -32f + bob + armA, 7f, 14f), ClothColor * 0.80f);
        DrawRect(new Rect2(-10f, -18f + legA, 8f, 18f), LegColor);
        DrawRect(new Rect2(  2f, -18f + legB, 8f, 18f), LegColor);
        DrawRect(new Rect2(-11f, -1f + legA, 10f, 4f), dark);
        DrawRect(new Rect2(  1f, -1f + legB, 10f, 4f), dark);
        DrawRect(new Rect2(-12f, -34f + bob, 24f, 18f), ClothColor);
        DrawRect(new Rect2( 10f, -32f + bob + armB, 7f, 14f), ClothColor * 0.80f);
        DrawCircle(new Vector2(0f, -45f + bob), 12f, HairColor);
    }

    private void DrawTrowSide(float bob, float legA, float legB, float armA, float armB, int sign)
    {
        var dark = LegColor * 0.50f;
        float sx = sign * 2f;
        // Back leg
        DrawRect(new Rect2(-4f, -18f + legB, 7f, 18f), LegColor * 0.68f);
        DrawRect(new Rect2(-5f, -1f  + legB, 9f,  4f), dark * 0.68f);
        // Back arm
        DrawRect(new Rect2(-4f, -32f + bob + armB, 6f, 13f), SkinColor * 0.72f);
        // Body (profile — somewhat narrow)
        DrawRect(new Rect2(-9f, -34f + bob, 18f, 18f), ClothColor);
        // Front leg
        DrawRect(new Rect2(-4f, -18f + legA, 7f, 18f), LegColor);
        DrawRect(new Rect2(-5f + (sign > 0 ? 1f : 0f), -1f + legA, 10f, 4f), dark);
        // Front arm
        DrawRect(new Rect2(-4f + sign * 8f, -32f + bob + armA, 6f, 13f), SkinColor);
        // Head
        DrawCircle(new Vector2(sx, -45f + bob), 12f, HairColor);
        DrawCircle(new Vector2(sx, -45f + bob), 11f, SkinColor);
        DrawCircle(new Vector2(sx + sign * 5f, -46f + bob), 2.5f, new Color(0.05f, 0.08f, 0.18f));
    }
}
