using System;
using UnityEngine;

namespace Project.Gameplay
{
    public class BallRuntime : MonoBehaviour
    {
        [field:SerializeField] 
        public SpriteRenderer spriteRenderer {get; private set;}
        
        [field:SerializeField] 
        public Collider2D selfCollider {get; private set;}

        public Ball ball { get; private set; }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if(!other.TryGetComponent<BallRuntime>(out _))
                return;
            
            if(!ball.IsNeighbour(other))
                Physics2D.IgnoreCollision(selfCollider, other.GetComponent<Collider2D>());
        }
        
        public void Setup(Ball logic)
        {
            this.ball = logic;
            spriteRenderer.sortingOrder = logic._currentOrder;
            logic.OnOrderChange += SetSortingOrder;
        }

        private void SetSortingOrder(int order)
        {
            spriteRenderer.sortingOrder = order;
        }

        private void Update()
        {
            if (ball == null) return;
            ball.CollectNeighbours(transform.position, selfCollider);
        }
        
        private void OnDestroy()
        {
            if (ball != null) ball.OnOrderChange -= SetSortingOrder;
        }
    }
}