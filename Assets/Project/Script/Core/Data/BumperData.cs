using UnityEngine;

namespace Project.Gameplay
{
    [CreateAssetMenu(fileName = "BumperData", menuName = "Scriptable Objects/BumperData")]
    public class BumperData : ScriptableObject
    {
        [Header("Propulsion")]
        public float impulseForce = 8f;
        public bool pushAwayFromCenter = true;
        public Vector2 customDirection = Vector2.up;
        public bool resetVelocityBeforePush = false;

        [Header("Filter")]
        [SerializeField]
        public string ballTag = "Ball";
        
        [Header("Score")]
        public int winScore = 10;
        
    }
}