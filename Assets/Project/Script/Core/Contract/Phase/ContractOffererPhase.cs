using System.Threading;
using Helteix.Tools.Phases;
using UnityEngine;

namespace Project.Core.Contract
{
    public class ContractOffererPhase : Phase<bool>

    {
    private readonly ContractData contract;
    private readonly ContractPopUpRuntime popUpInfo;

    private bool accepted => popUpInfo.OfferAccepted;

    public ContractOffererPhase(ContractData contract, ContractPopUpRuntime popUpInfo)
    {
        this.contract = contract;
        this.popUpInfo = popUpInfo;
    }

    protected override Awaitable Initialize(CancellationToken token)
    {
        return base.Initialize(token);
    }

    protected override async Awaitable<bool> Execute(CancellationToken token)
    {
        popUpInfo.Show(contract);
        float timeToAccept = contract.timeToAccept;
        
        while (!accepted && timeToAccept > 0f)
        {
            timeToAccept-= Time.deltaTime;
            await Awaitable.NextFrameAsync(token);
        }

        return accepted;
    }

    protected override Awaitable Dispose(CancellationToken token)
    {
        popUpInfo.Hide(contract);
        return base.Dispose(token);
    }
    }
}