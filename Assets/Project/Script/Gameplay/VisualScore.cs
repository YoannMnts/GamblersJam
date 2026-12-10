using Project.Core;
using UnityEngine;

namespace Project.Gameplay
{
    public class VisualScore : MonoBehaviour
    {
        [SerializeField] private TMPro.TextMeshProUGUI text;

        private void OnEnable()
        {
            ScoreManager.OnScoreChanged += UpdateScore;
        }
        
        private void OnDisable()
        {
            ScoreManager.OnScoreChanged -= UpdateScore;
        }

        private void UpdateScore(int obj)
        {
            text.text = "Score: " + obj.ToString();
        }
    }
}
