using System;
using UnityEngine;

namespace Project.Core.Contract
{
    [CreateAssetMenu (fileName = "ContractData", menuName = "Contract/ContractDate")]
    public class ContractData : ScriptableObject
    {
        
        [field:SerializeField] public string contractName { get; private set; }
        [field:SerializeField] public string description { get; private set; }
        [field:SerializeField] public float timeToAccept { get; private set; }
        [field:SerializeField] public float hpWin { get; private set; }
        [field:SerializeField] public float hpLostWin { get; private set; }
        [field:SerializeField] public int BallsWin { get; private set; }
        [field:SerializeField] public GameObject Prefab { get; private set; }
        
    }
}