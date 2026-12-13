using System;
using System.Collections;
using System.Collections.Generic;
using Project.Core.Bumper;
using UnityEngine;

namespace Project.Gameplay.Bumper
{
    public class BumperVisual : MonoBehaviour
    { 
        private BumperRuntime bumperRuntime;
        private AudioSource audioSource;
        [SerializeField] private ParticleSystem VFX;
        [SerializeField] private List<GameObject> bimbmbom;
        [SerializeField] private float popDuration = 0.5f;

        private Coroutine _activeRoutine;

        private void Awake()
        {
            bumperRuntime = GetComponent<BumperRuntime>();
            audioSource = GetComponent<AudioSource>();
            if (VFX != null)
                VFX.Stop();
        }

        private void Start()
        {
            SetAllBimBamBomActive(false);
        }

        private void OnEnable()
        {
            if (bumperRuntime != null)
                bumperRuntime.VisualEffect += Effect;
        }

        private void OnDisable()
        {
            if (bumperRuntime != null)
                bumperRuntime.VisualEffect -= Effect;

            if (_activeRoutine != null)
            {
                StopCoroutine(_activeRoutine);
                _activeRoutine = null;
            }
        }

        private void Effect()
        {
            if (VFX != null)
                VFX.Play();

            if (audioSource != null)
                audioSource.Play();

            TriggerText();
        }

        private void TriggerText()
        {
            if (bimbmbom == null || bimbmbom.Count == 0)
                return;

            if (_activeRoutine != null)
                StopCoroutine(_activeRoutine);

            _activeRoutine = StartCoroutine(ShowAllTemporarily(popDuration));
        }

        private IEnumerator ShowAllTemporarily(float duration)
        {
            SetAllBimBamBomActive(true);
            yield return new WaitForSeconds(duration);
            SetAllBimBamBomActive(false);
            _activeRoutine = null;
        }

        private void SetAllBimBamBomActive(bool active)
        {
            if (bimbmbom == null)
                return;

            foreach (var b in bimbmbom)
            {
                if (b != null)
                    b.SetActive(active);
            }
        }
    }
}