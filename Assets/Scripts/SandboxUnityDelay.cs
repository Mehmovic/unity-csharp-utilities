using UnityEngine;
using Mehmovic.Tools.Utility;


public class SandboxUnityDelay : MonoBehaviour {
    private readonly CoroutineCancellation _cancellation = new CoroutineCancellation();

    private async void Start() {
        Debug.Log("[SandboxUnityDelay] Start");
        var delay = await this.UnityDelay(5f, _cancellation);
        Debug.Log($"[SandboxUnityDelay] DelayState: {delay.ToString()}");
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.Space)) {
            _cancellation.SafeCancel();
        }
        
        if (Input.GetKeyDown(KeyCode.LeftShift)) {
            _cancellation.Cancel();
        }
        
        if (Input.GetKeyDown(KeyCode.LeftControl)) {
            _cancellation.Cancel(() => Debug.Log($"[SandboxUnityDelay] Cancelled callback"));
        }
    }
}
