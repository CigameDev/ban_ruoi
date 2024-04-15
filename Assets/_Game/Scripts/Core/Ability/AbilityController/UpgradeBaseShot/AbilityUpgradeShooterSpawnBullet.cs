using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class AbilityUpgradeShooterSpawnBullet : AbilityUpgradeController<AbilityUpgradeShooterSpawnBullet>
    {
        [SerializeReference] public IShotBulletCtrl shotBulletCtrl;
        private List<AbilityBaseUbhShot> _baseShots = new();
        private List<IShotBulletCtrl> _originShotBulletCtrlLst;

        protected override void DoUpgrade()
        {
            _baseShots = new List<AbilityBaseUbhShot>();
            _originShotBulletCtrlLst = new List<IShotBulletCtrl>();
            foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            {
                foreach (var shot in shotCtrl._ShotList)
                {
                    if (shot._ShotObj is AbilityBaseUbhShot abilityBaseUbhShot)
                    {
                        if(!shot.isEnable) continue;
                        _originShotBulletCtrlLst.Add(abilityBaseUbhShot.shotBulletCtrl);
                        _baseShots.Add(abilityBaseUbhShot);
                        abilityBaseUbhShot.ShotBulletCtrl = shotBulletCtrl.Clone();
                    }
                }
            }
        }

        protected override void DoDownGrade()
        {
            for (int i = 0; i < _baseShots.Count; i++)
            {
                _baseShots[i].shotBulletCtrl = _originShotBulletCtrlLst[i];
            }
        }


        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShooterSpawnBullet)base.Clone();
            clone.shotBulletCtrl = shotBulletCtrl.Clone();
            return clone;
        }
    }
}