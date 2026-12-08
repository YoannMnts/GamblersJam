using System;
using System.Collections.Generic;
using Goblfin;
using UnityEngine;

namespace Project.Core.PoolObjectSysteme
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

        [SerializeField] private Transform spawner;
        private GameObject balls;

        private void Start()
        {
            var needed = new Dictionary<GameObject, int>();

            CountPrefabs(needed);

            foreach (var (prefab, count) in needed)
            {
                balls = prefab;
                PrefabPool.Prewarm(balls, Mathf.Min(count, maxPerPrefab));
            }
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
        
        public void SpawnerBille(float number)
        {
            GameObject obj = PrefabPool.Get(balls, spawner.position, spawner.rotation);
        }
    }
}