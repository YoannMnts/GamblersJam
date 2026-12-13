using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace Project.Core.Contract
{
    public class Contract : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text goalText;

        private int goalAmount;
        private int currentAmount;
        
        private ContractToTablePhase currentPhase;

        public void Setup(int goal, ContractToTablePhase phase)
        {
            this.goalAmount = goal;
            currentPhase = phase;
            Clock();
        }

        private async void Clock()
        {
            var contractData = currentPhase.contractData;
            var currentTime = contractData.timeOnTable;
            while (currentTime >= 0)
            {
                currentTime -= Time.deltaTime;
                await Awaitable.NextFrameAsync();
            }
            
            currentPhase?.SetResult(false);
        }

        private void OnEnable()
        {
            ScoreManager.OnWinPoint += SyncUI;
        }

        private void OnDisable()
        {
            ScoreManager.OnWinPoint -= SyncUI;
        }

        private void SyncUI(int amount)
        {
            currentAmount += amount;
            goalText.text = $"{currentAmount} / {goalAmount}";
            
            if(currentAmount >= goalAmount)
                currentPhase.SetResult(true);
        }
    }
}