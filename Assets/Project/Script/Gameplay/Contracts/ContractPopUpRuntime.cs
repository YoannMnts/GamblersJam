using System;
using Helteix.Tools.Phases.Listeners;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Project.Core.Contract
{
    public class ContractPopUpRuntime : MonoPhaseListener<WaitAcceptContract>,IPointerClickHandler
    {
        [SerializeField] private CanvasGroup canvasGroup;
        public bool OfferAccepted;

        private void Awake()
        {
            canvasGroup.Hide();
        }

        private void Start()
        {
            OfferAccepted = false;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            OfferAccepted = true;
        }

        protected override async void OnPhaseBegin(WaitAcceptContract phase)
        {
            base.OnPhaseBegin(phase);
            OfferAccepted = false;
            canvasGroup.Show();
            
            float timeToAccept = phase.timeToAccept;
        
            while (timeToAccept > 0f)
            {
                if (OfferAccepted)
                {
                    phase.SetResult(true);
                    return;
                }
                
                timeToAccept-= Time.deltaTime;
                await Awaitable.NextFrameAsync();
            }
            
            phase.SetResult(false);
        }

        protected override void OnPhaseEnd(WaitAcceptContract phase)
        {
            base.OnPhaseEnd(phase);
            canvasGroup.Hide();
        }
    }
}