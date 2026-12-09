using System;
using UnityEngine;

namespace Project.Gameplay
{
    //comme les autres une data c'est mieux je trouve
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
        //bon pareil que le reste autant creer direct dans la logique
        public LauncherLogic(LauncherSettings settings)=> this.settings = settings;
        
        public bool isCharging  { get; private set; }
        public float charge { get; set; } // manque le private
        
        //se connecter direct en logique
        public void Load(bool pressed) => isCharging = pressed;

        //en vrai a voir si on peut pas utiliser mes timer et
        //juste faire le tick a chaque frame du timer
        public void Tick(float dt)
        {
            if (isCharging) return;
            //ok c'est bizarre de faire ça
            //avec mes timers ça sera eviter de base normalement
            //(je les met demain et fait y moi penser si je l'ai pas fait)
            float rate = settings.chargeDuration > 0.001f ? 1f / settings.chargeDuration : 1f;
            charge = Mathf.Clamp01(charge + rate * dt);
        }

        //se connecter en logique
        public bool TryToFire(out float power)
        {
            power = 0f;
            if (!isCharging) return false;

            //en vrai pas con du tout
            power = Mathf.Lerp(settings.minPower, settings.maxPower, charge);
            isCharging = false;
            charge = 0f;
            return true;
        }
    }
}