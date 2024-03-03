using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class BulletMoveCircle : BaseBulletMoveCtrl<BulletMoveCircle>
    {
        public bool isLocal;
        public float degreeSpdPerSpdUnit = 90f;
        public bool isReverseClock;

        private float _rotateSpd;

        public override IBulletMoveCtrl Clone()
        {
            var clone = (BulletMoveCircle)base.Clone();
            clone.isLocal = isLocal;
            clone.degreeSpdPerSpdUnit = degreeSpdPerSpdUnit;
            clone.isReverseClock = isReverseClock;
            return clone;
        }

        public override bool OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing,
            Transform homingTarget,
            float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume,
            float pauseTime,
            float resumeTime, UbhUtil.AXIS axisMove)
        {
            base.OnStartMove(speed, angle, accelSpeed, accelTurn, homing, homingTarget, homingAngleSpeed, wave,
                waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove);
            _rotateSpd = speed * degreeSpdPerSpdUnit;
            if (isLocal)
            {
                bullet.transform.SetParent(bullet.SourceShot.transform);
            }

            bullet.StartCoroutine(MoveCircle());
            return false;
        }

        private IEnumerator MoveCircle()
        {
            float step = Time.fixedDeltaTime;
            var spd = isReverseClock ? _rotateSpd : -_rotateSpd;
            spd *= step;
            while (true)
            {
                var pivotPos = bullet.SourceShot.transform.position;
                var curPosV = (bullet.transform.position - pivotPos);
                bullet.transform.position = pivotPos + Quaternion.Euler(0f, 0f, spd) *
                    (bullet.transform.position - pivotPos);
                bullet.transform.rotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.up, bullet.transform.position - pivotPos));
                yield return new WaitForFixedUpdate();
            }
        }
    }
}