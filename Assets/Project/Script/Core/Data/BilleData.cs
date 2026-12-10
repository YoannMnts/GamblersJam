using UnityEngine;

namespace Project.Gameplay
{
    [CreateAssetMenu(fileName = "BilleData", menuName = "Scriptable Objects/BilleData")]
    public class BilleData : ScriptableObject
    {
        public float distance = 5f;
        public LayerMask targetLayers;
    }
}
