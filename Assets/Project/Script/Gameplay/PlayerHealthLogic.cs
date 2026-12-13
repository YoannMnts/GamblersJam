using System;
using UnityEngine;
using UnityEngine.SceneManagement;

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
            currentHealth = Settings != null ? Settings.MaxHealth : 100;
        }
        
        public static event Action Loose;
        public static event Action<int> UpdateHealth;

        public static void ResetHealth()
        {
            currentHealth = Settings != null ? Settings.MaxHealth : 100;
            UpdateHealth?.Invoke(currentHealth);
        }

        public static void TakeDamage(int amount)
        {
            if (isLoose || amount <= 0) return;
            HealthUpdate(currentHealth - amount);
        }
        
        public static void Heal(int amount)
        {
            if (isLoose || amount <= 0) return;
            HealthUpdate(currentHealth + amount);
        }
        
        private static void HealthUpdate(int amount)
        {
            int maxHealth = Settings != null ? Settings.MaxHealth : 100;
            currentHealth = Math.Clamp(amount, 0, maxHealth);
            UpdateHealth?.Invoke(currentHealth);
            if (currentHealth == 0)
            {
                SceneManager.LoadScene(0);
                ScoreManager.ResetScore();
            }
        }
    }
}