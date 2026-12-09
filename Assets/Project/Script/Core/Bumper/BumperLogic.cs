using System;
using UnityEngine;

namespace Project.Gameplay.Bumper
{
    [Serializable]
    public class BumperLogicSettings
    {
        [Header("Propulsion")]
        public float impulseForce = 8f;
        public bool pushAwayFromCenter = true;
        public Vector2 customDirection = Vector2.up;
        public bool resetVelocityBeforePush = false;

        [Header("Filter")]
        [SerializeField]
        public string ballTag = "Ball";
        
        [Header("Score")]
        public int winScore = 10;
    }
    public class BumperLogic
    {
        public readonly BumperLogicSettings BumperSettings;
        public BumperLogic (BumperLogicSettings bumperSettings) => BumperSettings = bumperSettings;
        
        public void TryPush(Rigidbody2D ball,Transform self)
        {
            if (ball == null) return;
            if (!string.IsNullOrEmpty(BumperSettings.ballTag) && !ball.CompareTag(BumperSettings.ballTag)) return;

            Vector2 dir = BumperSettings.pushAwayFromCenter
                ? (ball.worldCenterOfMass - (Vector2)self.position).normalized
                : BumperSettings.customDirection.normalized;

            if (dir.sqrMagnitude < 0.0001f)
                dir = Vector2.up;

            if (BumperSettings.resetVelocityBeforePush)
                ball.linearVelocity = Vector2.zero;

            ball.AddForce(dir * BumperSettings.impulseForce, ForceMode2D.Impulse);
        }

        public int WinPoint(int currentScore)
        {
            return currentScore+= BumperSettings.winScore;
        }
    }
}
