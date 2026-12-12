using System;
using UnityEngine;

namespace Project.Core
{
    public class PlayerHealthRuntime : MonoBehaviour
    {
        private PlayerHealthLogic logic;
        [SerializeField] private PlayerHealthData data;
        private void Awake()
        {
            logic = new PlayerHealthLogic(data,data.MaxHealth);
        }
        
        public void TakeDamage(int amount) => logic.TakeDamage(amount);
        public void Heal(int amount) => logic.Heal(amount);
    }
}