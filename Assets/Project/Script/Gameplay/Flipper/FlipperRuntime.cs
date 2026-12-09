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

    //de ce que j'en comprend c'est plus un manager de tous les flipper nn ?
    public class FlipperRuntime : MonoBehaviour
    {
        [SerializeField] private FlipperSide side;
        [SerializeField] private List<FlipperHingeEntry> hinges = new();
        //dans une data (les deux autres en vrai c'est ok)
        [SerializeField] private FlipperSettings settings = new();
        
        private FlipperLogic logic;
        private GameManager gameManager;

        private void Awake()
        {
            logic = new FlipperLogic(settings); //a mettre direcement dans la logique
            gameManager = FindFirstObjectByType<GameManager>(); //bon... le static c'est mieux hein
            foreach (var flipper in hinges) 
                if (flipper?.hinge != null) 
                    flipper.hinge.useMotor = true;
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
                motor.motorSpeed = logic.GetMotorSpeed(flipper.directionSign); //très bien
                motor.maxMotorTorque = logic.MaxTorque;
                flipper.hinge.motor = motor;
            }
        }
    }
}