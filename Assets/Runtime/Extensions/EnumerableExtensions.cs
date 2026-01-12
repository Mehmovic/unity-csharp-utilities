using System;
using System.Collections.Generic;

namespace Mehmovic.Tools.Utility {
    static public class EnumerableExtensions {
        static public void ForEach<T>(this IEnumerable<T> source, Action<T> action) {
            foreach (var item in source)
                action.Invoke(item);
        }

        static public void ForEachOrBreak<T>(this IEnumerable<T> source, Func<T, bool> func) {
            foreach (var item in source) {
                bool result = func.Invoke(item);
                if (result) break;
            }
        }

        static public void SafeForEach<T>(this IEnumerable<T> source, Action<T> action) {
            source?.ForEach(action);
        }

        static public void SafeForEachOrBreak<T>(this IEnumerable<T> source, Func<T, bool> func) {
            source?.ForEachOrBreak(func);
        }
    }
}
