using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.PlayerLoop;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class BulletMoveToTargetMotion : BaseBulletMoveCtrlTargetSupply<BulletMoveToTargetMotion>
    {
        public float speed = 1f;
        public float rotateSpeed = 30;
        public Vector3 endMoveRotation = new Vector3(0, 0, 0);
        public bool isLookAt = false;
        public float delayMoveTarget = 0f;
        private Coroutine ieMove;

        public override bool OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing,
            Transform homingTarget,
            float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume,
            float pauseTime,
            float resumeTime, UbhUtil.AXIS axisMove)
        {
            base.OnStartMove(speed, angle, accelSpeed, accelTurn, homing, homingTarget, homingAngleSpeed, wave,
                waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove);

            if (SupplyPosition is IChangeSupplyPosition changeSupplyPosition)
            {
                changeSupplyPosition.RegisterOnChangeSupply(OnChangeSupplyPosition);
            }

            if (delayMoveTarget > 0)
            {
                bullet.StartCoroutine(DelayMoveToTarget());
            }
            else
            {
                MoveToTarget();
            }

            return (delayMoveTarget > 0); //cancel default bullet move coroutine
        }

        private void OnChangeSupplyPosition()
        {
            if (ieMove != null)
            {
                bullet.StopCoroutine(ieMove);
                ieMove = null;
                MoveToTarget();
            }
        }

        private IEnumerator DelayMoveToTarget()
        {
            yield return new WaitForSeconds(delayMoveTarget);
            CancelOriginBulletMove();
            MoveToTarget();
        }

        public override void OnDisable()
        {
            if (SupplyPosition is IChangeSupplyPosition changeSupplyPosition)
            {
                changeSupplyPosition.UnRegisterOnChangeSupply(OnChangeSupplyPosition);
            }

            base.OnDisable();
        }

        protected override void OnArrived()
        {
            if (SupplyPosition is IChangeSupplyPosition changeSupplyPosition)
            {
                changeSupplyPosition.UnRegisterOnChangeSupply(OnChangeSupplyPosition);
            }

            base.OnArrived();
        }

        private void MoveToTarget()
        {
            if (!SupplyPosition.IsHasValidPosition())
            {
                bullet.Recycle();
                return;
            }

            ieMove = bullet.StartCoroutine(IEMove());
        }

        private IEnumerator IEMove()
        {
            while (true)
            {
                if (!SupplyPosition.IsHasValidPosition())
                {
                    bullet.Recycle();
                    yield break;
                }
                if (isLookAt)
                {
                    float angleFromTwoPosition =
                        UbhUtil.GetAngleFromTwoPosition(bullet.transform.position, SupplyPosition.GetPosition(), UbhUtil.AXIS.X_AND_Y);
                    float current;
                    Vector3 eulerAngles = bullet.transform.eulerAngles;
                    current = 0f - eulerAngles.z;
                    
                    float num = Mathf.MoveTowardsAngle(current, angleFromTwoPosition,
                        Time.fixedDeltaTime * rotateSpeed);
                    bullet.transform.SetEulerAnglesZ(num);
                    // bullet.transform.DOLookAt(SupplyPosition.GetPosition(), durationMove,AxisConstraint.Z );
                    // Quaternion targetRotation = Quaternion.LookRotation(SupplyPosition.GetPosition() - bullet.transform.position);
                    // bullet.transform.DORotateQuaternion(Quaternion.Euler(0f,0f,targetRotation.eulerAngles.z), durationMove);
                    // bullet.StartCoroutine(LookToTarget(SupplyPosition.GetPosition()));
                    // var angleT = UbhUtil.GetAngleFromTwoPosition(bullet.transform.position,
                    //     SupplyPosition.GetPosition(),
                    //     UbhUtil.AXIS.X_AND_Y);
                    // Debug.Log($"Move Angle {bullet.GetInstanceID()} {angleT}");
                    // var angleToTarget = Vector2.SignedAngle(bullet.transform.up,
                    //     SupplyPosition.GetPosition() - bullet.transform.position);
                    // Debug.DrawLine(bullet.transform.position,SupplyPosition.GetPosition(),Color.green,Time.fixedDeltaTime);
                    // bullet.transform.rotation =  Quaternion.RotateTowards( bullet.transform.rotation,quaternion.Euler(0,0,angleToTarget),rotateSpeed * Time.fixedDeltaTime );
                   
                }
                else
                {
                    bullet.transform.rotation =  Quaternion.RotateTowards( bullet.transform.rotation,quaternion.Euler(endMoveRotation),rotateSpeed * Time.fixedDeltaTime );
                }

                bullet.transform.position += bullet.transform.up * speed * Time.fixedDeltaTime;
                if (Vector3.Distance(bullet.transform.position, SupplyPosition.GetPosition()) <= 0.05f)
                {
                    OnArrived();
                    yield break;
                }
                yield return new WaitForFixedUpdate();
            }
        }

        // private IEnumerator LookToTarget(Vector3 aimPos)
        // {
        // 	
        // }

        public override IBulletMoveCtrl Clone()
        {
            var clone = (BulletMoveToTargetMotion)base.Clone();
            clone.speed = rotateSpeed;
            clone.rotateSpeed = rotateSpeed;
            clone.isLookAt = isLookAt;
            clone.endMoveRotation = endMoveRotation;
            clone.delayMoveTarget = delayMoveTarget;
            return clone;
        }

        protected override void OnTargetLost()
        {
            bullet.StopCoroutine(ieMove);
            bullet.Recycle();
        }
    }
}