using System;

using UnityEngine;

public sealed class MonoTimer : MonoBehaviour {
    private enum StartMode { None, OnAwake, OnEnable, OnDisable, OnStart }

    [Header("Timer Setting")]
    [Tooltip("In seconds")]
    [SerializeField] private float timerTick;

    [Tooltip("Tick only one time")]
    [SerializeField] private bool singleShot;

    [Space]
    [Tooltip("Stop ticking while game paused")]
    [SerializeField] private bool stopTickOnGamePause;

    [Space]
    [SerializeField] private StartMode startMode;

    public UnityTimer UnityTimer { get; private set; }
    
    public event Action OnStart;
    public event Action OnTick;

    private void Awake() {
        UnityTimer = UnityTimer.Create(this);
        UnityTimer.OnStart += OnStart;
        UnityTimer.OnTick += OnTick;
        
        if (startMode == StartMode.OnAwake) StartTimer();
    }

    private void OnEnable() {
        if (startMode == StartMode.OnEnable) StartTimer();
    }

    private void OnDisable() {
        if (startMode == StartMode.OnDisable) StartTimer();
    }

    private void Start() {
        if (startMode == StartMode.OnStart) StartTimer();
    }

    private void OnDestroy() {
        UnityTimer.OnStart -= OnStart;
        UnityTimer.OnTick -= OnTick;
    }

    public MonoTimer StartTimer() {
        UnityTimer.SetTimerTick(timerTick).SetSingleShot(singleShot)
            .SetStopTickOnPause(stopTickOnGamePause)
            .StartTimer();
        return this;
    }

    public MonoTimer StartTimer(float newTimerTick) {
        UnityTimer.SetTimerTick(newTimerTick).SetSingleShot(singleShot)
            .SetStopTickOnPause(stopTickOnGamePause)
            .StartTimer();
        return this;
    }

    public MonoTimer Stop() {
        UnityTimer.Stop();
        return this;
    }

    public MonoTimer Pause() {
        UnityTimer.Pause();
        return this;
    }

    public MonoTimer Resume() {
        UnityTimer.Resume();
        return this;
    }
}
