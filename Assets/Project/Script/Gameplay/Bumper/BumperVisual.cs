using System;
using Project.Core.Bumper;
using UnityEngine;

namespace Project.Gameplay.Bumper
{
    public class BumperVisual : MonoBehaviour
    { 
        private BumperRuntime bumperRuntime;
       private AudioSource audioSource;

        private void Awake()
        {
            bumperRuntime = GetComponent<BumperRuntime>();
            audioSource = GetComponent<AudioSource>();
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
            audioSource.Play();
        }
    }
}