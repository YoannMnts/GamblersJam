using System;
using System.Collections.Generic;
using Goblfin;
using UnityEngine;

namespace Project.Core.PoolObjectSysteme
{
    public class PoolManager : MonoBehaviour
    {
        private Dictionary<Type, List<GameObject>> pools = new ();
        
        [SerializeField] private Transform spawner;
        
        public GameObject SpawnerBall(Type type, GameObject prefab,  int count = 64)
        {
            if (!pools.TryGetValue(type, out _))
            {
                PrefabPool.Prewarm(prefab, 64);
                pools.Add(type, new List<GameObject>());
            }
            
            return PrefabPool.Get(prefab, spawner.position, spawner.rotation);
        }
    }
}