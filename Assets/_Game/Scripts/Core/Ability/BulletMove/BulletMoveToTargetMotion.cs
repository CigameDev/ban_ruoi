using System;
using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class BulletMoveToTargetMotion : BaseBulletMoveCtrlTargetSupply<BulletMoveToTargetMotion>
    {
        public float speed = 1f;
        public float rotateSpeed = 30;
        public float accelSpeed;
        public float accelTurn;
        public Vector3 endMoveRotation = new Vector3(0, 0, 0);
        public bool isLookAt = false;
        public float delayMoveTarget = 0f;

        [Header("<0 infinite Lock, =0 lock first time, >0 amount time lock")]
        public float timeLockTarget = -1;

        public bool continueOnArrived = false;
        [ShowIf("@continueOnArrived")] public bool refreshOnArrived = false;
        public bool stopRotateWhenSuccess = false;

        private Coroutine ieMove;
        private float _currentSpeed;
        private bool _requiredTarget;
        [ShowIf("@continueOnArrived")] public bool stopOnArrived;

        public override bool OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing,
            Transform homingTarget,
            float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume,
            float pauseTime,
            float resumeTime, UbhUtil.AXIS axisMove)
        {
            if (this.speed < 0f)
            {
                this.speed = speed;
            }

            if (this.accelSpeed < 0f)
            {
                this.accelSpeed = accelSpeed;
            }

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
            // return false; //cancel default bullet move coroutine
        }

        private void OnChangeSupplyPosition()
        {
            if (ieMove != null && _requiredTarget)
            {
                if (_requiredTarget)
                {
                    bullet.StopCoroutine(ieMove);
                    ieMove = null;
                    MoveToTarget();
                }
                else
                {
                    continueTravel = true;
                }
            }
            else if (ieMove == null)
            {
                onStartMove?.Invoke();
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
            onArrived?.Invoke();
        }

        public override void OnFinishMove()
        {
            if (SupplyPosition is IChangeSupplyPosition changeSupplyPosition)
            {
                changeSupplyPosition.UnRegisterOnChangeSupply(OnChangeSupplyPosition);
            }

            base.OnFinishMove();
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

        private bool continueTravel;

        private IEnumerator IEMove()
        {
            bullet.transform.SetParent(null);
            _currentSpeed = speed;
            var lockTarget = timeLockTarget;
            var targetPoint = SupplyPosition.GetPosition();
            float step = Time.fixedDeltaTime;
            continueTravel = false;
            bool updateRorate = true;
            bool firstLoop = true;
            // var targetAngle = Vector2.SignedAngle(bullet.transform.up, targetPoint - bullet.transform.position);
            //
            // var rotSpeed = rotateSpeed * (targetAngle > 0 ? 1 : -1);
            var rotSpeed = rotateSpeed;
            while (true)
            {
                _requiredTarget = false;
                if (timeLockTarget < 0f || lockTarget > 0)
                {
                    if (!SupplyPosition.IsHasValidPosition())
                    {
                        bullet.Recycle();
                        yield break;
                    }

                    targetPoint = SupplyPosition.GetPosition();
                }
                else
                {
                    if (!firstLoop && isLookAt && stopRotateWhenSuccess)
                    {
                        updateRorate = false;
                    }
                }

                rotSpeed += accelTurn * step;
                if (!continueTravel && updateRorate)
                {
                    if (isLookAt)
                    {
                        // bullet.transform.DOLookAt(SupplyPosition.GetPosition(), durationMove,AxisConstraint.Z );
                        // Quaternion targetRotation = Quaternion.LookRotation(SupplyPosition.GetPosition() - bullet.transform.position);
                        // bullet.transform.DORotateQuaternion(Quaternion.Euler(0f,0f,targetRotation.eulerAngles.z), durationMove);
                        // bullet.StartCoroutine(LookToTarget(SupplyPosition.GetPosition()));

                        
                        Vector2 direction = targetPoint - bullet.transform.position;
                        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

                        // Subtracting 90 because Atan2's zero is rightwards
                        targetAngle -= 90;

                        // If angle is positive, reduce 360 to make it negative (clockwise rotation)
                        if (targetAngle > 0)
                        {
                            targetAngle -= 360;
                        }
                        Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);
                        bullet.transform.rotation = Quaternion.RotateTowards(bullet.transform.rotation, targetRotation, rotSpeed * Time.deltaTime);
                        
                        // var angleToTarget = Vector2.SignedAngle(Vector2.up,
                        //     targetPoint - bullet.transform.position);
                        // var curAngle = bullet.transform.rotation.eulerAngles.z;
                        // var addZ = Mathf.Min(rotateSpeed * step,
                        //     Mathf.Abs(Mathf.Abs(angleToTarget) - Mathf.Abs(curAngle)));
                        // if (angleToTarget < curAngle)
                        // {
                        //     addZ *= -1;
                        // }
                        //
                        // bullet.transform.AddEulerAnglesZ(addZ);

                        // Debug.Log($"Target Motion {bullet.GetInstanceID()} {timeLockTarget} {lockTarget} {targetPoint} {continueTravel}");
                        // Debug.Log("Bonucing Move");
                        // Debug.DrawLine(bullet.transform.position,targetPoint,Color.cyan,1f);
                        // bullet.transform.rotation = Quaternion.RotateTowards(bullet.transform.rotation,
                        //     Quaternion.Euler(0, 0, angleToTarget), rotateSpeed * step);
                    }
                    else
                    {
                        bullet.transform.rotation = Quaternion.RotateTowards(bullet.transform.rotation,
                            Quaternion.Euler(endMoveRotation), rotateSpeed * step);
                        if (stopRotateWhenSuccess && bullet.transform.rotation == Quaternion.Euler(endMoveRotation))
                        {
                            updateRorate = false;
                        }
                    }
                }

                _currentSpeed += accelSpeed * step;
                bullet.transform.position += bullet.transform.up * (_currentSpeed * step);
                if (Vector3.Distance(bullet.transform.position, targetPoint) <= 0.1f)
                {
                    OnArrived();
                    if (!continueOnArrived)
                    {
                        OnFinishMove();
                        yield break;
                    }

                    if (refreshOnArrived && SupplyPosition.RefreshSupply())
                    {
                        targetPoint = SupplyPosition.GetPosition();
                    }
                    else if (stopOnArrived)
                    {
                        ieMove = null;
                        yield break;
                    }
                    else
                    {
                        continueTravel = true;
                    }
                }

                lockTarget -= step;
                firstLoop = false;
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
            clone.accelSpeed = accelSpeed;
            clone.timeLockTarget = timeLockTarget;
            clone.continueOnArrived = continueOnArrived;
            clone.refreshOnArrived = refreshOnArrived;
            clone.stopRotateWhenSuccess = stopRotateWhenSuccess;
            clone.stopOnArrived = stopOnArrived;
            clone.accelTurn = accelTurn;
            return clone;
        }

        public override void OnTargetLost()
        {
            if (_requiredTarget)
            {
                bullet.StopCoroutine(ieMove);
                bullet.Recycle();
            }
            else
            {
                continueTravel = true;
            }
        }
    }
}