using System;
using System.Collections;

using UnityEngine;

namespace Mehmovic.Tools.Utility {
    public class CoroutineWrapper {
        private readonly MonoBehaviour _mono;
        private readonly Func<IEnumerator> _enumerator;

        private object _data;
        private Coroutine _coroutine;
        private bool _stopped;

        public Action OnBeforeStart {get; set; }
        public Action OnAfterStart {get; set; }
        public Action OnBeforeStop {get; set; }
        public Action OnAfterStop {get; set; }

        protected CoroutineWrapper(MonoBehaviour mono, Func<IEnumerator> enumerator) {
            if (mono == null) throw new ArgumentNullException(nameof(mono), "mono cannot be null");

            _mono = mono;
            _enumerator = enumerator ?? throw new ArgumentNullException(nameof(enumerator), "enumerator cannot be null");
        }

        public CoroutineWrapper Start() {
            if (_stopped) throw new InvalidOperationException("The coroutine is already stopped.");
            OnBeforeStart?.Invoke();
            _coroutine = _mono.StartCoroutine(_enumerator.Invoke());
            OnAfterStart?.Invoke();
            return this;
        }

        private CoroutineWrapper Stop() {
            if (_stopped) return this;

            OnBeforeStop?.Invoke();
            _stopped = true;
            _mono.StopCoroutine(_coroutine);
            _coroutine = null;
            OnAfterStop?.Invoke();
            return this;
        }

        public CoroutineWrapper Kill() {
            return Stop();
        }

        public CoroutineWrapper Restart() {
            Stop();
            _stopped = false;
            Start();
            return this;
        }

        public bool IsStopped() => _stopped;

        static public CoroutineWrapper Create(MonoBehaviour mono, Func<IEnumerator> enumerator) {
            var wrapper = new CoroutineWrapper(mono, enumerator);
            return wrapper;
        }
        
        static public CoroutineWrapper Start(MonoBehaviour mono, Func<IEnumerator> enumerator) {
            var wrapper = new CoroutineWrapper(mono, enumerator);
            wrapper.Start();
            return wrapper;
        }
    }
}
