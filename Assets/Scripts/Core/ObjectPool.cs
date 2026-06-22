using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlockStars
{
    /// <summary>Generic GameObject pool keyed by string. Factories build instances on demand.</summary>
    public class ObjectPool : MonoBehaviour
    {
        private class Bucket
        {
            public Func<GameObject> Factory;
            public readonly Stack<GameObject> Free = new Stack<GameObject>();
        }

        private readonly Dictionary<string, Bucket> _buckets = new Dictionary<string, Bucket>();

        public void Register(string key, Func<GameObject> factory, int prewarm = 0)
        {
            if (_buckets.ContainsKey(key)) return;
            var b = new Bucket { Factory = factory };
            _buckets[key] = b;
            for (int i = 0; i < prewarm; i++)
            {
                var go = factory();
                go.transform.SetParent(transform, false);
                go.SetActive(false);
                b.Free.Push(go);
            }
        }

        public GameObject Get(string key, Transform parent = null)
        {
            if (!_buckets.TryGetValue(key, out var b))
            {
                Debug.LogWarning($"[ObjectPool] No bucket '{key}'");
                return null;
            }
            GameObject go = b.Free.Count > 0 ? b.Free.Pop() : b.Factory();
            go.transform.SetParent(parent != null ? parent : transform, false);
            go.SetActive(true);
            return go;
        }

        public void Return(string key, GameObject go)
        {
            if (go == null) return;
            go.SetActive(false);
            go.transform.SetParent(transform, false);
            if (_buckets.TryGetValue(key, out var b)) b.Free.Push(go);
            else Destroy(go);
        }
    }
}
