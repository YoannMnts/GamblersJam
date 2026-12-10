using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Gameplay
{
    public class TunnelScript : MonoBehaviour
    {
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
                
                runtime.ball.SetOrder(runtime.ball.defaultOrder);
            }
        }
    }
}
