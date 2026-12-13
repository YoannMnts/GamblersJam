using System;
using Project.Core.Bumper;
using UnityEngine;

namespace Project.Gameplay.Bumper
{
    public class BumperVisual : MonoBehaviour
    { 
        private BumperRuntime bumperRuntime;
       private AudioSource audioSource;
       [SerializeField] ParticleSystem VFX;

        private void Awake()
        {
            bumperRuntime = GetComponent<BumperRuntime>();
            audioSource = GetComponent<AudioSource>();
            VFX.Stop();
        }

        private void OnEnable()
        {
            bumperRuntime.VisualEffect += Effect;
        }

        private void OnDisable()
        {
            bumperRuntime.VisualEffect -= Effect;
        }

        private void Effect()
        {
            VFX.Play();
            audioSource.Play();
        }
    }
}