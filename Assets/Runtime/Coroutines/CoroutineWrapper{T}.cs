using System;
using System.Collections;

using UnityEngine;

namespace Mehmovic.Tools.Utility {
    public class CoroutineWrapper<T> : CoroutineWrapper {
        private T _data;
        
        private CoroutineWrapper(MonoBehaviour mono, Func<IEnumerator> enumerator) 
            : base(mono, enumerator) { }
        
        public T GetData() => _data;
        
        static public CoroutineWrapper<T> Create(MonoBehaviour mono, Func<IEnumerator> enumerator, T data) {
            var wrapper = new CoroutineWrapper<T>(mono, enumerator) {
                _data = data
            };
            return wrapper;
        }
        
        static public CoroutineWrapper<T> Start(MonoBehaviour mono, Func<IEnumerator> enumerator, T data) {
            var wrapper = new CoroutineWrapper<T>(mono, enumerator) {
                _data = data
            };
            wrapper.Start();
            return wrapper;
        }
    }
}
