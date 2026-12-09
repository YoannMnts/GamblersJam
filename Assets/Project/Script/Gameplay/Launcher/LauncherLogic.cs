using System;
using UnityEngine;

namespace Project.Gameplay
{
    [Serializable]
    public class LauncherSettings
    {
        public float chargeDuration = 3f;
        public float minPower= 1.2f;
        public float maxPower = 50f;
    }
    public class LauncherLogic
    {
        private readonly LauncherSettings settings;
        public LauncherLogic(LauncherSettings settings)=> this.settings = settings;
        
        public bool isCharging  { get; private set; }
        public float charge { get; set; }
        
        public void Load(bool pressed) => isCharging = pressed;

        public void Tick(float dt)
        {
            if (isCharging) return;
            float rate = settings.chargeDuration > 0.001f ? 1f / settings.chargeDuration : 1f;
            charge = Mathf.Clamp01(charge + rate * dt);
        }

        public bool TryToFire(out float power)
        {
            power = 0f;
            if (!isCharging) return false;

            power = Mathf.Lerp(settings.minPower, settings.maxPower, charge);
            isCharging = false;
            charge = 0f;
            return true;
        }
    }
}