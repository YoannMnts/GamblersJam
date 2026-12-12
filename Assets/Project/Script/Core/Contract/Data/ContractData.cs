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
        [field:SerializeField] public float timeOnTable { get; private set; }
        
        [field:SerializeField] public float hpWin { get; private set; }
        
        [field:SerializeField] public int hpLost { get; private set; }
        
        [field:SerializeField] public int ballsWin { get; private set; }
        
        [field:SerializeField] public int scoreObjectif { get; private set; }
        
        [field:SerializeField] public GameObject prefab { get; private set; }
        
    }
}