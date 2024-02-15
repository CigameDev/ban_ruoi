using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class ModifiedShotParam : BaseModifiedShotParam<ModifiedShotParam>
    {
        public ValueModified valueModified;
        private float _originValue;
        public ShotParam targetParam;
        private CharacterStatComponentAgent _modHelper;

        public override void DoModified(UbhBaseShot shot)
        {
            switch (targetParam)
            {
                case ShotParam.Damage:
                    _modHelper = LogicUtils.AddBuffStat(shot.gameObject, valueModified, StatType.damage, this);
                    // float newValue = (int)valueModified.GetValue(shot.damage);
                    // _originValue = shot.damage;
                    // shot.damage = newValue;
                    break;
                default:
                    break;
            }
        }

        public override void UnDoModified(UbhBaseShot shot)
        {
            switch (targetParam)
            {
                case ShotParam.Damage:
                    // shot.damage = _originValue;
                    _modHelper.RemoveStatModified(this);
                    break;
                default:
                    break;
            }
        }

        public override IModifiedShotParam Clone()
        {
            var clone = (ModifiedShotParam)base.Clone();
            clone.valueModified = valueModified;
            clone.targetParam = targetParam;
            return clone;
        }

        public enum ShotParam
        {
            Damage
        }
    }
}