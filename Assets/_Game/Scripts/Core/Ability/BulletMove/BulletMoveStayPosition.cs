using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class BulletMoveStayPosition : BaseBulletMoveCtrl<BulletMoveStayPosition>
    {
        [ShowIf("@timeStayVar == null")]
        public float timeStay;
        public FloatVariable timeStayVar;
        public override bool OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing, Transform homingTarget,
            float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume, float pauseTime,
            float resumeTime, UbhUtil.AXIS axisMove)
        {
            base.OnStartMove(speed, angle, accelSpeed, accelTurn, homing, homingTarget, homingAngleSpeed, wave, waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove);

            var timeStayActual = timeStayVar != null ? timeStayVar.Value : timeStay;
            if (timeStayActual <= 0)
            {
                OnArrived();
            }
            else
            {
                bullet.StartCoroutine(WaitForArrived(timeStayActual));
            }
            return false;
        }

        private IEnumerator WaitForArrived(float timeWait)
        {
            yield return new WaitForSeconds(timeWait);
            OnArrived();
        }

        public override IBulletMoveCtrl Clone()
        {
            var clone = (BulletMoveStayPosition)base.Clone();
            clone.timeStay = timeStay;
            clone.timeStayVar = timeStayVar;
            return clone;
        }
    }
}