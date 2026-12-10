using System;
using System.Collections.Generic;
using Project.Core.Bumper;
using Project.Gameplay;
using Sirenix.Utilities;
using UnityEngine;

namespace Project.Core
{

    public static class ScoreManager
    {
        public static int currentScore = 0;
        
        public static event Action<int> OnScoreChanged;
        
        public static void WinPoint(int winPoint)
        {
            currentScore += winPoint;
            OnScoreChanged?.Invoke(currentScore);
        }
    }
}