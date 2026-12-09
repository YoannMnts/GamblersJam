using System;
using Project.Gameplay.Bumper;
using UnityEngine;

namespace Project.Core.Bumper
{
    public class BumperRuntime : MonoBehaviour
    {
        private BumperLogic bumperLogic;
        private BumperLogicSettings bumperSettings =  new BumperLogicSettings();
        public event Action<int>WinPoint;
        private void Awake()
        {
            bumperLogic = new BumperLogic(bumperSettings);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            bumperLogic.TryPush(other.attachedRigidbody,this.transform);
            WinPoint?.Invoke(bumperLogic.WinPoint(0));
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            bumperLogic.TryPush(collision.rigidbody,this.transform);
        }
    }
}