using System;
using System.Collections.Generic;
using SpaceShip.SO_Data;
using UnityEngine;

namespace SpaceShip.Core
{
    /// <summary>
    /// add custom behavior on bullet
    /// </summary>
    [System.Serializable]
    public class AbilityUpgradeBulletBehavior : AbilityUpgradeController<AbilityUpgradeBulletBehavior>,
        IUpgradeSubShooter,IDatabaseUpdate
    {
        [SerializeReference] public IBulletBehavior bulletBehavior;
        public bool dbReload;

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
            clone.dbReload = dbReload;
            return clone;
        }

        public object BuildUpgradeController(string[] configs)
        {
            if (bulletBehavior == null || bulletBehavior is not IDatabaseUpdate databaseUpdate) return null;
            var clone =  (AbilityUpgradeBulletBehavior)(Clone());
            clone.priority = Convert.ToInt32(configs[2]);
            clone.bulletBehavior = (IBulletBehavior)databaseUpdate.BuildUpgradeController(configs);
            return clone;
        }

        public void DoUpdate(string[] infoConfigs)
        {
            (bulletBehavior as IDatabaseUpdate)?.DoUpdate(infoConfigs);
        }

        public void SetCanReload(bool canReload)
        {
            dbReload = canReload;
        }

        public bool IsCanReload()
        {
            return dbReload && (bulletBehavior == null ||
                   (bulletBehavior is IDatabaseUpdate databaseUpdate && databaseUpdate.IsCanReload()));
        }

        public override string GetDescriptionDev()
        {
            return $"{base.GetDescriptionDev()}/{bulletBehavior?.GetType().Name}";
        }
    }
}