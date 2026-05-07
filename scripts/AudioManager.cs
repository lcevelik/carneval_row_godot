using Godot;
using System;
using System.Collections.Generic;

/// Procedural ambient audio — no audio files. Uses AudioStreamGenerator to push synthesised
/// frames each _Process tick. Each room has its own oscillator + noise profile; transitions
/// cross-fade over ~1.5 seconds.
/// Also provides one-shot SFX (hit, player-hit, level-up, item-use) via pre-baked WAV data.
public partial class AudioManager : Node
{
    public static AudioManager Instance { get; private set; } = null!;

    public enum SfxType { Hit, PlayerHit, LevelUp, ItemUse }

    private const int   SampleRate  = 22050;
    private const int   MaxOsc      = 5;
    private const float FadeSeconds = 1.5f;

    // ── Audio profile per room ────────────────────────────────
    private record Profile(
        float[] Freqs,      // oscillator frequencies Hz  (length == MaxOsc)
        float[] Amps,       // oscillator amplitudes  (0..1)
        float   LfoHz,      // LFO speed Hz
        float   LfoDep,     // LFO amplitude depth (0..1)
        float   Noise,      // pink-noise mix level
        float   Vol);       // master output scale

    private static readonly Profile Silent = MkProfile(
        new[]{ 0f,0f,0f,0f,0f }, new[]{ 0f,0f,0f,0f,0f }, 0f, 0f, 0f, 0f);

    // Apartment — A2 minor: 110 Hz + 130 Hz (minor third) + soft 55 Hz sub
    private static readonly Profile ProfApartment = MkProfile(
        new[]{ 55f, 110f, 130.8f, 165f, 0f },
        new[]{ 0.28f, 0.22f, 0.14f, 0.08f, 0f },
        0.35f, 0.06f, 0.012f, 0.20f);

    // Carnival Row — D minor bustle: D2+A2+D3+F3 with mid-tempo LFO pulse
    private static readonly Profile ProfCarnivalRow = MkProfile(
        new[]{ 73.4f, 110f, 146.8f, 174.6f, 220f },
        new[]{ 0.24f, 0.18f, 0.12f, 0.08f, 0.05f },
        1.8f, 0.14f, 0.022f, 0.22f);

    // Docklands — deep industrial: E1 sub + noise + slow heave
    private static readonly Profile ProfDocklands = MkProfile(
        new[]{ 41.2f, 55f, 61.7f, 82.4f, 0f },
        new[]{ 0.36f, 0.22f, 0.10f, 0.06f, 0f },
        0.25f, 0.18f, 0.07f, 0.24f);

    // Black Row — tritone tension: F#2 + C3 (tritone apart)
    private static readonly Profile ProfBlackRow = MkProfile(
        new[]{ 92.5f, 110f, 130.8f, 184.9f, 0f },
        new[]{ 0.32f, 0.10f, 0.22f, 0.06f, 0f },
        0.18f, 0.04f, 0.018f, 0.19f);

    // Underneath — deep C1 drone + eerie 880 Hz sparkle
    private static readonly Profile ProfUnderneath = MkProfile(
        new[]{ 32.7f, 65.4f, 98f, 880f, 1320f },
        new[]{ 0.38f, 0.18f, 0.06f, 0.025f, 0.012f },
        0.12f, 0.22f, 0.045f, 0.21f);

    // Apothecary — soft herbalist hum: Eb major warmth
    private static readonly Profile ProfApothecary = MkProfile(
        new[]{ 77.7f, 155.6f, 185f, 233.1f, 0f },
        new[]{ 0.18f, 0.14f, 0.10f, 0.06f, 0f },
        0.55f, 0.05f, 0.008f, 0.16f);

    // Tetterby Hotel — waltz mood: G major lilt
    private static readonly Profile ProfTetterby = MkProfile(
        new[]{ 98f, 146.8f, 196f, 246.9f, 293.7f },
        new[]{ 0.20f, 0.16f, 0.12f, 0.08f, 0.04f },
        2.8f, 0.12f, 0.015f, 0.20f);

    // Finistere Crossing — grand and cold: D major, slow pulse
    private static readonly Profile ProfFinistere = MkProfile(
        new[]{ 73.4f, 146.8f, 220f, 293.7f, 0f },
        new[]{ 0.24f, 0.16f, 0.10f, 0.05f, 0f },
        0.40f, 0.07f, 0.010f, 0.18f);

    // Precinct 6 — tense minor: Bm procedural
    private static readonly Profile ProfPrecinct = MkProfile(
        new[]{ 61.7f, 92.5f, 123.5f, 184.9f, 0f },
        new[]{ 0.30f, 0.22f, 0.10f, 0.05f, 0f },
        0.22f, 0.09f, 0.030f, 0.21f);

