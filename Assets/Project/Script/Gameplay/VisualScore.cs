using Project.Core;
using UnityEngine;

namespace Project.Gameplay
{
    public class VisualScore : MonoBehaviour
    {
        [SerializeField] private TMPro.TextMeshProUGUI text;
        //j'y ai penser que après avoir lu le script
        //mais vu qu'il sera static plus besoin de le referencé
        private ScoreManager scoreManager;
        
        private void  Awake()
        {
            //ça m'inquiete j'espere que tu fais ça uniquement prcq c'est une gameJame
            //sinon faut vraiment trouver d'autre moyen de le recuperer, meme en SerializeField ça serait mieux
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
