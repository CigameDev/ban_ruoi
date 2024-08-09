using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.Core
{
    public class BaseAbilityAttackPatternController : AbilityShooterRuntimeController
    {
        public AbilityAttackPatternController atkParternController;

        protected override IEnumerator IERefresh()
        {
            if (atkParternController != null)
            {
                atkParternController.Refresh();
                _shotControllers = GetComponentsInChildren<UbhShotCtrl>().ToList();
            }

            yield return base.IERefresh();
            if (atkParternController != null)
                atkParternController.SetActive(Active);
        }
    }
}