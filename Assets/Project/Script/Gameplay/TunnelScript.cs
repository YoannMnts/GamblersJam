using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Gameplay
{
    public class TunnelScript : MonoBehaviour
    {
        [SerializeField] private float exitDelay = 0.5f;
        private Collider2D tunnelCollider;
        private void Awake() => tunnelCollider = GetComponent<Collider2D>();
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Ball"))
            {
                if(!other.TryGetComponent<BallRuntime>(out var runtime))
                    return;
                
                runtime.ball.SetOrder(5);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Ball"))
            {
                if(!other.TryGetComponent<BallRuntime>(out var runtime))
                    return;
                
                StartCoroutine(ResetOrderAfterDelay(runtime, other));
            }
        }
        
        private IEnumerator ResetOrderAfterDelay(BallRuntime runtime, Collider2D ballCollider)
        {
            yield return new WaitForSeconds(exitDelay);

            if (runtime == null) yield break;

            
            if (tunnelCollider.IsTouching(ballCollider)) yield break;

            runtime.ball.SetOrder(runtime.ball.defaultOrder);
        }
    }
}
