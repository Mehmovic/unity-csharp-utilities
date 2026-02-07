using UnityEngine;

public class SandboxTimer : MonoBehaviour {

    [SerializeField] private MonoTimer timerAwake;
    [SerializeField] private MonoTimer timerEnable;
    [SerializeField] private MonoTimer timerStart;

    private UnityTimer _timer;
    
    private void Start() {
        timerAwake.OnStart += () => Debug.Log("[TimerAwake] OnStart");
        timerEnable.OnStart += () => Debug.Log("[TimerEnable] OnStart");
        timerStart.OnStart += () => Debug.Log("[TimerStart] OnStart");
        
        timerAwake.OnTick += () => Debug.Log("[TimerAwake] OnTick");
        timerEnable.OnTick += () => Debug.Log("[TimerEnable] OnTick");
        timerStart.OnTick += () => Debug.Log("[TimerStart] OnTick");
        
        timerAwake.gameObject.SetActive(true);
        timerEnable.gameObject.SetActive(true);
        timerStart.gameObject.SetActive(true);

        _timer = new UnityTimer(this);
        _timer.OnStart += () => Debug.Log("[UnityTimer] OnStart");
        _timer.OnTick += () => Debug.Log("[UnityTimer] OnTick");
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.Q)) {
            _timer.SetTimerTick(1f).StartTimer();
        }

        if (Input.GetKeyDown(KeyCode.W)) {
            _timer.Pause();
        }
        
        if (Input.GetKeyDown(KeyCode.E)) {
            _timer.Resume();
        }
        
        if (Input.GetKeyDown(KeyCode.R)) {
            _timer = _timer.SetTimerTick(2f).StartTimer();
        }
        
        if (Input.GetKeyDown(KeyCode.A)) {
            _timer = _timer.SetSingleShot(true).StartTimer();
        }
        
        if (Input.GetKeyDown(KeyCode.B)) {
            _timer = _timer.SetSingleShot(false).StartTimer();
        }
    }
}
