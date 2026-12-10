using UnityEngine;

namespace Project.Gameplay
{
    [CreateAssetMenu(fileName = "BumperData", menuName = "Scriptable Objects/BumperData")]
    public class BumperData : ScriptableObject
    {
        [Header("Propulsion")] 
        [field: SerializeField]
        public float impulseForce { get; private set; } = 8f;
        
        [field: SerializeField]
        public bool pushAwayFromCenter { get; private set; } = true;
        
        [field: SerializeField]
        public Vector2 customDirection { get; private set; } = Vector2.up;

        [Header("Filter")]
        [field: SerializeField]
        public string ballTag { get; private set; } = "Ball";

        [Header("Score")] 
        [field: SerializeField]
        public int winScore { get; private set; } = 10;

    }
}