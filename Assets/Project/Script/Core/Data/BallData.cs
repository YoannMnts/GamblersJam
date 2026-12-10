using UnityEngine;

namespace Project.Gameplay
{
    [CreateAssetMenu(fileName = "BilleData", menuName = "Scriptable Objects/BilleData")]
    public class BallData : ScriptableObject
    {
        [field: SerializeField] 
        public float distance { get; private set; } = 5f;
        [field: SerializeField] 
        public LayerMask targetLayers { get; private set; }
        [field: SerializeField] 
        public int collisionRadius { get; private set; } = 5;
        [field: SerializeField]
        public Transform ballPrefab { get; private set; }
    }
}
