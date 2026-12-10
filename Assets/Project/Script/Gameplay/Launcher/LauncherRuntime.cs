using System.Collections.Generic;
using Project.Core;
using UnityEngine;

namespace Project.Gameplay.Launcher
{
    //j'ai l'impression que tout t'es runtime c'est des manager enfaite,
    //ce qui en soit est pas mal mais ils sont ancrer dans le Runtime
    public class LauncherRuntime : MonoBehaviour
    {
        [Header("Ball Detection")]
        [SerializeField] private List<Rigidbody2D> targetBalls;
        [SerializeField] private LauncherData logicSettings;

        private LauncherLogic Logic;
        

        private void Awake()
        {
            Logic = new LauncherLogic(logicSettings);
        }

        private void OnEnable()
        {
            Logic.OnEnable();
            Logic.FireBall += PushBalls;
        }

        private void OnDisable()
        {
            Logic.OnDisable();
            Logic.FireBall -= PushBalls;
        }
        private void Update() => Logic.Tick(Time.deltaTime);
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            Debug.Log($"Other attachedRigidbody : {other.attachedRigidbody}, BallRuntime : {other.gameObject.GetComponent<BallRuntime>()}");
            if (other.attachedRigidbody != null && other.gameObject.GetComponent<BallRuntime>())
            {
                Debug.Log("aaaaaaaa");
                targetBalls.Add(other.attachedRigidbody);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.attachedRigidbody != null && other.gameObject.GetComponent<BallRuntime>())
                targetBalls.Remove(other.attachedRigidbody);
        }
        
        private void PushBalls(float impulse)
        {
            if (targetBalls.Count == 0) return;

            Vector2 dir = Vector2.up.sqrMagnitude > 0.0001f
                ? Vector2.up.normalized
                : Vector2.up;
            
            foreach (var ball in targetBalls)
            {
                ball.AddForce(dir * impulse, ForceMode2D.Impulse);
            }
        }
    }
    
}
