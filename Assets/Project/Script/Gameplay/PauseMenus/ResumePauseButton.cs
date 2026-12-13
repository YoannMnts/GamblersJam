using System;
using Helteix.Tools.Phases.Listeners;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Gameplay.PauseMenus
{
    [RequireComponent(typeof(Button))]
    public class ResumePauseButton : MonoPhaseListener<PausePhase>
    {
        private Button button;
        private PausePhase currentPause;

        private void Awake()
        {
            button = GetComponent<Button>();
        }

        protected override void OnPhaseBegin(PausePhase phase)
        {
            base.OnPhaseBegin(phase);
            
            currentPause = phase;
            button.onClick.AddListener(ResumePause);
        }

        protected override void OnPhaseEnd(PausePhase phase)
        {
            base.OnPhaseEnd(phase);
            
            button.onClick.RemoveListener(ResumePause);
            currentPause = null;
        }

        private void ResumePause()
        {
            currentPause?.SetResult(true);
        }
    }
}