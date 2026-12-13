using System;
using Helteix.Tools.Phases.Listeners;
using Project.Core.Contract;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Gameplay.MainMenus
{
    [RequireComponent(typeof(Button))]
    public class PlayButton : MonoPhaseListener<MainMenuPhase>
    {
        private Button button;
        private MainMenuPhase currentPhase;

        private void Awake()
        {
            button = GetComponent<Button>();
        }

        protected override void OnPhaseBegin(MainMenuPhase phase)
        {
            base.OnPhaseBegin(phase);
            
            currentPhase = phase;
            button.onClick.AddListener(PlayAction);
        }

        protected override void OnPhaseEnd(MainMenuPhase phase)
        {
            base.OnPhaseEnd(phase);
            
            button.onClick.RemoveListener(PlayAction);
            currentPhase = null;
        }

        private void PlayAction()
        {
            currentPhase?.SetResult(1);
        }
    }
}