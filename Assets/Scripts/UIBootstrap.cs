using System.Collections;

using UnityEngine;
using Bootstrap;

public class UIBootstrap : MonoBehaviour
{
    private IEnumerator Start() {
        // BootstrapSystem.OnStart += () => Debug.Log("BootstrapSystem OnStart");
        // BootstrapSystem.OnComplete += () => Debug.Log("BootstrapSystem OnComplete");
        //
        // BootstrapSystem.SuspendSceneLoadingExecution();
        // yield return new WaitForSeconds(1f);
        // BootstrapSystem.ContinueSceneLoadingExecution();
        yield return null;
    }
}