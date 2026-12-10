using UnityEngine;

namespace Project.Gameplay
{
    [CreateAssetMenu(fileName = "FlipperData", menuName = "Scriptable Objects/FlipperData")]
    public class FlipperData : ScriptableObject
    {
        public float hitSpeed = 1400f;
        public float returnSpeed = -800f;
        public float maxTorque = 400f;
    }
}