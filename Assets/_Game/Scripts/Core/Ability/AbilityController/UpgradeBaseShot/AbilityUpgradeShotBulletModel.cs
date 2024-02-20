using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class AbilityUpgradeShotBulletModel : AbilityUpgradeController<AbilityUpgradeShotBulletModel>
    {
        public GameObject prefabBullet;

        private List<UbhBaseShot> _baseShots = new();

        protected override void DoUpgrade()
        {
            _baseShots.Clear();
            foreach (var shot in _abilityRuntimeCtrl.GetComponentsInChildren<UbhBaseShot>())
            {
                _baseShots.Add(shot);
                shot.SupplyBullet = GetBulletPrefab;
            }
            // foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
            // {
            //     foreach (var shot in shotCtrl._ShotList)
            //     {
            //     }
            // }
        }

        private GameObject GetBulletPrefab()
        {
            return prefabBullet;
        }

        protected override void DoDownGrade()
        {
            foreach (var shot in _baseShots)
            {
                if (shot.SupplyBullet == GetBulletPrefab)
                {
                    shot.SupplyBullet = null;
                }
            }

            _baseShots.Clear();
        }

        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShotBulletModel)base.Clone();
            clone.prefabBullet = this.prefabBullet;
            return clone;
        }
    }
}