    private static readonly Dictionary<RoomScene.RoomId, Profile> Profiles = new()
    {
        [RoomScene.RoomId.Apartment]         = ProfApartment,
        [RoomScene.RoomId.CarnivalRow]       = ProfCarnivalRow,
        [RoomScene.RoomId.Docklands]         = ProfDocklands,
        [RoomScene.RoomId.BlackRow]          = ProfBlackRow,
        [RoomScene.RoomId.Underneath]        = ProfUnderneath,
        [RoomScene.RoomId.Apothecary]        = ProfApothecary,
        [RoomScene.RoomId.TetterbyHotel]     = ProfTetterby,
        [RoomScene.RoomId.FinistereCrossing] = ProfFinistere,
        [RoomScene.RoomId.Precinct6]         = ProfPrecinct,
    };

    // ── SFX pool ──────────────────────────────────────────────
    private const int SfxPoolSize = 4;
    private readonly AudioStreamPlayer[] _sfxPool = new AudioStreamPlayer[SfxPoolSize];
    private readonly Dictionary<SfxType, AudioStreamWav> _sfxWav = new();

    // ── Runtime state ─────────────────────────────────────────
    private AudioStreamPlayer _player = null!;
    private AudioStreamGeneratorPlayback? _playback;

    private Profile _cur = Silent;
    private Profile _tgt = Silent;
    private float   _fadeT = 1f;   // 1 = fully at _tgt

    // Oscillator phases (one per MaxOsc slot)
    private readonly float[] _phase = new float[MaxOsc];

    // LFO phase
    private float _lfoPhase;

    // Pink noise state (Paul Kellett 3-stage filter)
    private float _nb0, _nb1, _nb2;

    // ── Lifecycle ─────────────────────────────────────────────
    public override void _Ready()
    {
        Instance = this;

        var gen = new AudioStreamGenerator();
        gen.MixRate     = SampleRate;
        gen.BufferLength = 0.2f;

        _player = new AudioStreamPlayer();
        _player.Stream   = gen;
        _player.VolumeDb = -4f;   // headroom; synthesis levels do the rest
        AddChild(_player);
        _player.Play();

        // SFX pool
        for (int i = 0; i < SfxPoolSize; i++)
        {
            _sfxPool[i] = new AudioStreamPlayer();
            _sfxPool[i].VolumeDb = -6f;
            AddChild(_sfxPool[i]);
        }

        // Pre-bake all SFX streams
        _sfxWav[SfxType.Hit]       = BakeHit();
        _sfxWav[SfxType.PlayerHit] = BakePlayerHit();
        _sfxWav[SfxType.LevelUp]   = BakeLevelUp();
        _sfxWav[SfxType.ItemUse]   = BakeItemUse();
    }

    public void PlaySfx(SfxType type)
    {
        if (!_sfxWav.TryGetValue(type, out var wav)) return;
        // Find a free or stopped player in the pool
        foreach (var p in _sfxPool)
        {
            if (!p.Playing)
            {
                p.Stream = wav;
                p.Play();
                return;
            }
        }
        // All busy — steal first
        _sfxPool[0].Stop();
        _sfxPool[0].Stream = wav;
        _sfxPool[0].Play();
    }

    // ── SFX bakers ────────────────────────────────────────────

    // Short noise burst + sine drop — enemy taking a hit
    private static AudioStreamWav BakeHit()
    {
        const int sr = SampleRate;
        int len = (int)(sr * 0.14f);
        var s = new short[len];
        var rng = new Random(1);
        for (int i = 0; i < len; i++)
        {
            float t   = (float)i / len;
            float env = Mathf.Pow(1f - t, 2.5f);
            float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
            float tone  = Mathf.Sin(Mathf.Tau * 220f * i / sr) * 0.35f;
            s[i] = (short)Mathf.Clamp((noise * 0.65f + tone) * env * 28000f, -32767, 32767);
        }
        return MakeWav(s, sr);
    }

    // Low thud — player taking damage
    private static AudioStreamWav BakePlayerHit()
    {
        const int sr = SampleRate;
        int len = (int)(sr * 0.18f);
        var s = new short[len];
        var rng = new Random(2);
        for (int i = 0; i < len; i++)
        {
            float t   = (float)i / len;
            float env = Mathf.Pow(1f - t, 2.0f);
            float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
            float tone  = Mathf.Sin(Mathf.Tau * 80f * i / sr) * 0.55f;
            s[i] = (short)Mathf.Clamp((noise * 0.35f + tone) * env * 28000f, -32767, 32767);
        }
        return MakeWav(s, sr);
    }

    // C4-E4-G4-C5 arpeggio — level up
    private static AudioStreamWav BakeLevelUp()
    {
        const int sr = SampleRate;
        float[] freqs = { 261.6f, 329.6f, 392f, 523.3f };
        int noteLen = (int)(sr * 0.10f);
        int len     = noteLen * freqs.Length + (int)(sr * 0.20f);
        var s       = new short[len];
        for (int n = 0; n < freqs.Length; n++)
        {
            int start = n * noteLen;
            for (int i = 0; i < noteLen * 2 && start + i < len; i++)
            {
                float t   = (float)i / (noteLen * 2);
                float env = i < noteLen ? (float)i / noteLen : Mathf.Pow(1f - (t - 0.5f) * 2f, 1.2f);
                float v   = Mathf.Sin(Mathf.Tau * freqs[n] * (start + i) / sr) * env * 22000f;
                s[start + i] = (short)Mathf.Clamp(s[start + i] + (int)v, -32767, 32767);
            }
        }
        return MakeWav(s, sr);
    }

