using UnityEngine;

namespace Project.Gameplay
{
    //je comprend pas trop pourquoi t'as fait une classe a part par contre, je veux bien l'explication demain stp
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
                //en vrai je pense qu'on va rester avec ça en sah
                //j'ai pas le vision autrement
                if (billeSetup.spriteRenderer.sortingOrder != friendball.sortingOrder)
                {
                    Physics2D.IgnoreCollision(billeSetup.selfCollider, collision.GetComponent<Collider2D>());
                }
            }
        }
    }
}
