using System;
using System.Collections.Generic;
using Helteix.Tools.Phases.Listeners;
using UnityEngine;

namespace Project.Core.Contract
{
    public class ContractTable : MonoPhaseListener<ContractToTablePhase>
    {
        [SerializeField]
        private Contract contractPrefab;
        
        private int count = 0;
        private int maxContractCount = 5;
        
        protected override void OnPhaseBegin(ContractToTablePhase phase)
        {
            base.OnPhaseBegin(phase);

            var contract = phase.contractData;
            if (count >= maxContractCount)
                return;
            
            var instance = Instantiate(contractPrefab, transform);
            count++;
            instance.Setup(contract.scoreObjectif, phase, count);
            phase.index = count;
        }

        protected override void OnPhaseEnd(ContractToTablePhase phase)
        {
            base.OnPhaseEnd(phase);
            if(count <= 0)
                return;

            foreach (Transform child in transform)
            {
                if(!child.TryGetComponent<Contract>(out var contract))
                    continue;
                
                if (contract.Count != phase.index) 
                    continue;
                
                Destroy(child.gameObject);
                count--;
            }
        }
    }
}