using System;
using System.Collections.Generic;
using Project.Core.Bumper;
using Project.Gameplay;
using Sirenix.Utilities;
using UnityEngine;

namespace Project.Core
{
    public class ScoreManager : MonoBehaviour
    {
        [SerializeField] private List<BumperRuntime> allBumpers;
        private int currentScore = 0;
        
        public event Action<int> OnScoreChanged;

        private void OnEnable()
        {
            foreach (var bumper in allBumpers)
                bumper.WinPoint += Winpoint;
        }

        private void OnDisable()
        {
            foreach (var bumper in allBumpers)
            {
                bumper.WinPoint -= Winpoint;
            }
        }

        private void Winpoint(int winPoint)
        {
            currentScore += winPoint;
            OnScoreChanged?.Invoke(currentScore);
        }
    }
}