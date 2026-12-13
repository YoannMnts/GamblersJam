using System;
using UnityEngine;

namespace Project.Gameplay.Flipper
{
    public enum FlipperSide
    {
        Left,
        Right
    }

    public class FlipperLogic
    {
        private readonly FlipperData settings;
        internal readonly FlipperSide side;

        private bool isPressed;
        public static event Action SondPlay;
        
        public FlipperLogic(FlipperData settings, FlipperSide side)
        {
            this.settings = settings;
            this.side = side;
        }

        public float maxTorque => settings.maxTorque;
        
        public void OnEnable()
        {
            if (side == FlipperSide.Left)
                InputManager.LeftPressed += SetPressed;
            else
                InputManager.RightPressed += SetPressed;
        }

        public void OnDisable()
        {

            if (side == FlipperSide.Left)
                InputManager.LeftPressed -= SetPressed;
            else
                InputManager.RightPressed -= SetPressed;
        }

        public void SetPressed(bool pressed)
        {
            SondPlay?.Invoke();
            isPressed = pressed;
        }

        public float GetMotorSpeed(float directionSign)
            => (isPressed ? settings.hitSpeed : settings.returnSpeed) * directionSign;

    }
}