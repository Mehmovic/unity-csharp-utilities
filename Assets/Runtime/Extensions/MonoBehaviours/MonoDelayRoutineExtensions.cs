using System.Collections;
using System.Threading.Tasks;

using UnityEngine;

namespace Mehmovic.Tools.Utility {
    static public class MonoDelayRoutineExtensions {
        public enum DelayState { Unknown, Cancelled, Finished };
        
        static public Task UnityDelay(this MonoBehaviour monoBehaviour, float delayInSeconds) {
            return UnityDelayInternal(monoBehaviour, delayInSeconds, null);
        }

        static public Task<DelayState> UnityDelay(this MonoBehaviour monoBehaviour, float delayInSeconds, RoutineCancellation cancellation) {
            return UnityDelayInternal(monoBehaviour, delayInSeconds, cancellation);
        }

        static private Task<DelayState> UnityDelayInternal(MonoBehaviour monoBehaviour, float delayInSeconds, RoutineCancellation cancellation) {
            var tcs = new TaskCompletionSource<DelayState>();
            var routine = Routine.Create(monoBehaviour, () => RunTimerRoutine(tcs, delayInSeconds));

            if (cancellation is { IsCanceled: false }) {
                cancellation.OnCanceled += OnCanceled;
            }

            if (cancellation is { IsCanceled: true }) {
                tcs.TrySetResult(DelayState.Cancelled);
            } else {
                routine.Start();
            }

            return tcs.Task;

            void OnCanceled() {
                cancellation.OnCanceled -= OnCanceled;
                routine.Cancel();
                tcs.TrySetResult(DelayState.Cancelled);
            }

            static IEnumerator RunTimerRoutine(TaskCompletionSource<DelayState> tcs, float delayInSeconds) {
                yield return new WaitForSeconds(delayInSeconds);
                tcs.TrySetResult(DelayState.Finished);
            }
        }
    }
}
