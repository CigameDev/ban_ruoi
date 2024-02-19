using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class BulletMoveFollowTarget : BaseBulletMoveCtrlTargetSupply<BulletMoveToTarget>
    {
        public override bool OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing,
            Transform homingTarget,
            float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume,
            float pauseTime,
            float resumeTime, UbhUtil.AXIS axisMove)
        {
            base.OnStartMove(speed, angle, accelSpeed, accelTurn, homing, homingTarget, homingAngleSpeed, wave,
                waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove);
            bullet.StartCoroutine(FollowTarget(bullet.transform));
            return false;
        }

        private IEnumerator FollowTarget(Transform bulletTransform)
        {
            while (true)
            {
                bullet.transform.position = SupplyPosition.GetPosition();
                yield return new WaitForFixedUpdate();
            }
            yield return null;
        }

        public override IBulletMoveCtrl Clone()
        {
            var clone = (BulletMoveFollowTarget)base.Clone();
            return clone;
        }

        protected override void OnTargetLost()
        {
        }
    }
}