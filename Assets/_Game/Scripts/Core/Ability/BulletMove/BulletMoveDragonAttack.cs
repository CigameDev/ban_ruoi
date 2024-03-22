using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class BulletMoveDragonAttack : BaseBulletMoveCtrlTargetSupply<BulletMoveDragonAttack>
	{
        private Sequence _sequenceMove;
        private int delayMoveTarget;
        private Coroutine ieMove;
        private float timeMoveToTarget;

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
            // return false; //cancel default bullet move coroutine
        }

        protected override void StartMove()
        {
            onStartMove?.Invoke();
        }

        private void OnChangeSupplyPosition()
        {
            if (ieMove != null)
            {
                    bullet.StopCoroutine(ieMove);
                    ieMove = null;
                    MoveToTarget();
            }
            else
            {
                MoveToTarget();
            }
        }
        
        public override void OnTargetLost()
        {
            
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
            onMoveBegin?.Invoke();

            ieMove = bullet.StartCoroutine(IEMove());
        }

        private IEnumerator IEMove()
        {
            bullet.transform.SetParent(null);
            var targetPoint = SupplyPosition.GetPosition();
            _sequenceMove = DOTween.Sequence();
            _sequenceMove.Append(bullet.transform.DOMove(targetPoint, timeMoveToTarget))
                .Append(bullet.transform.DOLookAt(targetPoint, timeMoveToTarget)).OnComplete(() =>
                {
                    OnArrived();
                    bullet.StartCoroutine(DoAttack());
                });
            yield break;
        }

        private IEnumerator DoAttack()
        {
            yield break;
        }

        // private IEnumerator LookToTarget(Vector3 aimPos)
        // {
        // 	
        // }

        
        public override IBulletMoveCtrl Clone()
        {
            var clone = (BulletMoveDragonAttack)base.Clone();
            return clone;
        }

	}
	
}