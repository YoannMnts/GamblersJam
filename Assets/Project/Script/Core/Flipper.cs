using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Core.Project.Script.Core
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

    public class Flipper : MonoBehaviour
    {
        [Header("Side & Hinges")]
        [SerializeField] private FlipperSide side = FlipperSide.Left;
        [SerializeField] private List<FlipperHingeEntry> hinges = new();

        [Header("Motor Settings")]
        [SerializeField] private float hitSpeed = 1400f;
        [SerializeField] private float returnSpeed = -800f;
        [SerializeField] private float maxTorque = 400f;

        private GameManager gameManager;
        private bool isPressed;

        private void Awake()
        {
            gameManager = FindFirstObjectByType<GameManager>();

            foreach (var entry in hinges)
            {
                if (entry?.hinge != null)
                {
                    entry.hinge.useMotor = true;
                }
            }
        }

        private void OnEnable()
        {
            if (gameManager == null) return;

            if (side == FlipperSide.Left)
                gameManager.LeftPressed += HandleInputChanged;
            else
                gameManager.RightPressed += HandleInputChanged;
        }

        private void OnDisable()
        {
            if (gameManager == null) return;

            if (side == FlipperSide.Left)
                gameManager.LeftPressed -= HandleInputChanged;
            else
                gameManager.RightPressed -= HandleInputChanged;
        }

        private void FixedUpdate()
        {
            foreach (var entry in hinges)
            {
                if (entry?.hinge == null) continue;
                ApplyMotor(entry.hinge, entry.directionSign);
            }
        }

        private void HandleInputChanged(bool pressed)
        {
            isPressed = pressed;
        }

        private void ApplyMotor(HingeJoint2D hinge, float directionSign)
        {
            JointMotor2D motor = hinge.motor;
            float baseSpeed = isPressed ? hitSpeed : returnSpeed;
            motor.motorSpeed = baseSpeed * directionSign;
            motor.maxMotorTorque = maxTorque;
            hinge.motor = motor;
        }
    }
}