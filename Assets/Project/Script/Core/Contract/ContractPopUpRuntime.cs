using UnityEngine;
using UnityEngine.EventSystems;

namespace Project.Core.Contract
{
    public class ContractPopUpRuntime : MonoBehaviour,IPointerClickHandler
    {
        
        [field: SerializeField] public bool OfferAccepted;

        public void OnPointerClick(PointerEventData eventData)
        {
            OfferAccepted = true;
        }

        public void Show(ContractData contract) => contract.Prefab.SetActive(true);
        

        public void Hide(ContractData contract)=> contract.Prefab.SetActive(false);
    }
}