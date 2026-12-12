using System;

namespace Project.Core
{

    public static class ScoreManager
    {
        public static int currentScore = 0;
        
        public static event Action<int> OnScoreChanged;
        public static event Action<int> OnWinPoint;
        
        public static void WinPoint(int winPoint)
        {
            currentScore += winPoint;
            OnScoreChanged?.Invoke(currentScore);
            OnWinPoint?.Invoke(winPoint);
            
        }
        
    }
}