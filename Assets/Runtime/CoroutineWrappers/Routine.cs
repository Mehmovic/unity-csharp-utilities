using System;
using System.Collections;

using UnityEngine;

namespace Mehmovic.Tools.Utility {
    public interface IRoutine {
        Exception Exception { get; }
        bool IsCompleted();
        bool IsSuccess();
        bool IsFaulted();
        bool IsCanceled();
        IEnumerator AsEnumerator();
    }
    
    public sealed class Routine : IRoutine {
        private enum State { Ready, Running, Cancelled, Success, Faulted }

        static private uint _globalId;

        private readonly MonoBehaviour _mono;
        private readonly Func<IEnumerator> _enumeratorFunc;
        private readonly uint _id;

        private string _name;
        private int _numberOfInvocations = 1;
        private float _delayBetweenInvocations = 0f;
        private Coroutine _coroutine;
        private State _state;
        private bool _isRestartCalled;
        private bool _isRestarting;
        private bool _breakRepeatingOnException;
        private bool _executeInTryCatch;

        public Action<Routine> OnReady { get; set; }
        public Action<Routine> OnStartRun { get; set; }
        public Action<Routine> OnRestartRun { get; set; }
        public Action<Routine> OnRun { get; set; }
        public Action<Routine> OnSuccess { get; set; }
        public Action<Routine> OnException { get; set; }
        public Action<Routine> OnCancel { get; set; }
        public Action<Routine> OnComplete { get; set; }
        
        public Exception Exception { get; private set; }

        private Routine(MonoBehaviour mono, Func<IEnumerator> func) {
            _mono = mono ?? throw new ArgumentNullException(nameof(mono), "mono cannot be null");
            _enumeratorFunc = func ?? throw new ArgumentNullException(nameof(func), "enumeratorFunc cannot be null");
            _name = $"Coroutine id: {_id = _globalId++}";
        }

        public Routine SetName(string name) {
            _name = name == null ? _name : name == string.Empty
                    ? $"id: {_id}"
                    : $"{name} id: {_id}";
            return this;
        }

        public Routine SetRepeating(int repeating) {
            return SetRepeating(repeating, 0f);
        }

        public Routine SetRepeating(int repeating, float delay) {
            if (repeating < 1) throw new ArgumentOutOfRangeException(nameof(repeating), "repeating must be greater than 0");
            if (delay < 0f) throw new ArgumentOutOfRangeException(nameof(delay), "delay must be greater than or equal to 0");
            _numberOfInvocations = repeating;
            _delayBetweenInvocations = delay;
            return this;
        }

        public Routine SetBreakRepeatingOnException(bool breakRepeating) {
            _breakRepeatingOnException = breakRepeating;
            return this;
        }
        
        public Routine SetExecutionInTryCatch(bool executeInTryCatch) {
            _executeInTryCatch = executeInTryCatch;
            return this;
        }

        public Routine WrapExecutionInTryCatch() {
            _executeInTryCatch = true;
            return this;
        }
        
        public Routine UnwrapExecutionOutOfTryCatch() {
            _executeInTryCatch = false;
            return this;
        }

        public Routine SetOnReady(Action<Routine> onReady) {
            OnReady += onReady;
            return this;
        }
        
        public Routine SetStartRun(Action<Routine> onStartRun) {
            OnStartRun += onStartRun;
            return this;
        }
        
        public Routine SetOnRestartRun(Action<Routine> onRestartRun) {
            OnRestartRun += onRestartRun;
            return this;
        }
        
        public Routine SetOnRun(Action<Routine> onRun) {
            OnRun += onRun;
            return this;
        }
        
        public Routine SetOnSuccess(Action<Routine> onSuccess) {
            OnSuccess += onSuccess;
            return this;
        }
        
        public Routine SetOnException(Action<Routine> onException) {
            OnException += onException;
            return this;
        }
        
        public Routine SetOnCancel(Action<Routine> onCancel) {
            OnCancel += onCancel;
            return this;
        }
        
        public Routine SetOnComplete(Action<Routine> onComplete) {
            OnComplete += onComplete;
            return this;
        }

