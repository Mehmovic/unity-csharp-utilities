using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.Mehmovic.Tools {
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
        
        static public bool HasElement<T>(this IEnumerable<T> enumerable) {
            return enumerable != null && enumerable.Any();
        }

        static public bool HasElement<T>(this T list) where T : IList {
            return list != null && list.Count > 0;
        }

        static public bool HasElement<T>(this T[] list) {
            return list is { Length: > 0 };
        }

        static public void SafeAddRange<T>(this List<T> list, IEnumerable<T> newListToAdd) {
            if (newListToAdd == null) return ;
            IEnumerable<T> listToAdd = newListToAdd as T[] ?? newListToAdd.ToArray();
            if (!listToAdd.Any()) { return; }
            list.AddRange(listToAdd);
        }
    }
}
