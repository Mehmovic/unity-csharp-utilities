using System;
using System.Collections;

using UnityEngine;

namespace Mehmovic.Tools.Utility {
    public class CoroutineWrapper {
        private readonly MonoBehaviour _mono;
        private readonly Func<IEnumerator> _enumeratorFunc;

        private Coroutine _coroutine;
        private bool _isKilled;
        private bool _isFinished;

        public Action OnStart {get; set; }
        public Action OnRestart {get; set; }
        public Action OnKill {get; set; }
        public Action OnFinish {get; set; }
        public Action OnComplete {get; set; }

        protected CoroutineWrapper(MonoBehaviour mono, Func<IEnumerator> func) {
            _mono = mono ?? throw new ArgumentNullException(nameof(mono), "mono cannot be null");
            _enumeratorFunc = func ?? throw new ArgumentNullException(nameof(func), "enumeratorFunc cannot be null");
        }

        public CoroutineWrapper Start() {
            if (_isKilled || _isFinished) throw new InvalidOperationException("The coroutine is already completed.");
            return Start(isRestarted: false);
        }

        public CoroutineWrapper Kill() {
            if (_isKilled || _isFinished) throw new InvalidOperationException("The coroutine is already completed.");
            return Kill(isRestarted: false);
        }
        
        public CoroutineWrapper KillSafe() {
            return Kill(isRestarted: false);
        }

        public CoroutineWrapper Restart() {
            OnRestart?.Invoke();
            Kill(isRestarted: true);
            _isKilled = false;
            _isFinished = false;
            Start(isRestarted: true);
            return this;
        }

        public bool IsKilled() => _isKilled;
        public bool IsFinished() => _isFinished;
        public bool IsCompleted() => _isFinished || _isKilled;
        
        private CoroutineWrapper Start(bool isRestarted) {
            _coroutine = _mono.StartCoroutine(InnerEnumerator(_enumeratorFunc, isRestarted));
            return this;
        }
        
        private CoroutineWrapper Kill(bool isRestarted) {
            if (_isKilled || _isFinished) return this;

            _isKilled = true;
            _mono.StopCoroutine(_coroutine);
            _coroutine = null;
            
            if (isRestarted) return this;
            
            OnKill?.Invoke();
            OnComplete?.Invoke();
            return this;
        }
        
        private IEnumerator InnerEnumerator(Func<IEnumerator> enumerator, bool isRestarted) {
            if (!isRestarted) OnStart?.Invoke();
            
            yield return enumerator.Invoke();
            
            if (_isKilled) yield break;
            
            _isFinished = true;
            
            OnFinish?.Invoke();
            OnComplete?.Invoke();
        }

        static public CoroutineWrapper Create(MonoBehaviour mono, Func<IEnumerator> enumerator) {
            return new CoroutineWrapper(mono, enumerator);
        }
        
        static public CoroutineWrapper Start(MonoBehaviour mono, Func<IEnumerator> enumerator) {
            return Create(mono, enumerator).Start();
        }
    }
}
