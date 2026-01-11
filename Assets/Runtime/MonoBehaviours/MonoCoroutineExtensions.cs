using System;
using System.Collections;
using System.Threading.Tasks;

using UnityEngine;

namespace Mehmovic.Tools.Utility {
    static public class MonoCoroutineExtensions {
        static public CoroutineWrapper StartMonoCoroutine(this MonoBehaviour mono, Func<IEnumerator> enumerator) {
            return CoroutineWrapper.Start(mono, enumerator);
        }
        
        static public Task UnityDelay(this MonoBehaviour monoBehaviour, float delayInSeconds) {
            var tcs = new TaskCompletionSource<TimerState>();
            var wrapper = CoroutineWrapper.Create(monoBehaviour, () => RunTimerRoutine(tcs, delayInSeconds));
            wrapper.Start();
            return tcs.Task;
            
            static IEnumerator RunTimerRoutine(TaskCompletionSource<TimerState> tcs, float delayInSeconds) {
                yield return new WaitForSeconds(delayInSeconds);
                tcs.TrySetResult(TimerState.Finished);
            }
        }
        
        static public Task<TimerState> UnityDelay(this MonoBehaviour monoBehaviour, float delayInSeconds, CoroutineCancellation cancellation) {
            var tcs = new TaskCompletionSource<TimerState>();
            var wrapper = CoroutineWrapper.Create(monoBehaviour, () => RunTimerRoutine(tcs, delayInSeconds));
            
            if (cancellation != null) {
                cancellation.OnCanceled += OnCanceled;
            }
            
            wrapper.Start();
            return tcs.Task;

            void OnCanceled() {
                cancellation.OnCanceled -= OnCanceled;
                wrapper.Kill();
                tcs.TrySetResult(TimerState.Cancelled);
            }
            
            static IEnumerator RunTimerRoutine(TaskCompletionSource<TimerState> tcs, float delayInSeconds) {
                yield return new WaitForSeconds(delayInSeconds);
                tcs.TrySetResult(TimerState.Finished);
            }
        }
    }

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
    
    public enum TimerState { Unknown, Cancelled, Finished };
}
