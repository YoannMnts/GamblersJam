using System.Collections.Generic;
using Project.Gameplay;
using UnityEngine;

namespace Project.Core.Contract
{
    public class ContractOffererRuntime :  MonoBehaviour
    {
        private ContractOffererLogic logic;
        public readonly ContractPopUpRuntime popUp;
        [SerializeField] private List<ContractData> allContracts;

        private void Awake()
        {
            logic = new ContractOffererLogic(allContracts,popUp);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if(!collision.collider.TryGetComponent<BallRuntime>(out _))
                return;
            
            Debug.Log("OnCollisionEnter");
            logic.BumpContract();
        }
        
    }
}