using System;
using UnityEngine;

namespace Project.Core
{
    public static class PlayerHealthLogic
    {
        public static readonly PlayerHealthData Settings;
        public static int currentHealth { get; private set; }
        public static bool isLoose => currentHealth <= 0;

        static PlayerHealthLogic()
        {
            Settings = Resources.Load<PlayerHealthData>("Data");
        }
        
        public static event Action Loose;
        public static event Action<int> UpdateHealth;

        public static void TakeDamage(int amount)
        {
            if(isLoose || amount <= 0) return;
            HealthUpdate(currentHealth - amount);
        }
        
        public static void Heal(int amount)
        {
            if(isLoose || amount <= 0) return;
            HealthUpdate(currentHealth + amount);
        }
        
        private static void HealthUpdate(int amount)
        {
            currentHealth = Math.Clamp(amount,0,Settings.MaxHealth);
            UpdateHealth?.Invoke(amount);
            
            if(isLoose) 
                Loose?.Invoke();
                
        }
    }
}