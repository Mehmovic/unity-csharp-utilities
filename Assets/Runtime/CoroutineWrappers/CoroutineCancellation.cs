using System;

namespace Mehmovic.Tools.Utility {
    public class CoroutineCancellation {
        public bool IsCanceled { get; private set; }

        public event Action OnCanceled; 

        public void Cancel() {
            if (IsCanceled) throw new OperationCanceledException("The coroutine was canceled.");
            IsCanceled = true;
            OnCanceled?.Invoke();
        }
        
        public void Cancel(Action onCanceled) {
            Cancel();
            onCanceled?.Invoke();
        }
    }
}
