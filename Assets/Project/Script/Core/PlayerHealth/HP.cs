using UnityEngine;
using UnityEngine.UI;

namespace Project.Core
{
    public class HP : MonoBehaviour
    {
        [SerializeField] private Image image;
        [SerializeField] private PlayerHealthData data;

        private const float MaxHealth = 100f;

        private void Awake()
        {
            if (image != null && data != null)
            {
                SetFillAmount(data.MaxHealth);
            }
        }
        private void OnEnable()
        {
            PlayerHealthLogic.UpdateHealth += UpdateVisuel;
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

            image.fillAmount = Mathf.Clamp01(currentHealth / MaxHealth);
        }
    }
}