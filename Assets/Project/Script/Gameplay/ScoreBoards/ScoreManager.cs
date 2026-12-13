using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Project.Core
{

    
    public static partial class ScoreManager
    {
        [AutoStaticsCleanup]
        public static int currentScore;
        
        public static event Action<int> OnScoreChanged;
        public static event Action<int> OnWinPoint;
        
        public static void WinPoint(int winPoint)
        {
            currentScore += winPoint;
            OnScoreChanged?.Invoke(currentScore);
            OnWinPoint?.Invoke(winPoint);
        }
        
        public static void ResetScore() => currentScore = 0;
    }
}