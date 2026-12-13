using System;
using Helteix.Tools.Phases;
using Helteix.Tools.Phases.Listeners;
using Project.Core.Contract;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project.Gameplay.MainMenus
{
    public class MainMenuLauncher : MonoPhaseListener<MainMenuPhase>
    {
        [SerializeField] private CanvasGroup group;

        private void Awake()
        {
            group.Hide();
        }

        private void Start()
        {
            LaunchScene();
        }

        protected override void OnPhaseBegin(MainMenuPhase phase)
        {
            base.OnPhaseBegin(phase);
            
            group.Show();
        }

        protected override void OnPhaseEnd(MainMenuPhase phase)
        {
            base.OnPhaseEnd(phase);
            
            group.Hide();
        }

        private async void LaunchScene()
        {
            try
            {
                var mainMenuPhase = new MainMenuPhase();
                var result = await mainMenuPhase.Run();

                var sceneIndex = result.value;
                SceneManager.LoadScene(sceneIndex);
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
    }
}