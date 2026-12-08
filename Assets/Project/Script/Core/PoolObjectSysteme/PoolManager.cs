using System;
using System.Collections.Generic;
using UnityEngine;

namespace Goblfin
{
    public class PoolManager : MonoBehaviour
    {
        [Serializable]
        public struct PoolEntry
        {
            public GameObject prefab;
            public int count;
        }

        [Header("Scan")]
        [SerializeField] private int maxPerPrefab = 63;

        [Header("Prefabs")]
        [SerializeField] private List<PoolEntry> ballPrefabs = new();

        private void Start()
        {
            var needed = new Dictionary<GameObject, int>();

            CountPrefabs(needed);

            foreach (var (prefab, count) in needed)
                PrefabPool.Prewarm(prefab, Mathf.Min(count, maxPerPrefab));
        }

        private void CountPrefabs(Dictionary<GameObject, int> needed)
        {
            foreach (PoolEntry entry in ballPrefabs)
            {
                if (entry.prefab == null) continue;

                needed.TryGetValue(entry.prefab, out int current);
                needed[entry.prefab] = current + entry.count;
            }
        }
    }
}