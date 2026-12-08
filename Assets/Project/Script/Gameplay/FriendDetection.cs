using UnityEngine;

namespace Project.Gameplay
{
    public class FriendDetection : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;
        [SerializeField]private Collider2D myCollider;

        private void Start()
        {
            spriteRenderer = GetComponentInParent<SpriteRenderer>();
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.tag == "Ball")
            {
                var friendball = collision.GetComponent<SpriteRenderer>();
                if (spriteRenderer.sortingOrder != friendball.sortingOrder)
                {
                    Physics2D.IgnoreCollision(myCollider, collision.GetComponent<Collider2D>());
                }
            }
        }
    }
}
