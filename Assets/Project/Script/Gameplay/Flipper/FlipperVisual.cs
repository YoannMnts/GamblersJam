using UnityEngine;

namespace Project.Gameplay.Flipper
{
    public class FlipperVisual : MonoBehaviour
    {
        private AudioSource audioSource;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
        }
        
        private void OnEnable()
        {
            FlipperLogic.SondPlay += PlaySond;
        }

        private void OnDisable()
        {
            FlipperLogic.SondPlay -= PlaySond;
        }

        private void PlaySond()
        {
            if (audioSource.isPlaying) return;
                audioSource.Play();
        }
    }
}