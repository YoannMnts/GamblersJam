using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project.Gameplay
{
    public class InputManager : MonoBehaviour
    {
        public static event Action<bool> LeftPressed; 
        public static event Action<bool> RightPressed;
        public static event Action<bool>  ReloadPressed;
        public static event Action ReloadUnPressed;

        private bool isInFlipperZone =  false;
        public void OnLeftClick(InputAction.CallbackContext context)
        {
            if(!isInFlipperZone) return;
            if (context.started || context.performed)
                LeftPressed?.Invoke(true);
            else if (context.canceled)
                LeftPressed?.Invoke(false);
        }
        public void OnRightClick(InputAction.CallbackContext context)
        {
            if(!isInFlipperZone) return;
            if (context.started || context.performed )
                RightPressed?.Invoke(true);
            else if (context.canceled)
                RightPressed?.Invoke(false);
        }
        public void OnSpaceClick(InputAction.CallbackContext context)
        {
            if(!isInFlipperZone) return;
            
            if (context.started || context.performed)
            {
                ReloadPressed?.Invoke(true);
                
            }
            else if (context.canceled)
            {
                ReloadUnPressed?.Invoke();
                ReloadPressed?.Invoke(false);
            }
        }
        private void OnMouseEnter()
        {
            isInFlipperZone = true;
        }
        private void OnMouseExit()
        {
            isInFlipperZone = false;
        }

    }
}