using System;
using System.Collections;
using System.Threading.Tasks;

using UnityEngine;

namespace Mehmovic.Tools.Utility {
    public enum DelayState { Unknown, Cancelled, Finished };
    
    static public class MonoCoroutineExtensions {
        static public CoroutineWrapper RunCoroutine(this MonoBehaviour mono, Func<IEnumerator> enumerator) {
            return CoroutineWrapper.Start(mono, enumerator);
        }
        
        static public CoroutineWrapper CreateCoroutine(this MonoBehaviour mono, Func<IEnumerator> enumerator) {
            return CoroutineWrapper.Create(mono, enumerator);
        }
        
        static public Task UnityDelay(this MonoBehaviour monoBehaviour, float delayInSeconds) {
            return UnityDelayInternal(monoBehaviour, delayInSeconds, null);
        }
        
        static public Task<DelayState> UnityDelay(this MonoBehaviour monoBehaviour, float delayInSeconds, CoroutineCancellation cancellation) {
            return UnityDelayInternal(monoBehaviour, delayInSeconds, cancellation);
        }
        
        static private Task<DelayState> UnityDelayInternal(MonoBehaviour monoBehaviour, float delayInSeconds, CoroutineCancellation cancellation) {
            var tcs = new TaskCompletionSource<DelayState>();
            var wrapper = CoroutineWrapper.Create(monoBehaviour, () => RunTimerRoutine(tcs, delayInSeconds));
            
            if (cancellation is { IsCanceled: false }) {
                cancellation.OnCanceled += OnCanceled;
            }

            if (cancellation is { IsCanceled: true }) {
                tcs.TrySetResult(DelayState.Cancelled);
            } else {
                wrapper.Start();
            }

            return tcs.Task;

            void OnCanceled() {
                cancellation.OnCanceled -= OnCanceled;
                wrapper.Kill();
                tcs.TrySetResult(DelayState.Cancelled);
            }
            
            static IEnumerator RunTimerRoutine(TaskCompletionSource<DelayState> tcs, float delayInSeconds) {
                yield return new WaitForSeconds(delayInSeconds);
                tcs.TrySetResult(DelayState.Finished);
            }
        }
    }
}
