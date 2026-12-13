using System;
using System.Threading;
using Helteix.Tools.Phases;
using UnityEngine;

namespace Project.Core.Contract
{
    public class ContractToTablePhase : PhaseCompletionSource<bool>
    {
        public readonly ContractData  contractData;
        public Contract contract;
        
        public ContractToTablePhase(ContractData contractData)
        {
            this.contractData = contractData;
        }
        
    }
}