using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Core
{
    public class ScoreBoard : MonoBehaviour
    {
        [SerializeField]
        private ScoreField scoreField;

        private List<int> scoreList = new List<int>();

        private void OnEnable()
        {
            ScoreManager.OnWinPoint += OnWinningPoint;
        }

        private void OnDisable()
        {
            ScoreManager.OnWinPoint -= OnWinningPoint;
        }

        private void OnWinningPoint(int amount)
        {
            scoreList.Add(amount);
            var reverse = new List<int>(scoreList);
            reverse.Reverse();
            if (scoreList.Count > 5)
            {
                scoreList.Clear();
                scoreField.ClearUI();
            }
            scoreField.Instantiate(reverse);
        }
    }
}