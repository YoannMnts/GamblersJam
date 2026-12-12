using System.Threading;
using Helteix.Tools.Phases;
using UnityEngine;

namespace Project.Core.Contract
{
    public class ContractToTablePhase : Phase<bool>
    {
        private readonly ContractData  contractData;

        public ContractToTablePhase(ContractData contractData)
        {
            this.contractData = contractData;
        }

        protected override Awaitable<bool> Execute(CancellationToken token)
        {
            
        }
    }
}