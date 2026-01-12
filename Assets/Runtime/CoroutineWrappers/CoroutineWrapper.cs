using System;
using System.Collections;

using UnityEngine;

namespace Mehmovic.Tools.Utility {
    public class CoroutineWrapper {
        static private uint _globalId;
        private enum State { Ready, Running, Killed, Finished }
        private readonly MonoBehaviour _mono;
        private readonly Func<IEnumerator> _enumeratorFunc;
        private readonly uint _id;

        private string _name;
        private Coroutine _coroutine;
        private State _state;
        private bool _isRestarting;

        public Action<CoroutineWrapper> OnReady { get; set; }
        public Action<CoroutineWrapper> OnStartRun { get; set; }
        public Action<CoroutineWrapper> OnRestartRun { get; set; }
        public Action<CoroutineWrapper> OnRun { get; set; }
        public Action<CoroutineWrapper> OnKill { get; set; }
        public Action<CoroutineWrapper> OnFinish { get; set; }
        public Action<CoroutineWrapper> OnComplete { get; set; }

        private CoroutineWrapper(MonoBehaviour mono, Func<IEnumerator> func) {
            _mono = mono ?? throw new ArgumentNullException(nameof(mono), "mono cannot be null");
            _enumeratorFunc = func ?? throw new ArgumentNullException(nameof(func), "enumeratorFunc cannot be null");
            _name = $"Coroutine id: {_id = _globalId++}";
        }

        public CoroutineWrapper SetName(string name) {
            _name = name == null ? _name : name == string.Empty
                    ? $"id: {_id}"
                    : $"{name} id: {_id}";
            return this;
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
            _isRestarting = false;
            return this;
        }

        public bool IsReady() => _state == State.Ready;
        public bool IsStartRunning() => !_isRestarting && _state == State.Running;
        public bool IsRestartRunning() => _isRestarting && _state == State.Running;
        public bool IsRunning() => _state == State.Running;
        public bool IsKilled() => _state == State.Killed;
        public bool IsFinished() => _state == State.Finished;
        public bool IsCompleted() => _state is State.Finished or State.Killed;

        public override string ToString() {
            if (IsReady()) return $"[{_name}] State: Ready"; 
            if (IsFinished()) return $"[{_name}] State: Finished";
            if (IsKilled()) return $"[{_name}] State: Killed";
            if (IsRunning()) return $"[{_name}] State: Running";
            throw new InvalidOperationException("State is not recognized.");
        }
        
        public string ToString(bool printAllStates) {
            return printAllStates
                ? $"[{_name}] Ready: {IsReady()}, Finish: {IsFinished()}, Kill: {IsKilled()}, Running: {IsRunning()}"
                : ToString();
        }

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
            OnKill?.Invoke(this);
            OnComplete?.Invoke(this);
            return this;
        }

        private IEnumerator InnerEnumerator(Func<IEnumerator> enumerator) {
            _state = State.Ready;
            OnReady?.Invoke(this);

            _state = State.Running;

            if (_isRestarting) OnRestartRun?.Invoke(this);
            else OnStartRun?.Invoke(this);

            OnRun?.Invoke(this);

            yield return enumerator.Invoke();

            if (IsCompleted()) yield break;

            _state = State.Finished;
            OnFinish?.Invoke(this);
            OnComplete?.Invoke(this);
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
