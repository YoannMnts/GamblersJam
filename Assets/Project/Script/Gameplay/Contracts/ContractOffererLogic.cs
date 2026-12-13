using System.Collections.Generic;
using Helteix.Tools.Phases;
using Project.Gameplay;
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
            
            ContractData contract = allContracts[Random.Range(0, allContracts.Count)];

            ContractOffererPhase contractPhase = new ContractOffererPhase(contract, popUp);
            bool result = await (contractPhase.Run());
            
            OfferInProgress = false;
                
            var TablePhase = new ContractToTablePhase(contract);
            var complete = await TablePhase.Run();

            if (complete.value)
            {
                BallManager.instance.CreateBalls(contract.ballsWin);
            }
        }
        
    }
}