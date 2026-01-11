using System;
using System.Collections;

using UnityEngine;

namespace Mehmovic.Tools.Utility {
    public class CoroutineWrapper<T> : CoroutineWrapper {
        private readonly T _data;

        private CoroutineWrapper(
            MonoBehaviour mono,
            Func<IEnumerator> enumerator,
            T data
        ) : base(mono, enumerator) {
            _data = data;
        }

        public T GetData() => _data;

        static public CoroutineWrapper<T> Create(MonoBehaviour mono, Func<IEnumerator> enumerator, T data) {
            var wrapper = new CoroutineWrapper<T>(mono, enumerator, data);
            return wrapper;
        }

        static public CoroutineWrapper<T> Start(MonoBehaviour mono, Func<IEnumerator> enumerator, T data) {
            var wrapper = new CoroutineWrapper<T>(mono, enumerator, data);
            wrapper.Start();
            return wrapper;
        }
    }
}
