using System;
using UnityEngine;

namespace Project.Gameplay
{
    public class WallCollision : MonoBehaviour
    {
        private AudioSource audioSource;

        private void Start()
        {
            audioSource = GetComponent<AudioSource>();
        }
        private void OnCollisionEnter2D(Collision2D other)
        {
            if(!other.collider.TryGetComponent<BallRuntime>(out var runtime))
                return;
            
            audioSource.Play();
                
        }
    }
}
