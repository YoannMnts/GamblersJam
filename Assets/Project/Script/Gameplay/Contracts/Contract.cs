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

        public int Count { get; private set; }
        public ContractToTablePhase CurrentPhase { get; private set; }

        public void Setup(int goal, ContractToTablePhase phase, int count)
        {
            this.goalAmount = goal;
            CurrentPhase = phase;
            Count = count;
            Clock();
        }


        private async void Clock()
        {
            var contractData = CurrentPhase.contractData;
            var currentTime = contractData.timeOnTable;
            while (currentTime >= 0)
            {
                currentTime -= Time.deltaTime;
                await Awaitable.NextFrameAsync();
            }
            
            CurrentPhase?.SetResult(false);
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
            
            if (currentAmount >= goalAmount)
            {
                CurrentPhase.SetResult(true);
            }
        }
    }
}