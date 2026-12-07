using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project.Core.Project.Script.Core
{
    public class GameManager : MonoBehaviour
    {
        public event Action<bool> LeftPressed; 
        public event Action<bool> RightPressed;

        public event Action ReloadPressed;
        public event Action ReloadUnPressed;
        
        public void OnLeftClick(InputAction.CallbackContext context)
        {
            if (context.started || context.performed)
                LeftPressed?.Invoke(true);
            else if (context.canceled)
                LeftPressed?.Invoke(false);
        }

        public void OnRightClick(InputAction.CallbackContext context)
        {
            if (context.started || context.performed)
                RightPressed?.Invoke(true);
            else if (context.canceled)
                RightPressed?.Invoke(false);
        }

        public void OnSpaceClick(InputAction.CallbackContext context)
        {
            if (context.started || context.performed)
            {
                
                ReloadPressed?.Invoke();
            }
            else if (context.canceled)
            {
                ReloadUnPressed?.Invoke();
            }
        }
    }
}