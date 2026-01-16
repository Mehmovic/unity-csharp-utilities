using System;
using System.Collections;

using UnityEngine;

public sealed class UnityTimer : ICloneable {
    public event Action OnTick;
    public event Action OnStart;

    private readonly MonoBehaviour _mono;
    private WaitForSecondsRealtime _waitForSecond;
    private Coroutine _timerRoutine;
    
    // timer specific configs
    private float _timerTick;
    private bool _isPaused;
    private bool _singleShot;
    private bool _stopTickOnGamePause = true;

    public UnityTimer(MonoBehaviour monoBehaviour) {
        _mono = monoBehaviour;
        SetTimerTick(1f);
    }

    public UnityTimer SetTimerTick(float newTick) {
        _timerTick = Mathf.Max(0f, newTick);
        return this;
    }

    public UnityTimer SetSingleShot(bool isSingleShot) {
        _singleShot = isSingleShot;
        return this;
    }

    public UnityTimer SetStopTickOnPause(bool stopTickOnGamePause) {
        _stopTickOnGamePause = stopTickOnGamePause;
        return this;
    }

    public UnityTimer AddOnStart(Action onStart) {
        OnStart += onStart;
        return this;
    }
    
    public UnityTimer AddOnTick(Action onTick) {
        OnTick += onTick;
        return this;
    }
    
    public UnityTimer RemoveOnStart(Action onStart) {
        OnStart -= onStart;
        return this;
    }
    
    public UnityTimer RemoveOnTick(Action onTick) {
        OnTick -= onTick;
        return this;
    }

    public UnityTimer StartTimer() {
        Stop();
        _waitForSecond = new WaitForSecondsRealtime(_timerTick);
        _timerRoutine = _mono.StartCoroutine(TimerRoutine());
        return this;
    }

    public UnityTimer StartTimer(float newTimerTick) {
        Stop();
        _waitForSecond = new WaitForSecondsRealtime(Mathf.Max(0f, newTimerTick));
        _timerRoutine = _mono.StartCoroutine(TimerRoutine());
        return this;
    }

    public UnityTimer Stop() {
        if (_timerRoutine != null) _mono.StopCoroutine(_timerRoutine);
        return this;
    }

    public UnityTimer Pause() {
        _isPaused = true;
        return this;
    }

    public UnityTimer Resume() {
        _isPaused = false;
        return this;
    }

    public UnityTimer Clone() {
        var timer = Create(_mono);
        timer._timerTick = _timerTick;
        timer._isPaused = _isPaused;
        timer._singleShot = _singleShot;
        timer._stopTickOnGamePause = _stopTickOnGamePause;
        return timer;
    }

    object ICloneable.Clone() {
        return Clone();
    }

    private IEnumerator TimerRoutine() {
        bool shouldInvokeStart = true;
        bool isSingleShot = _singleShot;

        while (true) {
            bool shouldPause = _isPaused || (_stopTickOnGamePause && Time.timeScale == 0f);
            if (shouldPause) { yield return null; } else {
                if (shouldInvokeStart) {
                    shouldInvokeStart = false;
                    OnStart?.Invoke();
                }
                yield return _waitForSecond;
                if (_isPaused) continue;
                OnTick?.Invoke();
                if (isSingleShot) { yield break; }
            }
        }
    }

    static public UnityTimer Create(MonoBehaviour monoBehaviour) {
        return new UnityTimer(monoBehaviour);
    }
}
