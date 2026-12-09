using UnityEngine;

namespace Project.Gameplay
{
    public class BilleSetup : MonoBehaviour
    {
        [SerializeField] private float distance = 5f;
        [SerializeField] private Vector2 direction = Vector2.down;
        [SerializeField] private LayerMask targetLayers;

        [field:SerializeField] public SpriteRenderer spriteRenderer {get; private set;}
        private int currentOrder;
        private int nextOrder;
        [field:SerializeField] public Collider2D selfCollider {get; private set;}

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