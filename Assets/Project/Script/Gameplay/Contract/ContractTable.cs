using System.Collections.Generic;
using Helteix.Tools.Phases.Listeners;
using UnityEngine;

namespace Project.Core.Contract
{
    public class ContractTable : MonoPhaseListener<ContractToTablePhase>
    {
        [field: SerializeField] private List<ContractData> currentContracts;
        private int maxContractCount = 5;

        protected override void OnPhaseBegin(ContractToTablePhase phase)
        {
            base.OnPhaseBegin(phase);
            AddOnTable(phase.contractData);
        }

        protected override void OnPhaseEnd(ContractToTablePhase phase)
        {
            base.OnPhaseEnd(phase);
            RemoveOnTable(phase.contractData);
        }

        private void AddOnTable(ContractData contract)
        {
            if (currentContracts.Count >= maxContractCount)
                return;
            currentContracts.Add(contract);
        }

        private void RemoveOnTable(ContractData contract)
        {
            if(currentContracts.Count<=0)
                return;
            currentContracts.Remove(contract);
        }
    }
}