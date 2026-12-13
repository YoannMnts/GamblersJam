using Helteix.Tools.Phases.Listeners;
using Project.Core.Contract;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Gameplay.MainMenus
{
    [RequireComponent(typeof(Button))]
    public class QuitButton : MonoPhaseListener<MainMenuPhase>
    {
        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();
        }

        protected override void OnPhaseBegin(MainMenuPhase phase)
        {
            base.OnPhaseBegin(phase);
            
            button.onClick.AddListener(QuitGame);
        }

        protected override void OnPhaseEnd(MainMenuPhase phase)
        {
            base.OnPhaseEnd(phase);
            
            button.onClick.RemoveListener(QuitGame);
        }

        private void QuitGame()
        {
            Application.Quit();
        }
    }
}