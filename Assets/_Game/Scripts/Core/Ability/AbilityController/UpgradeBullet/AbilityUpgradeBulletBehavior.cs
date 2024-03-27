using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    /// <summary>
    /// add custom behavior on bullet
    /// </summary>
    [System.Serializable]
    public class AbilityUpgradeBulletBehavior : AbilityUpgradeController<AbilityUpgradeBulletBehavior>,
        IUpgradeSubShooter
    {
        [SerializeReference] public IBulletBehavior bulletBehavior;

        private List<UbhBaseShot> _baseShots = new();
        private IBulletBehavior _cacheBulletBehavior;
        [SerializeReference] public IFilterShotCtrlAbility filterShotCtrlAbility;

        public IFilterShotCtrlAbility FilterShotCtrlAbility
        {
            get
            {
                if (filterShotCtrlAbility == null)
                {
                    filterShotCtrlAbility = new FilterGetAllShot();
                }

                return filterShotCtrlAbility;
            }
        }

        protected override void DoUpgrade()
        {
            foreach (var shot in FilterShotCtrlAbility.GetValidShot(_abilityRuntimeCtrl))
            {
                Debug.Log($"Bullet Behavior Apply Upgrade {shot.gameObject.name} {shot.GetInstanceID()}");
                _baseShots.Add(shot);
                _baseShots[^1].OnBulletReady += OnBulletReady;
            }
        }

        private void OnBulletReady(UbhBullet bullet)
        {
            _cacheBulletBehavior = bulletBehavior.Clone();
            bullet.AddBulletBehavior(_cacheBulletBehavior);
        }


        protected override void DoDownGrade()
        {
            foreach (var shot in _baseShots)
            {
                shot.OnBulletReady -= OnBulletReady;
            }

            _baseShots.Clear();
        }

        public void DoUpgrade(Transform root)
        {
            foreach (var shot in root.GetComponentsInChildren<UbhBaseShot>())
            {
                _baseShots.Add(shot);
                _baseShots[^1].OnBulletReady += OnBulletReady;
            }
        }

        public void DoDowngrade(Transform root)
        {
            DoDownGrade();
        }

        IUpgradeSubShooter IUpgradeSubShooter.Clone()
        {
            return (IUpgradeSubShooter)Clone();
        }

        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeBulletBehavior)base.Clone();
            clone.bulletBehavior = this.bulletBehavior.Clone();
            return clone;
        }
    }
}