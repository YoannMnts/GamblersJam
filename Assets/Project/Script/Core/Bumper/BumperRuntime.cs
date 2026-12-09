using System;
using Project.Gameplay.Bumper;
using UnityEngine;

namespace Project.Core.Bumper
{
    public class BumperRuntime : MonoBehaviour
    {
        //ces deux variables doivent degager du coup, ça ne doit jamais etre le Runtime
        //qui creer la logique, ça inverse la dependance (je le fais encore donc tkt c'est classic shit)
        private BumperLogic bumperLogic;
        private BumperLogicSettings bumperSettings =  new BumperLogicSettings();
        //a passer dans la logique
        public event Action<int>WinPoint;
        private void Awake()
        {
            bumperLogic = new BumperLogic(bumperSettings);
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            /*
             * Du coup ici ce sera plus "var force = bumperLogique.ComputeRepulse(parametre)"
             * et après tu fais le AddForce du RB
             */
            bumperLogic.TryPush(other.attachedRigidbody,this.transform);
            
            //en vrai decalle l'Invoke dans le ComputeRepulse,
            //comme ça on  peut faire reagir les VFX, SFX, ect
            WinPoint?.Invoke(bumperLogic.WinPoint(0));
        }

        //c'est qui lui ? c'est pas comme OnTriggerEnter ?
        private void OnCollisionEnter2D(Collision2D collision)
        {
            bumperLogic.TryPush(collision.rigidbody,this.transform);
        }
    }
}