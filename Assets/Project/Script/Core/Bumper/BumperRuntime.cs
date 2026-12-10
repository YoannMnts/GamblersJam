using System;
using Project.Gameplay;
using Project.Gameplay.Bumper;
using UnityEngine;

namespace Project.Core.Bumper
{
    public class BumperRuntime : MonoBehaviour
    {
        //ces deux variables doivent degager du coup, ça ne doit jamais etre le Runtime
        //qui creer la logique, ça inverse la dependance (je le fais encore donc tkt c'est classic shit)
        private BumperLogic bumperLogic;

        [SerializeField] private BumperData bumperSettings;
        //a passer dans la logique
        public event Action<int>WinPoint;
        private void Awake()
        {
            bumperLogic = new BumperLogic(bumperSettings);
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            
            var force = bumperLogic.Repulse(other.attachedRigidbody,this.transform);
            other.attachedRigidbody.AddForce(force * bumperSettings.impulseForce, ForceMode2D.Impulse);
            
            WinPoint?.Invoke(bumperLogic.WinPoint(0));
        }

        //c'est qui lui ? c'est pas comme OnTriggerEnter ?
        private void OnCollisionEnter2D(Collision2D collision)
        {
            bumperLogic.Repulse(collision.rigidbody,this.transform);
        }
    }
}