        public IEnumerator AsEnumerator() {
            return _enumeratorFunc.Invoke();
        }

        public Routine Start() {
            if (!IsReady()) throw new InvalidOperationException("The coroutine is already running or completed.");
            return StartInternal();
        }

        public Routine Cancel() {
            if (IsCompleted()) throw new InvalidOperationException("The coroutine is already completed.");
            return CancelInternal();
        }

        public Routine CancelSafe() {
            return CancelInternal();
        }

        public Routine Restart() {
            _isRestartCalled = true;
            _isRestarting = true;
            CancelInternal();
            StartInternal();
            _isRestarting = false;
            return this;
        }

        public bool IsReady() => _state == State.Ready;
        public bool IsStartRunning() => _state == State.Running && !_isRestartCalled;
        public bool IsRestartRunning() => _state == State.Running && _isRestartCalled;
        public bool IsRunning() => _state == State.Running;
        public bool IsSuccess() => _state == State.Success;
        public bool IsFaulted() => _state == State.Faulted;
        public bool IsCanceled() => _state == State.Cancelled;
        public bool IsCompleted() => _state is State.Success or State.Cancelled or State.Faulted;

        public override string ToString() {
            if (IsReady()) return $"[{_name}] State: Ready";
            if (IsSuccess()) return $"[{_name}] State: Success";
            if (IsCanceled()) return $"[{_name}] State: Cancelled";
            if (IsRunning()) return $"[{_name}] State: Running";
            if (IsFaulted()) return $"[{_name}] State: Faulted";
            throw new InvalidOperationException("State is not recognized.");
        }

        public string ToString(bool pretty) {
            return pretty
                ? $"[{_name}] Ready: {IsReady()},  Running: {IsRunning()}, Success: {IsSuccess()}, Cancel: {IsCanceled()}, Fault: {IsFaulted()}"
                : ToString();
        }

        private Routine StartInternal() {
            _coroutine = _mono.StartCoroutine(InnerEnumerator(_enumeratorFunc));
            return this;
        }

        private Routine CancelInternal() {
            if (IsCompleted()) return this;

            _mono.StopCoroutine(_coroutine);
            _coroutine = null;

            if (_isRestarting) return this;

            _state = State.Cancelled;
            OnCancel?.Invoke(this);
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

            var wait = _delayBetweenInvocations > 0f ? new WaitForSeconds(_delayBetweenInvocations) : null;
            
            for (int i = 0; i < _numberOfInvocations; i++) {
                if (_executeInTryCatch) {
                    yield return EnumerateWithTryCatch(enumerator);
                    if (_breakRepeatingOnException && IsFaulted()) yield break;
                }
                else yield return enumerator.Invoke();

                if (wait != null) yield return wait;
            }

            if (IsCompleted()) yield break;

            _state = State.Success;
            OnSuccess?.Invoke(this);
            OnComplete?.Invoke(this);
            _coroutine = null;
        }

        private IEnumerator EnumerateWithTryCatch(Func<IEnumerator> enumerator) {
            var enumeration = enumerator.Invoke();

            enumerationLoop:
            (object ret, bool moveNext) = DoEnumerate(enumeration);
            if (moveNext) {
                yield return ret;
                goto enumerationLoop; 
            }
            
            if (ret is Exception e) {
                _state = State.Faulted;
                Exception = e;
                OnException?.Invoke(this);
                OnComplete?.Invoke(this);
            }

            yield break;

            static (object ret, bool moveNext) DoEnumerate(IEnumerator enumeration) {
                try {
                    bool next = enumeration.MoveNext();
                    return next ? (enumeration.Current, true) : (null, false);
                } catch (Exception e) {
                    return (e, false);
                }
            }
        }

        static public Routine Create(MonoBehaviour mono, Func<IEnumerator> enumerator) {
            return new Routine(mono, enumerator);
        }

        static public Routine Start(MonoBehaviour mono, Func<IEnumerator> enumerator) {
            return Create(mono, enumerator).Start();
        }
    }
}
