using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class AbilityUpgradeShooterLaserParam : AbilityUpgradeController<AbilityUpgradeShooterLaserParam>,
        IUpgradeSubShooter
    {
        public ValueModified valueModified;
        public LaserParam laserParam;
        private List<ILaserConfig> _baseShots = new();
        private List<float> _originValue;

        protected override void DoUpgrade()
        {
            UpgradeShooter(_abilityRuntimeCtrl._shotControllers
                .SelectMany(x=> x._ShotList)
                .Where(x=> x.isEnable).Select(x=>x._ShotObj)
                );
        }

        private void UpgradeShooter(IEnumerable shots)
        {
            _baseShots = new List<ILaserConfig>();
            _originValue = new List<float>();
            foreach (var shot in shots)
            {
                if (shot is ILaserConfig shotLaser)
                {
                    bool valid = true;
                    float originValue = 0f;
                    switch (laserParam)
                    {
                        case LaserParam.Duration:
                            originValue = shotLaser.GetCurrentLaserDuration();
                            shotLaser.UpdateLaserDuration(valueModified.GetValue(originValue));
                            break;
                        case LaserParam.SizeWidth:

                            break;
                        default:
                            valid = false;
                            break;
                    }

                    if (valid)
                    {
                        _originValue.Add(originValue);
                        _baseShots.Add(shotLaser);
                    }
                }
            }
        }

        protected override void DoDownGrade()
        {
            for (int i = 0; i < _baseShots.Count; i++)
            {
                switch (laserParam)
                {
                    case LaserParam.Duration:
                        _baseShots[i].UpdateLaserDuration(_originValue[i]);
                        break;
                    case LaserParam.SizeWidth:
                        // _baseShots[i].UpdateLaserDuration(_originValue[i]);
                        break;
                    default:
                        return;
                }
            }
        }


        public void DoUpgrade(Transform root)
        {
            UpgradeShooter(root.GetComponentsInChildren<UbhBaseShot>());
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
            var clone = (AbilityUpgradeShooterLaserParam)base.Clone();
            clone.valueModified = this.valueModified.Clone();
            clone.laserParam = this.laserParam;
            return clone;
        }


        public enum LaserParam
        {
            Duration,
            SizeWidth
        }
    }
}