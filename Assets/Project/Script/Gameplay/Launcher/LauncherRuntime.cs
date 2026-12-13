using System.Collections.Generic;
using PrimeTween;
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
        [SerializeField] private Transform plunger;
        [SerializeField] private AudioSource booster;

        private LauncherLogic Logic;
        private Tween plungerTween;
        private float restY;

        private void Awake()
        {
            Logic = new LauncherLogic(logicSettings);
            restY = plunger.localPosition.y;
            booster =  GetComponent<AudioSource>();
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
            
            plungerTween.Stop();
            SetPlungerY(restY);
        }
        private void Update()
        {
            Logic.Tick(Time.deltaTime);

            if (Logic.isCharging)
                SetPlungerY(Mathf.Lerp(restY, restY - 0.5f, Logic.Charge01));
        }
        
        private void Release()
        {
            plungerTween.Stop();
            plungerTween = Tween.LocalPositionY(plunger, restY, 0.12f, Ease.OutBack);
        }

        private void SetPlungerY(float y)
        {
            var p = plunger.localPosition;
            p.y = y;
            plunger.localPosition = p;
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.attachedRigidbody != null && other.gameObject.GetComponent<BallRuntime>())
            {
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
            booster.Play();
            Release();
            if (targetBalls.Count == 0) return;

            Vector2 dir = Vector2.up.sqrMagnitude > 0.0001f
                ? Vector2.up.normalized
                : Vector2.up;
            
            foreach (var ball in targetBalls)
                ball.AddForce(dir * impulse, ForceMode2D.Impulse);
        }
    }
}
