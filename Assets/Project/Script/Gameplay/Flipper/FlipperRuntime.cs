using System;
using System.Collections.Generic;
using Project.Core;
using UnityEngine;

namespace Project.Gameplay.Flipper
{
    [Serializable]
    public class FlipperHingeEntry
    {
        public HingeJoint2D hinge;
        public float directionSign = 1f;
    }
    public class FlipperRuntime : MonoBehaviour
    {
        [SerializeField] private List<FlipperHingeEntry> hinges = new();
        [SerializeField] private FlipperData settings;
        [SerializeField] private FlipperSide side = new();

        private FlipperLogic logic;
        

        private void Awake()
        {
            logic = new FlipperLogic(settings, side);
            foreach (var flipper in hinges) 
                if (flipper?.hinge != null) 
                    flipper.hinge.useMotor = true;
        }

        private void OnEnable()
        {
            logic.OnEnable();
        }

        private void OnDisable()
        {
            logic.OnDisable();
        }

        private void FixedUpdate()
        {
            foreach (var flipper in hinges)
            {
                if (flipper?.hinge == null) continue;
                var motor = flipper.hinge.motor;
                motor.motorSpeed = logic.GetMotorSpeed(flipper.directionSign);
                motor.maxMotorTorque = logic.maxTorque;
                flipper.hinge.motor = motor;
            }
        }
    }
}