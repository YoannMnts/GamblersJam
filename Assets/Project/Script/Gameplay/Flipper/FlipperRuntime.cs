using System;
using System.Collections.Generic;
using Project.Core;
using UnityEngine;

namespace Project.Gameplay.Flipper
{
    public enum FlipperSide
    {
        Left,
        Right
    }

    [Serializable]
    public class FlipperHingeEntry
    {
        public HingeJoint2D hinge;
        public float directionSign = 1f;
    }

    public class FlipperRuntime : MonoBehaviour
    {
        [SerializeField] private FlipperSide side;
        [SerializeField] private List<FlipperHingeEntry> hinges = new();
        [SerializeField] private FlipperSettings settings = new();

        private FlipperLogic logic;
        private GameManager gameManager;

        private void Awake()
        {
            logic = new FlipperLogic(settings);
            gameManager = FindFirstObjectByType<GameManager>();
            foreach (var flipper in hinges) if (flipper?.hinge != null) flipper.hinge.useMotor = true;
        }

        private void OnEnable()
        {
            if (gameManager == null) return;

            if (side == FlipperSide.Left)
                gameManager.LeftPressed += logic.SetPressed;
            else
                gameManager.RightPressed += logic.SetPressed;
        }

        private void OnDisable()
        {
            if (gameManager == null) return;

            if (side == FlipperSide.Left)
                gameManager.LeftPressed -= logic.SetPressed;
            else
                gameManager.RightPressed -= logic.SetPressed;
        }

        private void FixedUpdate()
        {
            foreach (var flipper in hinges)
            {
                if (flipper?.hinge == null) continue;
                var motor = flipper.hinge.motor;
                motor.motorSpeed = logic.GetMotorSpeed(flipper.directionSign);
                motor.maxMotorTorque = logic.MaxTorque;
                flipper.hinge.motor = motor;
            }
        }
    }
}