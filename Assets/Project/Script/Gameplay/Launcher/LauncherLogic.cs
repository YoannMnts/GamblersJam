using System;
using UnityEngine;

namespace Project.Gameplay
{
    
    
    public class LauncherLogic
    {
        public readonly LauncherData settings;
        public LauncherLogic(LauncherData settings) => this.settings = settings;

        public bool isCharging  { get; private set; }
        private float charge { get; set; }
        public float Charge01 => charge;
        
        public event Action<float> FireBall;

        public void OnEnable()
        {
            InputManager.ReloadPressed += Load;
            InputManager.ReloadUnPressed += Fire;
        }

        public void OnDisable()
        {
            InputManager.ReloadPressed -= Load;
            InputManager.ReloadUnPressed -= Fire;
        }
        public void Load(bool pressed)
        {
            isCharging = pressed;
            Debug.Log(isCharging);
        }

        public void Tick(float dt)
        {
            if (!isCharging) return;
            float rate = settings.chargeDuration > 0.001f ? 1f / settings.chargeDuration : 1f;
            charge = Mathf.Clamp01(charge + rate * dt);
            Debug.Log(charge);
        }
        
        private void Fire()
        {
            if (!isCharging) return;
            float power = Mathf.Lerp(settings.minPower, settings.maxPower, charge);
            Debug.Log(power);
            FireBall?.Invoke(power);
            isCharging = false;
            charge = 0f;
        }
    }
}