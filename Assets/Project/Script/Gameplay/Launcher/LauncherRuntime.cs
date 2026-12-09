using System.Collections.Generic;
using Project.Core;
using UnityEngine;

namespace Project.Gameplay.Launcher
{
    //j'ai l'impression que tout t'es runtime c'est des manager enfaite,
    //ce qui en soit est pas mal mais ils sont ancrer dans le Runtime
    public class LauncherRuntime : MonoBehaviour
    {
        [SerializeField] private GameManager pressed;
        
        [Header("Ball Detection")]
        //tous ce qui ets list, tableau, dictionnaire met un "s" a la fin stp, c'est plus comprehensible pour un lecteur
        [SerializeField] private List<Rigidbody2D> targetBall;
        [SerializeField] private LauncherSettings logicSettings;

        private LauncherLogic Logic;

        private void Awake()
        {
            Logic = new LauncherLogic(logicSettings);
        }

        private void OnEnable()
        {
            pressed.ReloadPressed += Logic.Load;
            pressed.ReloadUnPressed += Fire;
        }

        private void OnDisable()
        {
            pressed.ReloadPressed -= Logic.Load;
            pressed.ReloadUnPressed -= Fire;
        }

        private void Update() => Logic.Tick(Time.deltaTime);
        
        public void Fire()
        {
            if (Logic.TryToFire(out float impulse))
                PushBalls(impulse);
        }
        
        private void PushBalls(float impulse)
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
            if (other.attachedRigidbody != null && other.gameObject.GetComponent<BilleSetup>())
                targetBall.Add(other.attachedRigidbody);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.attachedRigidbody != null && other.gameObject.GetComponent<BilleSetup>())
                targetBall.Remove(other.attachedRigidbody);
        }
    }
    
}
