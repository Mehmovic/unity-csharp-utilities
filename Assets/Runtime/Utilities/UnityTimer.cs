using System;
using System.Collections;

using UnityEngine;

public sealed class UnityTimer {
    
    public event Action OnTick;
    public event Action OnStart;

    private readonly MonoBehaviour _mono;
    private WaitForSecondsRealtime _waitForSecond;
    private Coroutine _timerRoutine;
    private float _timerTick;
    private bool _isPaused;
    private bool _singleShot;
    private bool _stopTickOnGamePause;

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

    public UnityTimer StartTimer() {
        if (_timerRoutine != null) _mono.StopCoroutine(_timerRoutine);
        _waitForSecond = new WaitForSecondsRealtime(_timerTick);
        _timerRoutine = _mono.StartCoroutine(TimerRoutine());
        return this;
    }

    public UnityTimer StartTimer(float newTimerTick) {
        if (_timerRoutine != null) _mono.StopCoroutine(_timerRoutine);
        _waitForSecond = new WaitForSecondsRealtime(newTimerTick);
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
}
