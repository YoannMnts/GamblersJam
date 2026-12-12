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
            
            ContractData contract = allContracts[Random.Range(0, allContracts.Count)];

            ContractOffererPhase contractPhase = new ContractOffererPhase(contract, popUp);
            bool result = await (contractPhase.Run());
            
            OfferInProgress = false;

            if (!result)
            {
                PlayerHealthLogic.TakeDamage(contract.hpLost);
                return;
            }
                
            var TablePhase = new ContractToTablePhase(contract);
            TablePhase.RunAndForget();
        }
        
    }
}