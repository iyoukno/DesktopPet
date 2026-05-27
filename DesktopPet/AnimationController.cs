using System;
using System.Windows;
using System.Windows.Threading;

namespace DesktopPet;

public enum PetState { Idle, Walking, Sitting, Waving, Happy }

public class AnimationController
{
    private readonly PetRenderer _pet;
    private readonly DispatcherTimer _timer;
    private readonly Random _rng = new();

    public PetState State { get; private set; } = PetState.Idle;
    public event Action<PetState>? StateChanged;

    // Animation state
    private double _time;
    private double _walkPhase;
    private double _walkX, _walkTargetX;
    private double _sitPhase; // 0=standing, 1=sitting
    private double _blinkTimer;
    private double _idleActionTimer;
    private double _wavePhase;
    private double _tailPhase;

    public double WalkX => _walkX;

    public AnimationController(PetRenderer pet)
    {
        _pet = pet;
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) }; // ~60fps
        _timer.Tick += OnTick;
    }

    public void Start() => _timer.Start();
    public void Stop() => _timer.Stop();

    public void SetState(PetState state)
    {
        if (State == state) return;
        State = state;
        StateChanged?.Invoke(state);
        ResetState();
    }

    private void ResetState()
    {
        switch (State)
        {
            case PetState.Walking:
                _walkPhase = 0;
                _walkTargetX = _rng.NextDouble() > 0.5 ? 60 : -60;
                _walkX = 0;
                break;
            case PetState.Sitting:
                _sitPhase = 0;
                break;
            case PetState.Waving:
                _wavePhase = 0;
                break;
            case PetState.Happy:
                _pet.SetEyeHappy();
                break;
        }
    }

    private void OnTick(object? sender, EventArgs e)
    {
        var dt = 0.016;
        _time += dt;
        _blinkTimer -= dt;
        _idleActionTimer -= dt;
        _tailPhase += dt * 4;

        // Tail wag (always active)
        _pet.SetTailWag(Math.Sin(_tailPhase) * 15);

        switch (State)
        {
            case PetState.Idle: UpdateIdle(dt); break;
            case PetState.Walking: UpdateWalking(dt); break;
            case PetState.Sitting: UpdateSitting(dt); break;
            case PetState.Waving: UpdateWaving(dt); break;
            case PetState.Happy: UpdateHappy(dt); break;
        }
    }

    private void UpdateIdle(double dt)
    {
        // Gentle breathing
        var breath = Math.Sin(_time * 2.5) * 0.02;
        _pet.SetBodySquash(1 + breath);
        _pet.SetBodyOffset(breath * -8);
        _pet.ResetEyes();

        // Blink occasionally
        if (_blinkTimer <= 0)
        {
            DoBlink();
            _blinkTimer = 2.5 + _rng.NextDouble() * 3;
        }

        // Random actions
        if (_idleActionTimer <= 0)
        {
            var action = _rng.Next(4);
            switch (action)
            {
                case 0: SetState(PetState.Sitting); return;
                case 1: SetState(PetState.Waving); return;
                case 2: SetState(PetState.Walking); return;
                case 3: SetState(PetState.Happy); return;
            }
            _idleActionTimer = 4 + _rng.NextDouble() * 6;
        }
    }

    private int _blinkFrames;
    private void DoBlink()
    {
        _blinkFrames = 0;
        var blinkTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(30) };
        blinkTimer.Tick += (s, e) =>
        {
            _blinkFrames++;
            var t = _blinkFrames / 8.0;
            if (t < 1) _pet.SetBlink(t);
            else if (t < 2) _pet.SetBlink(2 - t);
            else { _pet.SetBlink(0); blinkTimer.Stop(); }
        };
        blinkTimer.Start();
    }

    private void UpdateWalking(double dt)
    {
        _walkPhase += dt * 5;
        // Body bounce
        var bounce = Math.Abs(Math.Sin(_walkPhase)) * 3;
        _pet.SetBodyOffset(bounce);
        _pet.SetBodySquash(1 - Math.Sin(_walkPhase) * 0.03);

        // Move left/right
        var dir = _walkTargetX > 0 ? 1 : -1;
        _walkX += dir * dt * 80;

        if (Math.Abs(_walkX) >= Math.Abs(_walkTargetX))
        {
            _walkX = _walkTargetX;
            // Transition back to idle or sitting
            if (_rng.Next(3) == 0) SetState(PetState.Sitting);
            else SetState(PetState.Idle);
        }
    }

    private void UpdateSitting(double dt)
    {
        _sitPhase = Math.Min(1, _sitPhase + dt * 3);
        var t = _sitPhase;
        // Smooth sit-down animation
        _pet.SetBodySquash(1 + t * 0.15);
        _pet.SetBodyOffset(t * 10);
        _pet.ResetEyes();

        if (_sitPhase >= 1 && _blinkTimer <= 0)
        {
            _blinkTimer = 1.5 + _rng.NextDouble() * 2;
            DoBlink();
        }

        // Sit for a while then change
        if (_sitPhase >= 1 && _idleActionTimer <= 0)
        {
            if (_rng.Next(2) == 0) SetState(PetState.Idle);
            else SetState(PetState.Walking);
        }
        if (_sitPhase >= 1)
        {
            if (_idleActionTimer <= 0) _idleActionTimer = 3 + _rng.NextDouble() * 4;
        }
    }

    private void UpdateWaving(double dt)
    {
        _wavePhase += dt * 5;
        var waveAngle = Math.Sin(_wavePhase * 3) * 30 - 20;
        _pet.SetArmAngle(0, waveAngle);
        _pet.ResetEyes();

        if (_wavePhase > 2 * Math.PI)
        {
            _pet.SetArmAngle(0, 0);
            SetState(PetState.Happy);
        }
    }

    private void UpdateHappy(double dt)
    {
        _idleActionTimer -= dt;
        if (_idleActionTimer <= 0)
        {
            _pet.ResetEyes();
            SetState(PetState.Idle);
            _idleActionTimer = 4 + _rng.NextDouble() * 6;
        }
    }
}
