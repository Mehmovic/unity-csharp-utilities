using System;
using System.Collections;

using UnityEngine;

namespace Mehmovic.Tools.Utility {
    static public class MonoCoroutineExtensions {
        static public Routine RunRoutine(this MonoBehaviour mono, Func<IEnumerator> enumerator) {
            return Routine.Start(mono, enumerator);
        }
        
        static public Routine CreateRoutine(this MonoBehaviour mono, Func<IEnumerator> enumerator) {
            return Routine.Create(mono, enumerator);
        }
    }
}
