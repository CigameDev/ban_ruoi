using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
    [AddComponentMenu("UniBulletHell/Shot Pattern/Random Shot Target")]
    public class UbhRandomShotTarget : UbhLinearLockOnShotRadius, ICustomFindTarget
    {
        [SerializeReference] public ISelectPosition selectPosition;

        public ISelectPosition SelectPosition
        {
            get
            {
                if (selectPosition == null)
                {
                    selectPosition = new SimpleSelectTarget();
                }

                return selectPosition;
            }
        }

        protected override Vector3 GetTarget()
        {
            var target = Vector3.zero;
            SelectPosition.GetTarget(out target);
            return target;
        }

        protected override void AimTarget()
        {
            //just to ignore check 
            _TargetTransform = this.transform;
        }

        public void UpdateSelectTargetPattern(ISelectPosition _selectPosition)
        {
            this.selectPosition = _selectPosition;
        }

        public ISelectPosition GetCurrentSelectTargetPattern()
        {
            return selectPosition;
        }
    }
}