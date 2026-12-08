using UnityEngine;

namespace Project.Gameplay
{
    public class LayerCast : MonoBehaviour
    {
        [SerializeField] private float distance = 5f;
        [SerializeField] private Vector2 direction = Vector2.down;
        [SerializeField] private LayerMask targetLayers;

        private SpriteRenderer spriteRenderer;
        private int currentOrder;
        private int nextOrder;
        private Collider2D selfCollider;

        private void Awake()
        {
            selfCollider = GetComponent<Collider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            currentOrder = 1;
        }

        private void Update()
        {
            Vector2 origin = transform.position;
            RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, distance, targetLayers);

            foreach (RaycastHit2D hit in hits)
            {
                if (hit.collider == null || hit.collider == selfCollider)
                {
                    continue;
                }

                if (hit.collider.GetComponent<SpriteRenderer>() == null)return;
                
                    var order = hit.collider.GetComponent<SpriteRenderer>().sortingOrder;
                    if (order == currentOrder)return;
                    
                    currentOrder = order;
                    spriteRenderer.sortingOrder = order + 1;
                    Debug.Log(this.name + spriteRenderer.sortingOrder);
                
            }
        }
    }
}