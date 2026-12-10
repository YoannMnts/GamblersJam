using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Gameplay
{
    public class Ball
    {
        public int _currentOrder { get; private set; }
        
        public readonly int defaultOrder;
        private readonly BallData _ballData;
        private Vector2 _currentDirection = Vector2.down;
        private RaycastHit2D[] results = new RaycastHit2D[16];
        
        private HashSet<Collider2D> Neighbours = new ();
        
        public event Action<int> OnOrderChange;

        public Ball(BallData  ballData)
        {
            _ballData = ballData;
            defaultOrder = 1;
            _currentOrder  = defaultOrder;
        }

        public void CollectNeighbours(Vector2 position, Collider2D self)
        {
            Neighbours.Clear();
            var size = Physics2D.CircleCastNonAlloc(position, _ballData.collisionRadius, _currentDirection, results);

            for (int i = 0; i < size; i++)
            {
                var hit = results[i];
                if (hit.collider == null || hit.collider == self)
                {
                    continue;
                }

                if (!hit.collider.TryGetComponent<SpriteRenderer>(out var spriteRenderer))
                    continue;

                if(spriteRenderer.sortingOrder != _currentOrder)
                    continue;
                
                Neighbours.Add(hit.collider);
            }
        }
        
        public bool IsNeighbour(Collider2D collider) => Neighbours.Contains(collider);
        
        public void SetOrder(int order)
        {
            _currentOrder = order;
            OnOrderChange?.Invoke(_currentOrder);
        }
    }
}