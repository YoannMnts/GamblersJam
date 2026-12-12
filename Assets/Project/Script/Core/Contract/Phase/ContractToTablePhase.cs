using System.Threading;
using Helteix.Tools.Phases;
using UnityEngine;

namespace Project.Core.Contract
{
    public class ContractToTablePhase : Phase<bool>
    {
        public readonly ContractData  contractData;
        private int currentPoint = 0;

        public ContractToTablePhase(ContractData contractData)
        {
            this.contractData = contractData;
        }

        protected override Awaitable Initialize(CancellationToken token)
        {
            ScoreManager.OnWinPoint += OnScoreChange;
            return base.Initialize(token);
        }

        protected override async Awaitable<bool> Execute(CancellationToken token)
        {
            var currentTime = contractData.timeOnTable;
            bool missionCompleted = currentPoint >= contractData.scoreObjectif;

            while (currentTime > 0)
            {
                if (missionCompleted)
                    break;
                
                currentTime -= Time.deltaTime;
                await Awaitable.NextFrameAsync(token);
            }
            
            return missionCompleted;
        }

        protected override Awaitable Dispose(CancellationToken token)
        {
            ScoreManager.OnWinPoint -= OnScoreChange;
            return base.Dispose(token);
        }

        private void OnScoreChange(int currentScore)
        {
            currentPoint += currentScore;
        }
    }
}