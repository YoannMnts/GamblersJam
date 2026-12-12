using System.Collections.Generic;
using UnityEngine;

namespace Project.Core.Contract
{
    public class ContractTable
    {
        [field: SerializeField] private List<ContractData> currentContracts;
        private int maxContractCount = 5;

        public void AddOnTable(ContractData contract)
        {
            if (currentContracts.Count >= maxContractCount)
                return;
            currentContracts.Add(contract);

            
        }

        public void RemoveOnTable(ContractData contract)
        {
            if(currentContracts.Count<=0)
                return;
            currentContracts.Remove(contract);
        }
    }
}