    // Soft high chime — item used
    private static AudioStreamWav BakeItemUse()
    {
        const int sr = SampleRate;
        int len = (int)(sr * 0.30f);
        var s   = new short[len];
        float[] harmonics = { 880f, 1320f, 1760f };
        float[] hAmps     = { 0.55f, 0.25f, 0.12f };
        for (int i = 0; i < len; i++)
        {
            float t   = (float)i / len;
            float env = Mathf.Exp(-t * 9f);
            float v   = 0f;
            for (int h = 0; h < harmonics.Length; h++)
                v += Mathf.Sin(Mathf.Tau * harmonics[h] * i / sr) * hAmps[h];
            s[i] = (short)Mathf.Clamp(v * env * 26000f, -32767, 32767);
        }
        return MakeWav(s, sr);
    }

    private static AudioStreamWav MakeWav(short[] samples, int sampleRate)
    {
        var data = new byte[samples.Length * 2];
        for (int i = 0; i < samples.Length; i++)
        {
            data[i * 2]     = (byte)(samples[i] & 0xFF);
            data[i * 2 + 1] = (byte)((samples[i] >> 8) & 0xFF);
        }
        var wav = new AudioStreamWav();
        wav.Data      = data;
        wav.Format    = AudioStreamWav.FormatEnum.Format16Bits;
        wav.MixRate   = sampleRate;
        wav.Stereo    = false;
        return wav;
    }

    public override void _Process(double delta)
    {
        // Grab playback lazily (not available until first frame after Play())
        _playback ??= _player.GetStreamPlayback() as AudioStreamGeneratorPlayback;
        if (_playback == null) return;

        if (_fadeT < 1f)
            _fadeT = Mathf.Min(1f, _fadeT + (float)delta / FadeSeconds);

        FillBuffer();

        if (_fadeT >= 1f) _cur = _tgt;
    }

    public void SetRoom(RoomScene.RoomId id)
    {
        _tgt   = Profiles.TryGetValue(id, out var p) ? p : Silent;
        _fadeT = 0f;
    }

    // ── Synthesis ─────────────────────────────────────────────
    private void FillBuffer()
    {
        int frames = _playback!.GetFramesAvailable();
        float dt = 1f / SampleRate;

        for (int i = 0; i < frames; i++)
        {
            float t = _fadeT;   // local copy for this sample (close enough)

            // LFO
            float lfoHz  = Lerp(_cur.LfoHz,  _tgt.LfoHz,  t);
            float lfoDep = Lerp(_cur.LfoDep, _tgt.LfoDep, t);
            _lfoPhase += lfoHz * dt;
            if (_lfoPhase > 1f) _lfoPhase -= 1f;
            float lfo = 1f + Mathf.Sin(_lfoPhase * Mathf.Tau) * lfoDep;

            // Oscillators
            float sig = 0f;
            for (int o = 0; o < MaxOsc; o++)
            {
                float fC = _cur.Freqs[o], fT = _tgt.Freqs[o];
                float aC = _cur.Amps[o],  aT = _tgt.Amps[o];
                float freq = Lerp(fC, fT, t);
                float amp  = Lerp(aC, aT, t);
                if (amp < 0.0001f && freq < 0.1f) continue;

                _phase[o] += freq * dt;
                if (_phase[o] > 1f) _phase[o] -= 1f;
                sig += Mathf.Sin(_phase[o] * Mathf.Tau) * amp * lfo;
            }

            // Pink noise
            float noiseLevel = Lerp(_cur.Noise, _tgt.Noise, t);
            if (noiseLevel > 0f)
                sig += PinkNoise() * noiseLevel;

            // Volume
            float vol = Lerp(_cur.Vol, _tgt.Vol, t);
            sig *= vol;

            // Soft saturation to prevent harsh clipping
            sig = Mathf.Tanh(sig * 1.2f) / 1.2f;

            _playback.PushFrame(new Vector2(sig, sig));
        }
    }

    private float PinkNoise()
    {
        float w = GD.Randf() * 2f - 1f;
        _nb0 = _nb0 * 0.99886f + w * 0.0555179f;
        _nb1 = _nb1 * 0.99332f + w * 0.0750759f;
        _nb2 = _nb2 * 0.96900f + w * 0.1538520f;
        return Mathf.Clamp((_nb0 + _nb1 + _nb2 + w * 0.5362f) * 0.11f, -1f, 1f);
    }

    private static float Lerp(float a, float b, float t) => a + (b - a) * t;

    private static Profile MkProfile(float[] freqs, float[] amps,
                                     float lfoHz, float lfoDep, float noise, float vol)
    {
        // Ensure arrays are exactly MaxOsc long
        var f = new float[MaxOsc]; var a = new float[MaxOsc];
        for (int i = 0; i < MaxOsc; i++)
        {
            f[i] = i < freqs.Length ? freqs[i] : 0f;
            a[i] = i < amps.Length  ? amps[i]  : 0f;
        }
        return new Profile(f, a, lfoHz, lfoDep, noise, vol);
    }
}
