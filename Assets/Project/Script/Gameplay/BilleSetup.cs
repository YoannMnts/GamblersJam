using UnityEngine;

namespace Project.Gameplay
{
    //wtf c'est quoi ce setup de batard
    //c'est juste ton BilleRuntime enfaite
    public class BilleSetup : MonoBehaviour
    {
        [SerializeField] private float distance = 5f; //dans une data
        [SerializeField] private Vector2 direction = Vector2.down; //pk serializeField ?
        [SerializeField] private LayerMask targetLayers; //dans une data

        [field:SerializeField] public SpriteRenderer spriteRenderer {get; private set;}
        [field:SerializeField] public Collider2D selfCollider {get; private set;}
        
        //je pense que pour l'ordre faut faire une classe a part qui connais chaque bille et leur order actuel
        //comme ça on centralise tout dans ce gars et c'est notre point d'accroche pour savoir qui est où
        private int currentOrder;
        private int nextOrder;

        private void Awake()
        {
            selfCollider = GetComponent<Collider2D>();//pk les mettres en SerializeField alors ???
            spriteRenderer = GetComponent<SpriteRenderer>();//pk les mettres en SerializeField alors ???
        }
        private void Start()
        {
            currentOrder = 1;//dans l'awake ce serait mieux
        }
        private void Update()
        {
            Vector2 origin = transform.position;
            //il y a surement un meilleure cast a faire
            RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, distance, targetLayers);

            foreach (RaycastHit2D hit in hits)
            {
                if (hit.collider == null || hit.collider == selfCollider)
                {
                    continue;
                }

                if (hit.collider.GetComponent<SpriteRenderer>() == null)
                    return;
                
                var order = hit.collider.GetComponent<SpriteRenderer>().sortingOrder;
                if (order == currentOrder)
                    return;
                
                //c'est bizarre de faire ça ?
                //la c'est en gros "Je recupere les gars a coter, et si leur Order est different alors
                //mon current deviens le leur et mon sortingOrder deviens le leur + 1
                //ce qui veut dire que le currentOrder et le sortingOrder ne se respecte plus
                currentOrder = order;
                spriteRenderer.sortingOrder = order + 1;
                Debug.Log(this.name + spriteRenderer.sortingOrder);
            }
        }
    }
}