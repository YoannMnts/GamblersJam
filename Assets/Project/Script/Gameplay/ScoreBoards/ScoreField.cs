using System;
using System.Collections.Generic;
using Helteix.Tools.UI;
using UnityEngine;

namespace Project.Core
{
    public class ScoreField :MonoBehaviour
    {
        [SerializeField]
        private Score scorePrefab;

        public void Instantiate(IEnumerable<int> scoreList)
        {
            foreach (var amount in scoreList)
            {
                var instance = Instantiate(scorePrefab, transform);
                instance.SyncUI(amount);
            }
        }

        public void ClearUI()
        {
            foreach (Transform child in transform)
            {
                if(!child.TryGetComponent<Score>(out var score))
                    continue;
                
                score.ClearUI();
                Destroy(child.gameObject);
            }
        }
    }
}