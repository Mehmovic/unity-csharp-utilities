using System;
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
            var routine = this.CreateCoroutine(TestRoutine);
            routine.OnReady = () => Debug.Log($"[routine] On Ready {routine.IsReady()}");
            routine.OnStartRun = () => Debug.Log($"[routine] On Start {routine.IsStartRunning()}");
            routine.OnRestartRun = () => Debug.Log($"[routine] On Restart {routine.IsRestartRunning()}");
            routine.OnAnyRun = () => Debug.Log($"[routine] On Run {routine.IsRunning()}");
            routine.OnKill = () => Debug.Log($"[routine] On Kill {routine.IsKilled()}");
            routine.OnFinish = () => Debug.Log($"[routine] On Finished {routine.IsFinished()}");
            routine.OnComplete = () => Debug.Log($"[routine] On Completed {routine.IsCompleted()}");
            
            _coroutine = routine;
            Debug.Log($"[routine] IsReady: {_coroutine.IsReady()}, Finish: {_coroutine.IsFinished()}, Kill: {_coroutine.IsKilled()}, Running: {_coroutine.IsRunning()}");
            _coroutine.Start();
            Debug.Log($"[routine] IsReady: {_coroutine.IsReady()}, Finish: {_coroutine.IsFinished()}, Kill: {_coroutine.IsKilled()}, Running: {_coroutine.IsRunning()}");
        }
        
        if (Input.GetKeyDown(KeyCode.S) && _coroutine != null) {
            Debug.Log($"[routine] IsReady: {_coroutine.IsReady()}, Finish: {_coroutine.IsFinished()}, Kill: {_coroutine.IsKilled()}, Running: {_coroutine.IsRunning()}");
            _coroutine.Start();
            Debug.Log($"[routine] IsReady: {_coroutine.IsReady()}, Finish: {_coroutine.IsFinished()}, Kill: {_coroutine.IsKilled()}, Running: {_coroutine.IsRunning()}");
        }
        
        if (Input.GetKeyDown(KeyCode.K) && _coroutine != null) {
            Debug.Log($"[routine] IsReady: {_coroutine.IsReady()}, Finish: {_coroutine.IsFinished()}, Kill: {_coroutine.IsKilled()}, Running: {_coroutine.IsRunning()}");
            _coroutine.Kill();
            Debug.Log($"[routine] IsReady: {_coroutine.IsReady()}, Finish: {_coroutine.IsFinished()}, Kill: {_coroutine.IsKilled()}, Running: {_coroutine.IsRunning()}");
        }
        
        if (Input.GetKeyDown(KeyCode.R) && _coroutine != null) {
            Debug.Log($"[routine] IsReady: {_coroutine.IsReady()}, Finish: {_coroutine.IsFinished()}, Kill: {_coroutine.IsKilled()}, Running: {_coroutine.IsRunning()}");
            _coroutine.Restart();
            Debug.Log($"[routine] IsReady: {_coroutine.IsReady()}, Finish: {_coroutine.IsFinished()}, Kill: {_coroutine.IsKilled()}, Running: {_coroutine.IsRunning()}");
        }
    }

    static private IEnumerator TestRoutine() {
        Debug.Log("[SandboxCoroutineWrapper] Initial Coroutine");
        yield return null;
        Debug.Log("[SandboxCoroutineWrapper] Wait for 1 second");
        yield return new WaitForSeconds(1f);
        Debug.Log("[SandboxCoroutineWrapper] Do heavy work");
        yield return new WaitForSeconds(5f);
        Debug.Log("[SandboxCoroutineWrapper] End of Coroutine");
    }
}
