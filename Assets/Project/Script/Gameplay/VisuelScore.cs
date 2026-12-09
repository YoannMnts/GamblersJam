using Project.Core;
using UnityEngine;

namespace Project.Gameplay
{
    public class VisuelScore : MonoBehaviour
    {
        [SerializeField] private TMPro.TextMeshProUGUI text;
        private ScoreManager scoreManager;
        
        private void  Awake()
        {
            scoreManager = FindAnyObjectByType<ScoreManager>();
        }

        private void OnEnable()
        {
            scoreManager.OnScoreChanged += UpdateScore;
        }
        
        private void OnDisable()
        {
            scoreManager.OnScoreChanged -= UpdateScore;
        }

        private void UpdateScore(int obj)
        {
            text.text = "Score: " + obj.ToString();
        }
    }
}
