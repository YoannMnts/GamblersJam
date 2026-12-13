using System;
using System.Collections.Generic;
using Goblfin;
using Project.Core.PoolObjectSysteme;
using UnityEngine;

namespace Project.Gameplay
{
    public class BallManager : MonoBehaviour
    {
        public static BallManager instance { get; private set; }
        private static Dictionary<Ball, BallRuntime> currentBalls =  new ();

        [SerializeField]
        private Transform ballRoot;
        
        [SerializeField]
        private BallData ballData;
        
        [SerializeField]
        private PoolManager poolManager;
        
        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;    
            }

            instance = this;
            currentBalls.Clear();
            CreateBall();
        }

        public void CreateBalls(int number)
        {
            for (int i = 0; i < number; i++)
            {
                CreateBall();
            }
        }
        
        public void CreateBall()
        {
            var ballLogic = new Ball(ballData);
            var runtime = poolManager.SpawnerBall(typeof(BallRuntime), ballData.ballPrefab.gameObject);

            if (!runtime.TryGetComponent<BallRuntime>(out var runtimeBall))
            {
                Destroy(runtime);
                return;
            }
            
            runtime.transform.SetParent(ballRoot);
            runtimeBall.Setup(ballLogic);
            currentBalls.Add(ballLogic, runtimeBall);
        }

        public void RemoveBall(Ball ball)
        {
            currentBalls.Remove(ball);
        }

        public void RemoveBall(GameObject ball)
        {
            PrefabPool.Release(ball.gameObject);
        }

        public bool TryGetBall(Ball ball, out BallRuntime runtime)
        {
            return currentBalls.TryGetValue(ball, out runtime);
        }
        
        private void OnDestroy()
        {
            if (instance == this) instance = null;
            currentBalls.Clear();
        }
    }
}