using UnityEngine;

namespace Project.Gameplay
{
    public class Bumper : MonoBehaviour
    {
        [Header("Propulsion")]
        [SerializeField] private float impulseForce = 8f;
        [SerializeField] private bool pushAwayFromCenter = true;
        [SerializeField] private Vector2 customDirection = Vector2.up;
        [SerializeField] private bool resetVelocityBeforePush = false;

        [Header("Filter")]
        [SerializeField] private string ballTag = "Ball";

        private void OnTriggerEnter2D(Collider2D other)
        {
            TryPush(other.attachedRigidbody);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            TryPush(collision.rigidbody);
        }

        private void TryPush(Rigidbody2D ballRb)
        {
            if (ballRb == null) return;
            if (!string.IsNullOrEmpty(ballTag) && !ballRb.CompareTag(ballTag)) return;

            Vector2 dir = pushAwayFromCenter
                ? (ballRb.worldCenterOfMass - (Vector2)transform.position).normalized
                : customDirection.normalized;

            if (dir.sqrMagnitude < 0.0001f)
                dir = Vector2.up;

            if (resetVelocityBeforePush)
                ballRb.linearVelocity = Vector2.zero;

            ballRb.AddForce(dir * impulseForce, ForceMode2D.Impulse);
        }
    }
}