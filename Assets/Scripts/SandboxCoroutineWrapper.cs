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
            routine.OnStart = () => Debug.Log("[routine] On Start");
            routine.OnKill = () => Debug.Log("[routine] On Kill");
            routine.OnFinish = () => Debug.Log("[routine] On Finished");
            routine.OnComplete = () => Debug.Log("[routine] On Completed");
            routine.OnRestart = () => Debug.Log("[routine] On Restart");
            
            if (_coroutine != null)
                Debug.Log($"[coroutine State] Finish: {_coroutine.IsFinished()}, Kill: {_coroutine.IsKilled()}");
            
            _coroutine = routine;
            _coroutine.Start();
        }
        
        if (Input.GetKeyDown(KeyCode.K) && _coroutine != null) {
            _coroutine.Kill();
            //_coroutine = null;
        }
        
        if (Input.GetKeyDown(KeyCode.R) && _coroutine != null) {
            _coroutine.Restart();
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
