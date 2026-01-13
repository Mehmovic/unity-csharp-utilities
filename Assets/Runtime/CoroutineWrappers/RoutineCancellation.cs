using System;

namespace UnityEngine.Mehmovic.Tools {
    public class RoutineCancellation {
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

        public void SafeCancel() {
            if (IsCanceled) return;
            IsCanceled = true;
            OnCanceled?.Invoke();
        }

        public void SafeCancel(Action onCanceled) {
            if (IsCanceled) return;
            SafeCancel();
            onCanceled?.Invoke();
        }
    }
}
