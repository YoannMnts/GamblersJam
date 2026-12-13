using System;
using Helteix.Tools.Phases;
using Helteix.Tools.Phases.Listeners;
using Project.Core.Contract;
using UnityEngine;
using UnityEngine.Serialization;

namespace Project.Gameplay.PauseMenus
{
    public class PauseMenu : MonoPhaseListener<PausePhase>
    {
        [SerializeField]
        private CanvasGroup canvasGroup;

        private PausePhase currentPause;

        protected override void OnEnable()
        {
            base.OnEnable();
            InputManager.OnPauseButtonPressed += PauseRequire;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            InputManager.OnPauseButtonPressed -= PauseRequire;
        }

        private void PauseRequire()
        {
            if (currentPause != null)
            {
                Debug.Log("currentPause is not null");
                currentPause.SetResult(false);
                currentPause = null;
                return;
            }
            
            Debug.Log("currentPause is null");
            currentPause = new PausePhase();
            currentPause.RunAndForget();
        }

        private void Awake()
        {
            canvasGroup.Hide();
        }

        protected override void OnPhaseBegin(PausePhase phase)
        {
            base.OnPhaseBegin(phase);
            
            canvasGroup.Show();
        }

        protected override void OnPhaseEnd(PausePhase phase)
        {
            base.OnPhaseEnd(phase);
            canvasGroup.Hide();
        }
    }
}