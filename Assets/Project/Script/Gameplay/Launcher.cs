using System.Collections.Generic;
using Project.Core;
using Project.Core.Project.Script.Core;
using UnityEngine;

namespace Project.Gameplay
{
    public class Launcher : MonoBehaviour
    {
        [SerializeField] private GameManager pressed;
        
        [Header("Launch Settings")]
        [SerializeField] private float chargeDuration = 3f;
        [SerializeField] private float minPower= 1.2f;
        [SerializeField] private float maxPower = 50f;
        
        [Header("Ball Detection")]
        [SerializeField] private string ballTag = "Ball";
        [SerializeField] private List<Rigidbody2D> targetBall;
        private bool isCharging;
        
        private float charge;

        private void OnEnable()
        {
            pressed.ReloadPressed += Load;
            pressed.ReloadUnPressed += Fire;
        }

        private void OnDisable()
        {
            pressed.ReloadPressed -= Load;
            pressed.ReloadUnPressed -= Fire;
        }

        private void Update()
        {
            if (!isCharging) return;
            float rate = chargeDuration > 0.001f ? 1f / chargeDuration : 1f;
            charge = Mathf.Clamp01(charge + rate * Time.deltaTime);
        }

        private void Load()
        {
            isCharging = true;
        }

        private void Fire()
        {
            if (!isCharging) return;

            isCharging = false;
            float impulse = Mathf.Lerp(minPower, maxPower, charge);
            charge = 0f;

            PushBall(impulse);
        }

        private void PushBall(float impulse)
        {
            if (targetBall.Count == 0) return;

            Vector2 dir = Vector2.up.sqrMagnitude > 0.0001f
                ? Vector2.up.normalized
                : Vector2.up;
            
            foreach (var ball in targetBall)
            {
                ball.linearVelocity = Vector2.zero;
                ball.AddForce(dir * impulse, ForceMode2D.Impulse);
            }
            
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.attachedRigidbody != null && other.CompareTag(ballTag))
                targetBall.Add(other.attachedRigidbody);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.attachedRigidbody != null && other.CompareTag(ballTag))
                targetBall.Remove(other.attachedRigidbody);
        }
    }
    
}
