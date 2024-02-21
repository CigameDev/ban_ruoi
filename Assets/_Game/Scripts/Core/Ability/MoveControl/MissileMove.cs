using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
    public class MissileMove : BaseMoveCtrl<MissileMove>
    {
        public float angle;
        private Vector3 curvePointOffset;
        public float oppositePos = 1;
        public bool isEnemyMissle = false;
        public float speedPhase1;
        public float speedAfterLock;

        public override void DoMove(Vector3 target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
            var settings = GameServiceManager.Instance.weaponSettings;
            curvePointOffset = settings.missleCurveOffset;
            monoBehaviour.StartCoroutine(MoveCoroutine(UbhUtil.AXIS.X_AND_Y, gameObject.transform, target));
        }

        public override void DoMove(ISupplyPosition target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
            DoMove(target.GetPosition(), gameObject, monoBehaviour);
        }

        public override void OnDisable()
        {
        }


        public override IMoveCtrl Clone()
        {
            var clone = (MissileMove)base.Clone();
            clone.angle = angle;
            clone.oppositePos = oppositePos;
            clone.isEnemyMissle = isEnemyMissle;
            clone.speedPhase1 = speedPhase1;
            clone.speedAfterLock = speedAfterLock;
            return clone;
        }


        // public  IEnumerator MoveCoroutine(float speed, float angle, float accelSpeed, float accelTurn, bool homing, Transform homingTarget, float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume, float pauseTime, float resumeTime, UbhUtil.AXIS axisMove)
        public IEnumerator MoveCoroutine(UbhUtil.AXIS axisMove, Transform targetCtrl, Vector3 target)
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
            if (target.x < 0)
            {
                curvePointOffset = new Vector3(curvePointOffset.x * oppositePos, curvePointOffset.y, 0);
            }
            else if (target.x >= 0 && oppositePos != -1)
            {
                curvePointOffset = new Vector3(curvePointOffset.x * oppositePos * -1, curvePointOffset.y, 0);
            }

            var curvePoint = targetCtrl.position + curvePointOffset;
            var curPos = targetCtrl.position;
            while (true)
            {
                if (selfFrameCnt < 1f)
                {
                    var curveSpeed = settings.missleSpeed;
                    if (isEnemyMissle && speedPhase1 > 0) curveSpeed = speedPhase1;
                    selfFrameCnt += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime * curveSpeed;
                    Vector3 m1 = Vector3.Lerp(curPos, curvePoint, selfFrameCnt);
                    Vector3 m2 = Vector3.Lerp(curvePoint, target, selfFrameCnt);

                    float angleFromTwoPosition = UbhUtil.GetAngleFromTwoPosition(m1, m2, axisMove);

                    targetCtrl.position = Vector3.Lerp(m1, m2, selfFrameCnt);
                    targetCtrl.SetEulerAnglesZ(angleFromTwoPosition);
                }
                else
                {
                    targetCtrl.position += targetCtrl.up.normalized *
                                           (speedAfterLock * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime);
                }

                yield return 0;
                selfTimeCount += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
                // if (pauseAndResume && pauseTime >= 0f && resumeTime > pauseTime)
                // {
                // 	for (; pauseTime <= selfTimeCount && selfTimeCount < resumeTime; selfTimeCount += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime)
                // 	{
                // 		yield return 0;
                // 	}
                // }
            }
        }
    }
	
}