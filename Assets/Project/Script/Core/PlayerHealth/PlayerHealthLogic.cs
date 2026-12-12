using System;

namespace Project.Core
{
    public class PlayerHealthLogic
    {
        public readonly PlayerHealthData settings;
        public int currentHealth { get; private set; }
        public bool isLoose => currentHealth <= 0;
        
        public static event Action Loose;
        public event Action<int> UpdateHealth;
        public PlayerHealthLogic(PlayerHealthData settings, int currentHealth)
        {
            this.settings = settings;
            this.currentHealth = currentHealth;
        }

        public void TakeDamage(int amount)
        {
            if(isLoose || amount <= 0) return;
            HealthUpdate(currentHealth - amount);
        }
        
        public void Heal(int amount)
        {
            if(isLoose || amount <= 0) return;
            HealthUpdate(currentHealth + amount);
        }
        
        private void HealthUpdate(int amount)
        {
            currentHealth = Math.Clamp(amount,0,settings.MaxHealth);
            UpdateHealth?.Invoke(amount);
            
            if(isLoose) 
                Loose?.Invoke();
                
        }
    }
}