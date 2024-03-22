using System;
using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Core
{
    /// <summary>
    /// The BulletMoveToTargetMotion class is used for moving bullets towards a target position. It inherits from the BaseBulletMoveCtrlTargetSupply class.
    /// </summary>
    [System.Serializable]
    public class BulletMoveToTargetMotion : BaseBulletMoveCtrlTargetSupply<BulletMoveToTargetMotion>,IMoveMemory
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

        private Coroutine _ieMove;
        private float _currentSpeed;
        private bool _requiredTarget;
        private bool _continueTravel;
        private float _rotSpeed;
        [ShowIf("@continueOnArrived")] public bool stopOnArrived;
        private float _remainTimeToMove;
            
        public override bool OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing,
            Transform homingTarget,
            float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume,
            float pauseTime,
            float resumeTime, UbhUtil.AXIS axisMove)
        {
            if (this.speed < 0f)
            {
                this.speed =  speed;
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

            _remainTimeToMove = delayMoveTarget;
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

        protected override void StartMove()
        {
            onStartMove?.Invoke();
        }

        private void OnChangeSupplyPosition()
        {
            if (_ieMove != null && _requiredTarget)
            {
                if (_requiredTarget)
                {
                    bullet.StopCoroutine(_ieMove);
                    _ieMove = null;
                    MoveToTarget();
                }
                else
                {
                    _continueTravel = true;
                }
            }
            else if (_ieMove == null)
            {
                if (_remainTimeToMove > 0)
                {
                    bullet.StartCoroutine(DelayMoveToTarget());
                }
                else
                {
                    MoveToTarget();
                }
            }
        }

        private IEnumerator DelayMoveToTarget()
        {
            var step = Time.fixedDeltaTime;
            while (true)
            {
                if (_remainTimeToMove <= 0)
                {
                    CancelOriginBulletMove();
                    MoveToTarget();
                    break;
                }
                yield return new WaitForSeconds(step);
                _remainTimeToMove -= step;
            }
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
            _requiredTarget = true;
            if (!SupplyPosition.IsHasValidPosition())
            {
                if (!SupplyPosition.IsHasValidPosition() && FindTarget!=null)
                {
                    SetTarget(FindTarget.GetLockOn(bullet.transform, true));
                    if (!SupplyPosition.IsHasValidPosition())
                    {
                        bullet.Recycle();
                        return;
                    }
                }
            }
            onMoveBegin?.Invoke();

            _ieMove = bullet.StartCoroutine(IEMove());
        }

        /// <summary>
        /// Moves the bullet towards a target point.
        /// </summary>
        /// <returns>The coroutine.</returns>
        private IEnumerator IEMove()
        {
            bullet.transform.SetParent(null);
            if (!SupplyPosition.IsHasValidPosition())
            {
                bullet.Recycle();
                yield break;
            }
            _currentSpeed = speed;
            var lockTarget = timeLockTarget;
            var targetPoint = SupplyPosition.GetPosition();
            float step = Time.fixedDeltaTime;
            _continueTravel = false;
            bool updateRorate = true;
            bool firstLoop = true;
            // var targetAngle = Vector2.SignedAngle(bullet.transform.up, targetPoint - bullet.transform.position);
            //
            // var rotSpeed = rotateSpeed * (targetAngle > 0 ? 1 : -1);
            _rotSpeed = rotateSpeed;
            while (true)
            {
                _requiredTarget = false;
                if (timeLockTarget < 0f || lockTarget > 0)
                {
                    // Debug.Log($"Target Find Not Found {bullet.GetInstanceID()}");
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

                _rotSpeed += accelTurn * step;
                if (!_continueTravel && updateRorate)
                {
                    if (isLookAt)
                    {

                        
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
                        bullet.transform.rotation = Quaternion.RotateTowards(bullet.transform.rotation, targetRotation, _rotSpeed * Time.deltaTime);
                        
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
                        _ieMove = null;
                        yield break;
                    }
                    else
                    {
                        _continueTravel = true;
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
                bullet.StopCoroutine(_ieMove);
                bullet.Recycle();
            }
            else
            {
                _continueTravel = true;
            }
        }

        public MemoryDataMove GetCurrentMemoryDataMove(MemoryDataMove memoryDataMove)
        {
            if (memoryDataMove != null)
            {
                memoryDataMove.speed = _currentSpeed;
                memoryDataMove.accelSpeed = _rotSpeed;
            }

            return memoryDataMove;
        }

    }
}