using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class BulletMoveStayPosition : BaseBulletMoveCtrl<BulletMoveStayPosition>
    {
        public float timeStay;

        public override bool OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing, Transform homingTarget,
            float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume, float pauseTime,
            float resumeTime, UbhUtil.AXIS axisMove)
        {
            base.OnStartMove(speed, angle, accelSpeed, accelTurn, homing, homingTarget, homingAngleSpeed, wave, waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove);
            if (timeStay <= 0)
            {
                OnArrived();
            }
            else
            {
                bullet.StartCoroutine(WaitForArrived());
            }
            return false;
        }

        private IEnumerator WaitForArrived()
        {
            yield return new WaitForSeconds(timeStay);
            OnArrived();
        }

        public override IBulletMoveCtrl Clone()
        {
            var clone = (BulletMoveStayPosition)base.Clone();
            clone.timeStay = timeStay;
            return clone;
        }
    }
}