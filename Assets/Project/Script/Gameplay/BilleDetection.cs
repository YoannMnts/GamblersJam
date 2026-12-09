using UnityEngine;

namespace Project.Gameplay
{
    public class BilleDetection : MonoBehaviour
    {
        private BilleSetup billeSetup;
        private void Start()
        {
            billeSetup = GetComponentInParent<BilleSetup>();
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.GetComponent<BilleSetup>() != null)
            {
                var friendball = collision.GetComponent<SpriteRenderer>();
                if (billeSetup.spriteRenderer.sortingOrder != friendball.sortingOrder)
                {
                    Physics2D.IgnoreCollision(billeSetup.selfCollider, collision.GetComponent<Collider2D>());
                }
            }
        }
    }
}
