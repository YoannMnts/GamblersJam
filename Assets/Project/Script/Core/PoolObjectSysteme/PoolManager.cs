using System;
using System.Collections.Generic;
using Goblfin;
using UnityEngine;

namespace Project.Core.PoolObjectSysteme
{
    //hummm bon du coup c'est dommage le Pooling se fait pas en logique
    //stv on prendra le temps de lui refaire une fraisheur
    
    //msg après a voir vu le PrefabPool, il nous faudrait un PrefabPoolManager (lui)
    //et un PoolManager pour les objets logique
    //Il y a moyen de faire des trucs sympa avec ce script
    public class PoolManager : MonoBehaviour
    {
        [Serializable]
        public struct PoolEntry
        {
            public GameObject prefab;
            public int count;
        }

        //quand t'a des variable "SerializeField" passe les dans une data et passe la data a l'objet
        //c'est mille fois plus pratique pour modifier les valeurs et t'as que une variable dans l'objet
        [Header("Scan")]
        [SerializeField] private int maxPerPrefab = 63;

        [Header("Prefabs")]
        [SerializeField] private List<PoolEntry> ballPrefabs = new();

        [SerializeField] private Transform spawner;
        private GameObject balls;

        //fait le dans un Awake en vrai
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

                //comment tu peux TryGet alors que tu viens de creer le Dictionnaire ? ça passe jamais normalement
                needed.TryGetValue(entry.prefab, out int current);
                needed[entry.prefab] = current + entry.count;
            }
        }
        
        //tu l'utilise jamais ??? comment tu spawn du coup ?
        public void SpawnerBille(float number)
        {
            GameObject obj = PrefabPool.Get(balls, spawner.position, spawner.rotation);
        }
    }
}