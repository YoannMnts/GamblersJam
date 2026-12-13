using UnityEngine;
using UnityEngine.UI;

namespace Project.Core
{
    public class HP : MonoBehaviour
    {
        [SerializeField] private Image image;
        [SerializeField] private PlayerHealthData data;

        private float GetMaxHealth()
        {
            if (PlayerHealthLogic.Settings != null && PlayerHealthLogic.Settings.MaxHealth > 0)
                return PlayerHealthLogic.Settings.MaxHealth;

            if (data != null && data.MaxHealth > 0)
                return data.MaxHealth;

            return 100f;
        }

        private void OnEnable()
        {
            PlayerHealthLogic.UpdateHealth += UpdateVisuel;
            SetFillAmount(PlayerHealthLogic.currentHealth);
        }

        private void OnDisable()
        {
            PlayerHealthLogic.UpdateHealth -= UpdateVisuel;
        }

        private void UpdateVisuel(int currentHealth)
        {
            SetFillAmount(currentHealth);
        }

        private void SetFillAmount(float currentHealth)
        {
            if (image == null)
                return;

            float maxHealth = GetMaxHealth();
            image.fillAmount = Mathf.Clamp01(currentHealth / maxHealth);
        }
    }
}