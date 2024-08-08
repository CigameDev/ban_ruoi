using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using UnityEngine;

namespace SpaceShip.Core
{
    public class AbilityAttackPatternLaser : AbilityAttackPatternController
    {
        public CharacterStatComponent shotNormal;
        public CharacterStatComponent shotFinal;

        private bool _isFinal;

        public bool IsFinal
        {
            get { return _isFinal; }
            set { _isFinal = value; }
        }

        public FloatVariable finalDuration;
        public FloatVariable finalCooldown;
        private Coroutine _corouFinal;
        
        public override void SetActive(bool active)
        {
            base.SetActive(active);
            StopAllCoroutines();
            if (active)
            {
                if (IsFinal)
                {
                    StartCoroutine(PeriodShotFinal());
                }
            }
        }

        private IEnumerator PeriodShotFinal()
        {
            while (true)
            {
                yield return new WaitForSeconds(finalCooldown);
                shotNormal.ForceRaiseEndLife();
                shotFinal.GetComponent<UbhBaseShot>().Shot();
                yield return new WaitForSeconds(finalDuration);
                shotFinal.ForceRaiseEndLife();
                shotNormal.GetComponent<UbhBaseShot>().Shot();
            }
        }
    }
}