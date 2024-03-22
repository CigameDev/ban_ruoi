using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using MEC;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class BulletMoveToTarget : BaseBulletMoveCtrlTargetSupply<BulletMoveToTarget>
    {
        public Ease easeMove;
        public float durationMove = 1f;
        public float rotateSpeed = 30;
        public Vector3 endMoveRotation = new Vector3(0, 0, 0);
        public bool isLookAt = false;
        public float delayMoveTarget = 0f;
        private List<Tweener> _tweeners = new List<Tweener>();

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

            ClearTween();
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

        protected override void StartMove()
        {
            onStartMove?.Invoke();
        }

        private void OnChangeSupplyPosition()
        {
            if (_tweeners != null)
            {
                ClearTween();
                MoveToTarget();
            }
        }


        private void ClearTween()
        {
            _tweeners.ForEach(x=> x.Kill());
            _tweeners.Clear();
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
            ClearTween();
            if (SupplyPosition is IChangeSupplyPosition changeSupplyPosition)
            {
                changeSupplyPosition.UnRegisterOnChangeSupply(OnChangeSupplyPosition);
            }

            base.OnArrived();
        }

        private void MoveToTarget()
        {
            if (!(SupplyPosition?.IsHasValidPosition() ?? false))
            {
                bullet.Recycle();
                return;
            }

            bullet.transform.SetParent(null);
            onMoveBegin?.Invoke();
            if (durationMove > 0)
            {
                _tweeners = new List<Tweener>();
                if (isLookAt)
                {
                    // bullet.transform.DOLookAt(SupplyPosition.GetPosition(), durationMove,AxisConstraint.Z );
                    // Quaternion targetRotation = Quaternion.LookRotation(SupplyPosition.GetPosition() - bullet.transform.position);
                    // bullet.transform.DORotateQuaternion(Quaternion.Euler(0f,0f,targetRotation.eulerAngles.z), durationMove);
                    // bullet.StartCoroutine(LookToTarget(SupplyPosition.GetPosition()));
                    var angleT = UbhUtil.GetAngleFromTwoPosition(bullet.transform.position,
                        SupplyPosition.GetPosition(),
                        UbhUtil.AXIS.X_AND_Y);
                    // bossController.gameObject.transform.SetEulerAnglesZ(angle + 180);
                    _tweeners.Add(bullet.transform.DORotate(new Vector3(0, 0, angleT), durationMove));
                }
                else
                {
                    _tweeners.Add(bullet.transform.DORotate(endMoveRotation, durationMove).SetEase(easeMove));
                }

                Debug.DrawLine(bullet.transform.position, SupplyPosition.GetPosition(), Color.red, 1f);
                _tweeners.Add(bullet.transform.DOMove(SupplyPosition.GetPosition(), durationMove)
                    .SetEase(easeMove).OnComplete(() =>
                    {
                        OnArrived();
                        
                    }));
            }
            else
            {
                bullet.transform.localRotation = Quaternion.Euler(endMoveRotation);
                bullet.transform.position = SupplyPosition.GetPosition();
                OnArrived();
            }
        }

        // private IEnumerator LookToTarget(Vector3 aimPos)
        // {
        // 	
        // }

        public override IBulletMoveCtrl Clone()
        {
            var clone = (BulletMoveToTarget)base.Clone();
            clone.easeMove = easeMove;
            clone.durationMove = durationMove;
            clone.rotateSpeed = rotateSpeed;
            clone.isLookAt = isLookAt;
            clone.endMoveRotation = endMoveRotation;
            clone.delayMoveTarget = delayMoveTarget;
            return clone;
        }

        public override void OnTargetLost()
        {
        }
    }
}