using UnityEngine;

namespace Project.Gameplay
{
    [CreateAssetMenu(fileName = "LauncherData", menuName = "Scriptable Objects/LauncherData")]
    public class LauncherData : ScriptableObject
    {
        public float chargeDuration = 3f;
        public float minPower = 1.2f;
        public float maxPower = 50f;

    }
}