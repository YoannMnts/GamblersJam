using System;
using Project.Gameplay.Bumper;
using UnityEngine;

namespace Project.Gameplay
{
    public class BumperRuntime : MonoBehaviour
    {
        private BumperLogic bumperLogic;
        private BumperLogicSettings bumperSettings =  new BumperLogicSettings();

        private void Awake()
        {
            bumperLogic = new BumperLogic(bumperSettings);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            bumperLogic.TryPush(other.attachedRigidbody,this.transform);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            bumperLogic.TryPush(collision.rigidbody,this.transform);
        }
    }
}