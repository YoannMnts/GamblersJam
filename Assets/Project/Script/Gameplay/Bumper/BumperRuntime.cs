using System;
using Project.Gameplay;
using Project.Gameplay.Bumper;
using UnityEngine;
using UnityEngine.VFX;

namespace Project.Core.Bumper
{
    public class BumperRuntime : MonoBehaviour
    {
        private BumperLogic bumperLogic;
        
        [SerializeField] private BumperData bumperSettings;
        public event Action VisualEffect;

        private void Awake()
        {
            bumperLogic = new BumperLogic(bumperSettings);
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            if(!other.collider.TryGetComponent<BallRuntime>(out var runtime))
                return;

            var collider = runtime.selfCollider;
            var force = bumperLogic.Repulse(collider.attachedRigidbody.worldCenterOfMass,this.transform);
            collider.attachedRigidbody.AddForce(force * bumperSettings.impulseForce, ForceMode2D.Impulse);
            ScoreManager.WinPoint(bumperSettings.winScore);
            VisualEffect?.Invoke();
        }
    }
}