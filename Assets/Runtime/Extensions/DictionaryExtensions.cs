using System;
using System.Collections.Generic;

namespace Mehmovic.Tools.Utility {
    static public class DictionaryExtensions {
        static public void AddRangeOverride<TKey, TValue>(this IDictionary<TKey, TValue> dic, in Dictionary<TKey, TValue> dicToAdd) {
            dicToAdd.ForEach(x => dic[x.Key] = x.Value);
        }

        static public void AddRangeNewOnly<TKey, TValue>(this IDictionary<TKey, TValue> dic, IDictionary<TKey, TValue> dicToAdd) {
            dicToAdd.ForEach(
                x => {
                    if (!dic.ContainsKey(x.Key)) dic.Add(x.Key, x.Value);
                }
            );
        }

        static public void AddRange<TKey, TValue>(this IDictionary<TKey, TValue> dic, IDictionary<TKey, TValue> dicToAdd) {
            dicToAdd.ForEach(x => dic.Add(x.Key, x.Value));
        }

        static public bool ContainsKeys<TKey, TValue>(this IDictionary<TKey, TValue> dic, IEnumerable<TKey> keys) {
            bool result = false;
            keys.ForEachOrBreak(
                (x) => {
                    result = dic.ContainsKey(x);
                    return result;
                }
            );
            return result;
        }

        static public TValue GetValueOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> dic, TKey key) {
            return dic.TryGetValue(key, out var value) ? value : default;
        }

        static public TValue GetValueOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> dic, TKey key, TValue defaultValue) {
            return dic.TryGetValue(key, out var value) ? value : defaultValue;
        }

        static public Dictionary<TKey, TValue> Clone<TKey, TValue>(this IDictionary<TKey, TValue> dic) {
            return dic == null ? new Dictionary<TKey, TValue>() : new Dictionary<TKey, TValue>(dic);
        }
    }
}
