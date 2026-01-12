using System;
using System.Collections;

using Mehmovic.Tools.Utility;

using UnityEngine;

public class SandboxCoroutineWrapper : MonoBehaviour {

    private Routine _coroutine;
    private Routine _repeatingCoroutine;
    
    private void Update() {
        if (Input.GetKeyDown(KeyCode.Space)) {
            this.RunRoutine(TestRoutine);
        }
        
        if (Input.GetKeyDown(KeyCode.T)) {
            var cor = this.CreateRoutine(TestRoutineException)
                .SetOnException((r) => Debug.Log(r.Exception.Message))
                .Start();
            Debug.Log(cor);
        }

        if (Input.GetKeyDown(KeyCode.Q)) {
            _repeatingCoroutine = this.CreateRoutine(TestRepeatingRoutine)
                .SetRepeating(3, .5f)
                .SetOnRestartRun((_) => _count = 0)
                .SetOnComplete((_) => _count = 0)
                .Start();
            _repeatingCoroutine.OnRestartRun += (_) => Debug.Log("[repeating routine] OnRestartRun");
        }

        if (Input.GetKeyDown(KeyCode.W) && _repeatingCoroutine != null) {
            _repeatingCoroutine.Cancel();
        }
        
        if (Input.GetKeyDown(KeyCode.E) && _repeatingCoroutine != null) {
            _repeatingCoroutine.Restart();
        }

        if (Input.GetKeyDown(KeyCode.C)) {
            var routine = this.CreateRoutine(TestRoutine).SetName("Test");
            routine.OnReady = (_) => Debug.Log($"[routine] On Ready {routine.IsReady()}");
            routine.OnStartRun = (_)  => Debug.Log($"[routine] On Start {routine.IsStartRunning()}");
            routine.OnRestartRun = (_)  => Debug.Log($"[routine] On Restart {routine.IsRestartRunning()}");
            routine.OnRun = (_)  => Debug.Log($"[routine] On Run {routine.IsRunning()}");
            routine.OnCancel = (_)  => Debug.Log($"[routine] On Kill {routine.IsCanceled()}");
            routine.OnSuccess = (_)  => Debug.Log($"[routine] On Finished {routine.IsSuccess()}");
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
            _coroutine.Cancel();
            Debug.Log(_coroutine);
        }
        
        if (Input.GetKeyDown(KeyCode.R) && _coroutine != null) {
            Debug.Log(_coroutine);
            _coroutine.Restart();
            Debug.Log(_coroutine);
        }
    }

    static private IEnumerator TestRoutine() {
        Debug.Log("[Test] Initial Coroutine");
        yield return null;
        Debug.Log("[Test] Do heavy work");
        yield return new WaitForSeconds(5f);
        Debug.Log("[Test] End of Coroutine");
    }
    
    static private IEnumerator TestRoutineException() {
        yield return null;
        throw new Exception("[Exception] Exception thrown in the coroutine");
    }

    private int _count = 0;
    private IEnumerator TestRepeatingRoutine() {
        yield return null;
        Debug.Log($"[TestRepeating] called {_count++}");
    }
}
