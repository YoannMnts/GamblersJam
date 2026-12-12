using System.Collections.Generic;
using Helteix.Tools.Phases;
using Random = UnityEngine.Random;

namespace Project.Core.Contract
{
    public class ContractOffererLogic
    {
        public readonly List<ContractData> allContracts;
        public readonly ContractPopUpRuntime popUp;
        public readonly ContractTable table;
        
        
        private bool OfferInProgress;
        public ContractOffererLogic(List<ContractData> contracts, ContractPopUpRuntime popUp)
        {
            allContracts = contracts;
            this.popUp = popUp;
        }
        
        public async void BumpContract()
        {
            if (OfferInProgress) return;
            OfferInProgress = true;
            
            var contract = allContracts[Random.Range(0, allContracts.Count)];

            bool result = await PhaseManager.Run(new ContractOffererPhase(contract, popUp));
            OfferInProgress = false;
            
            if (result != true)
                return;

            var tableResult = PhaseManager.Run(new ContractToTablePhase(contract));
            else
            {
                //Tu perds des Hps;
            }
                
        }
        
    }
}