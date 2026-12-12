using UnityEngine;

namespace Project.Core
{
    [CreateAssetMenu (fileName = "PlayerHealthData", menuName = "PlayerHealthData/PlayerHealthData")]
    public class PlayerHealthData :ScriptableObject
    {
        [field: SerializeField] public int MaxHealth { get; private set; } = 100;
    }
}