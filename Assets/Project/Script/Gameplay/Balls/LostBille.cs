using Goblfin;
using Project.Core;
using UnityEngine;

namespace Project.Gameplay
{
    public class LostBille : MonoBehaviour
    {
        private AudioSource audioSource;

        private void Start()
        {
            audioSource = GetComponent<AudioSource>();
        }
        private void OnCollisionEnter2D(Collision2D other)
        {
            if (!other.collider.TryGetComponent<BallRuntime>(out var runtime))
                return;
            
            PlayerHealthLogic.TakeDamage(10);
            BallManager.instance.RemoveBall(runtime.gameObject);
            audioSource.Play();
        }
    }
}
