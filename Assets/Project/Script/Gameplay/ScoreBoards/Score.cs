using Helteix.Tools.UI;
using TMPro;
using UnityEngine;

namespace Project.Core
{
    public class Score : MonoBehaviour
    {
        [field: SerializeField]
        public TMP_Text ScoreText { get; private set; }

        public void SyncUI(int current)
        {
            ScoreText.text = current.ToString();
        }

        public void ClearUI()
        {
            ScoreText.text = string.Empty;
        }
    }
}