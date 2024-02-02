using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
    public class SubControllerIncreaseLifeTimeBullet : BaseAbilitySubController<SubControllerIncreaseLifeTimeBullet>
    {
        public ValueModified valueModified;
        private List<int> _originValue;
        private List<UbhBaseShot> _shots;
        // [SerializeReference] public List<IModifiedShotParam> modifiedShotParams;

        protected override void OnActive()
        {
            _shots = new List<UbhBaseShot>();
            // _shots = _abilityShooterRuntime.GetComponentsInChildren<UbhBaseShot>(true).ToList();
            foreach (var sCtrl in _abilityShooterRuntime._shotControllers)
            {
                foreach (var s in sCtrl._ShotList)
                {
                    if (s._ShotObj != null)
                    {
                        _shots.Add(s._ShotObj);
                        _shots[^1].OnBulletReady += OnBulletReady;
                    }
                }
            }
        }

        private void OnBulletReady(UbhBullet bullet)
        {
            bullet.ChangeBulletLifeThisLife((int)valueModified.GetValue(bullet.bulletLife));
        }



        /*private void ApplyChangeShotParams()
        {
            foreach (var mod in modifiedShotParams)
            {
                mod.DoModified(_shot);
            }
        }

        private void UndoChangeShotParams()
        {
            for (int i = modifiedShotParams.Count - 1; i >= 0; i--)
            {
                modifiedShotParams[i].UnDoModified(_shot);
            }
        }

        private GameObject GetBullet()
        {
            return prefabBullet;
        }*/

        protected override void OnDeActive()
        {
            foreach (var s in _shots)
            {
                s.OnBulletReady -= OnBulletReady;
            }
        }

        public override IAbilitySubController Clone()
        {
            var clone = (SubControllerIncreaseLifeTimeBullet)base.Clone();
            clone.valueModified = this.valueModified.Clone();
            return clone;
        }
    }
	
}