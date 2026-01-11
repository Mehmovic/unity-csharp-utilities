using System;
using System.Collections;

using UnityEngine;

namespace Mehmovic.Tools.Utility {
    public class CoroutineWrapper {
        private enum State { Ready, Running, Killed, Finished }
        private readonly MonoBehaviour _mono;
        private readonly Func<IEnumerator> _enumeratorFunc;

        private Coroutine _coroutine;
        private State _state;
        private bool _isRestarting;

        public Action OnReady { get; set; }
        public Action OnStartRun { get; set; }
        public Action OnRestartRun { get; set; }
        public Action OnAnyRun { get; set; }
        public Action OnKill { get; set; }
        public Action OnFinish { get; set; }
        public Action OnComplete { get; set; }

        protected CoroutineWrapper(MonoBehaviour mono, Func<IEnumerator> func) {
            _mono = mono ?? throw new ArgumentNullException(nameof(mono), "mono cannot be null");
            _enumeratorFunc = func ?? throw new ArgumentNullException(nameof(func), "enumeratorFunc cannot be null");
        }

        public CoroutineWrapper Start() {
            if (!IsReady()) throw new InvalidOperationException("The coroutine is already running or completed.");
            return StartInternal();
        }

        public CoroutineWrapper Kill() {
            if (IsCompleted()) throw new InvalidOperationException("The coroutine is already completed.");
            return KillInternal();
        }

        public CoroutineWrapper KillSafe() {
            return KillInternal();
        }

        public CoroutineWrapper Restart() {
            _isRestarting = true;
            KillInternal();
            StartInternal();
            return this;
        }

        public bool IsReady() => _state == State.Ready;
        public bool IsStartRunning() => !_isRestarting && _state == State.Running;
        public bool IsRestartRunning() => _isRestarting && _state == State.Running;
        public bool IsRunning() => _state == State.Running;
        public bool IsKilled() => _state == State.Killed;
        public bool IsFinished() => _state == State.Finished;
        public bool IsCompleted() => _state is State.Finished or State.Killed;

        private CoroutineWrapper StartInternal() {
            _coroutine = _mono.StartCoroutine(InnerEnumerator(_enumeratorFunc));
            return this;
        }

        private CoroutineWrapper KillInternal() {
            if (IsCompleted()) return this;

            _mono.StopCoroutine(_coroutine);
            _coroutine = null;

            if (_isRestarting) return this;

            _state = State.Killed;
            OnKill?.Invoke();
            OnComplete?.Invoke();
            return this;
        }

        private IEnumerator InnerEnumerator(Func<IEnumerator> enumerator) {
            _state = State.Ready;
            OnReady?.Invoke();

            _state = State.Running;

            if (_isRestarting) OnRestartRun?.Invoke();
            else OnStartRun?.Invoke();

            OnAnyRun?.Invoke();

            yield return enumerator.Invoke();

            if (IsCompleted()) yield break;

            _state = State.Finished;
            OnFinish?.Invoke();
            OnComplete?.Invoke();
            _coroutine = null;
        }

        static public CoroutineWrapper Create(MonoBehaviour mono, Func<IEnumerator> enumerator) {
            return new CoroutineWrapper(mono, enumerator);
        }

        static public CoroutineWrapper Start(MonoBehaviour mono, Func<IEnumerator> enumerator) {
            return Create(mono, enumerator).Start();
        }
    }
}
