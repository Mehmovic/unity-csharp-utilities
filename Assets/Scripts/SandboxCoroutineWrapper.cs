using System;
using System.Collections;
using System.Diagnostics;

using Mehmovic.Tools.Utility;

using UnityEngine;

using Debug = UnityEngine.Debug;

public class SandboxCoroutineWrapper : MonoBehaviour {

    private Routine _routine;
    private Routine _repeatingCoroutine;
    private Routine _exceptionCoroutine;
    
    private void Update() {
        TestRoutineUpdate();
        TestRepeatingRoutineUpdate();
        TestRoutineExceptionUpdate();
    }
    
    private void TestRoutineUpdate() {
        if (Input.GetKeyDown(KeyCode.Q)) {
            _routine = this.CreateRoutine(TestRoutine).SetName("Test");
            _routine.OnReady = (_) => Debug.Log($"[routine] On Ready {_routine.IsReady()}");
            _routine.OnStartRun = (_)  => Debug.Log($"[routine] On Start {_routine.IsStartRunning()}");
            _routine.OnRestartRun = (_)  => Debug.Log($"[routine] On Restart {_routine.IsRestartRunning()}");
            _routine.OnRun = (_)  => Debug.Log($"[routine] On Run {_routine.IsRunning()}");
            _routine.OnCancel = (_)  => Debug.Log($"[routine] On Kill {_routine.IsCanceled()}");
            _routine.OnSuccess = (_)  => Debug.Log($"[routine] On Finished {_routine.IsSuccess()}");
            _routine.OnComplete = (_)  => Debug.Log($"[routine] On Completed {_routine.IsCompleted()}");
            
            Debug.Log(_routine);
            _routine.Start();
            Debug.Log(_routine);
        }
        
        if (Input.GetKeyDown(KeyCode.W) && _routine != null) {
            Debug.Log(_routine);
            _routine.Start(); // throws exception
            Debug.Log(_routine);
        }
        
        if (Input.GetKeyDown(KeyCode.E) && _routine != null) {
            Debug.Log(_routine);
            _routine.Cancel();
            Debug.Log(_routine);
        }

        if (Input.GetKeyDown(KeyCode.R) && _routine != null) {
            Debug.Log(_routine);
            _routine.Restart();
            Debug.Log(_routine);
        }
    }
    
    private void TestRepeatingRoutineUpdate() {
        if (Input.GetKeyDown(KeyCode.A)) {
            _repeatingCoroutine = this.CreateRoutine(TestRepeatingRoutine)
                .SetRepeating(3, .5f)
                .SetOnRestartRun((_) => _count = 0)
                .SetOnComplete((_) => _count = 0)
                .Start();
            _repeatingCoroutine.OnRestartRun += (_) => Debug.Log("[repeating routine] OnRestartRun");
            Debug.Log(_repeatingCoroutine);
        }
        
        if (Input.GetKeyDown(KeyCode.S) && _repeatingCoroutine != null) {
            _repeatingCoroutine.Cancel();
            Debug.Log(_repeatingCoroutine);
        }

        if (Input.GetKeyDown(KeyCode.D) && _repeatingCoroutine != null) {
            _repeatingCoroutine.Restart();
            Debug.Log(_repeatingCoroutine);
        }
    }

    private void TestRoutineExceptionUpdate() {
        if (Input.GetKeyDown(KeyCode.Z)) {
            _exceptionCoroutine = this.CreateRoutine(TestRoutineException)
                .WrapInTryCatch()
                .SetOnException((r) => Debug.Log(r.Exception.Message))
                .Start();
            Debug.Log(_exceptionCoroutine);
        }
        
        if (Input.GetKeyDown(KeyCode.X) && _exceptionCoroutine != null) {
            _exceptionCoroutine = _exceptionCoroutine.Cancel();
            Debug.Log(_exceptionCoroutine);
        }
        
        if (Input.GetKeyDown(KeyCode.C) && _exceptionCoroutine != null) {
            _exceptionCoroutine = _exceptionCoroutine.UnwrapOfTryCatch().Restart();
            Debug.Log(_exceptionCoroutine);
        }
    }

    static private IEnumerator TestRoutine() {
        Debug.Log("[Test] Initial Coroutine");
        yield return null;
        var stopwatch = Stopwatch.StartNew();
        yield return new WaitForSeconds(.5f);
        stopwatch.Stop();
        Debug.Log("[Test] Do heavy work" + stopwatch.Elapsed);
        
        stopwatch.Restart();
        yield return new WaitForSeconds(1.2f);
        stopwatch.Stop();
        Debug.Log("[Test] Do heavy work" + stopwatch.Elapsed);
        
        stopwatch.Restart();
        yield return new WaitForSeconds(0.05f);
        stopwatch.Stop();
        Debug.Log("[Test] Do heavy work" + stopwatch.Elapsed);
        
        stopwatch.Restart();
        yield return new WaitForSeconds(2.5f);
        stopwatch.Stop();
        Debug.Log("[Test] Do heavy work" + stopwatch.Elapsed);
        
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
