using System.Collections;

using Mehmovic.Tools.Utility;

using UnityEngine;

public class SandboxCoroutineWrapper : MonoBehaviour {

    private CoroutineWrapper _coroutine;
    
    private void Update() {
        if (Input.GetKeyDown(KeyCode.Space)) {
            this.RunCoroutine(TestRoutine);
        }
        
        if (Input.GetKeyDown(KeyCode.C)) {
            var routine = this.CreateCoroutine(TestRoutine).SetName("Test");
            routine.OnReady = (_) => Debug.Log($"[routine] On Ready {routine.IsReady()}");
            routine.OnStartRun = (_)  => Debug.Log($"[routine] On Start {routine.IsStartRunning()}");
            routine.OnRestartRun = (_)  => Debug.Log($"[routine] On Restart {routine.IsRestartRunning()}");
            routine.OnRun = (_)  => Debug.Log($"[routine] On Run {routine.IsRunning()}");
            routine.OnKill = (_)  => Debug.Log($"[routine] On Kill {routine.IsKilled()}");
            routine.OnFinish = (_)  => Debug.Log($"[routine] On Finished {routine.IsFinished()}");
            routine.OnComplete = (_)  => Debug.Log($"[routine] On Completed {routine.IsCompleted()}");
            
            _coroutine = routine;
            Debug.Log(_coroutine);
            _coroutine.Start();
            Debug.Log(_coroutine);
        }
        
        if (Input.GetKeyDown(KeyCode.S) && _coroutine != null) {
            Debug.Log(_coroutine);
            _coroutine.Start();
            Debug.Log(_coroutine);
        }
        
        if (Input.GetKeyDown(KeyCode.K) && _coroutine != null) {
            Debug.Log(_coroutine);
            _coroutine.Kill();
            Debug.Log(_coroutine);
        }
        
        if (Input.GetKeyDown(KeyCode.R) && _coroutine != null) {
            Debug.Log(_coroutine);
            _coroutine.Restart();
            Debug.Log(_coroutine);
        }
    }

    static private IEnumerator TestRoutine() {
        Debug.Log("[SandboxCoroutineWrapper] Initial Coroutine");
        yield return null;
        Debug.Log("[SandboxCoroutineWrapper] Do heavy work");
        yield return new WaitForSeconds(5f);
        Debug.Log("[SandboxCoroutineWrapper] End of Coroutine");
    }
}
