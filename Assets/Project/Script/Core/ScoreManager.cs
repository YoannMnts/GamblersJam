using System;
using System.Collections.Generic;
using Project.Core.Bumper;
using Project.Gameplay;
using Sirenix.Utilities;
using UnityEngine;

namespace Project.Core
{
    //passe le static et juste dans la logique des bumpers tu appel ScoreManager.WinPoint
    //CurrentPoint peut etre public, il y aura surement des trucs qui l'utiliseront
    public class ScoreManager : MonoBehaviour
    {
        //a enelever
        [SerializeField] private List<BumperRuntime> allBumpers;
        //static + public (get privet set)
        private int currentScore = 0;
        
        public event Action<int> OnScoreChanged;

        //a enelever
        private void OnEnable()
        {
            foreach (var bumper in allBumpers)
                bumper.WinPoint += WinPoint;
        }

        //a enelever
        private void OnDisable()
        {
            foreach (var bumper in allBumpers)
            {
                bumper.WinPoint -= WinPoint;
            }
        }

        //public static
        private void WinPoint(int winPoint)
        {
            currentScore += winPoint;
            OnScoreChanged?.Invoke(currentScore);
        }
    }
}