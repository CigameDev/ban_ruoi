using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class BulletMoveMissile : BaseBulletMoveCtrlTargetSupply<BulletMoveMissile>, IMoveMemory
    {
        public float angle;
        private Vector3 curvePointOffset;
        public float oppositePos = 1;
        public bool isEnemyMissle = false;
        public float speedPhase1;
        public float speedAfterLock;
        [Range(-1f, 0f)]
        private bool _useLastTargetPos = false;
        private Vector3 _lastTargetPos;

        public override bool OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing,
            Transform homingTarget,
            float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume,
            float pauseTime,
            float resumeTime, UbhUtil.AXIS axisMove)
        {
            base.OnStartMove(speed, angle, accelSpeed, accelTurn, homing, homingTarget, homingAngleSpeed, wave,
                waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove);
            _useLastTargetPos = false;
            // CancelOriginBulletMove();
            var settings = GameServiceManager.Instance.weaponSettings;
            curvePointOffset = settings.missleCurveOffset;
            bullet.StartCoroutine(MoveCoroutine(UbhUtil.AXIS.X_AND_Y, bullet.transform, angle));
            return false;
        }


        private Vector3 TargetPos
        {
            get
            {
                if (_useLastTargetPos)
                {
                    return _lastTargetPos;
                }

                if (SupplyPosition.IsHasValidPosition())
                {
                    _lastTargetPos = SupplyPosition.GetPosition();
                    // Debug.DrawLine(bullet.transform.position,_lastTargetPos,Color.green,1f);
                    return _lastTargetPos;
                }

                return new Vector3(0, 100f, 0);
            }
        }

        public IEnumerator MoveCoroutine(UbhUtil.AXIS axisMove, Transform targetCtrl, float angle)
        {
            var settings = GameServiceManager.Instance.weaponSettings;
            if (axisMove == UbhUtil.AXIS.X_AND_Z)
            {
                targetCtrl.SetEulerAnglesY(0f - angle);
            }
            else
            {
                targetCtrl.SetEulerAnglesZ(angle);
            }

            float selfTimeCount = 0f;
            float selfFrameCnt = 0f;
            /*if (TargetPos.x < 0)
            {
                curvePointOffset = new Vector3(curvePointOffset.x * oppositePos, curvePointOffset.y, 0);
            }
            else if (TargetPos.x >= 0 && oppositePos != -1)
            {
                curvePointOffset = new Vector3(curvePointOffset.x * oppositePos * -1, curvePointOffset.y, 0);
            }*/
            /*oppositePos = bullet.SourceShot.
            curvePointOffset = new Vector3(curvePointOffset.x * oppositePos, curvePointOffset.y, 0);*/
            
            curvePointOffset = new Vector3(curvePointOffset.x * targetCtrl.up.x, curvePointOffset.y, 0);
            var curvePoint = targetCtrl.position + curvePointOffset;
            var curPos = targetCtrl.position;
            Vector3 startingPosition = curvePoint;
            while (true)
            {
                if (selfFrameCnt < 1f && selfFrameCnt >= 0f)
                {
                    var curveSpeed = settings.missleSpeed;
                    if (isEnemyMissle && speedPhase1 > 0) curveSpeed = speedPhase1;
                    selfFrameCnt += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime * curveSpeed;
                    Vector3 m1 = Vector3.Lerp(curPos, curvePoint, selfFrameCnt);
                    Vector3 m2 = Vector3.Lerp(curvePoint, TargetPos, selfFrameCnt);

                    float angleFromTwoPosition = UbhUtil.GetAngleFromTwoPosition(m1, m2, axisMove);

                    targetCtrl.position = Vector3.Lerp(m1, m2, selfFrameCnt);
                    targetCtrl.SetEulerAnglesZ(angleFromTwoPosition);
                }
                else
                {
                    targetCtrl.position += targetCtrl.up.normalized * (speedAfterLock * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime);
                }

                yield return 0;
                selfTimeCount += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
                // if (Vector2.Distance(targetCtrl.position, TargetPos) < 0.1f)
                if (selfFrameCnt >= 1)
                // if (Vector2.Distance(startingPosition, targetCtrl.position) >
                //     Vector2.Distance(startingPosition, TargetPos))
                {
                    OnArrived();
                    yield break;
                }
                // if (pauseAndResume && pauseTime >= 0f && resumeTime > pauseTime)
                // {
                // 	for (; pauseTime <= selfTimeCount && selfTimeCount < resumeTime; selfTimeCount += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime)
                // 	{
                // 		yield return 0;
                // 	}
                // }
            }
        }

        public override IBulletMoveCtrl Clone()
        {
            var clone = (BulletMoveMissile)base.Clone();
            clone.angle = angle;
            clone.oppositePos = oppositePos;
            clone.isEnemyMissle = isEnemyMissle;
            clone.speedPhase1 = speedPhase1;
            clone.speedAfterLock = speedAfterLock;
            return clone;
        }

        public override void OnTargetLost()
        {
            //should shot to position and dont care target
            _useLastTargetPos = true;
        }

        public MemoryDataMove GetCurrentMemoryDataMove(MemoryDataMove memory)
        {
            memory.speed = speedAfterLock;
            return memory;
        }
    }
}