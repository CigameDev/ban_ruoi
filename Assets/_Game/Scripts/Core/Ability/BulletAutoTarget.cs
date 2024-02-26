using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

namespace SpaceShip.Core
{
    public class BulletAutoTarget : UbhBullet
    {
        [FormerlySerializedAs("selectPosition")] [SerializeReference] public IFindTarget findTarget;
        [SerializeReference] public IMoveCtrl moveCtrl;

        public float delay;
        public float speed = 1f;
        
        private void OnEnable()
        {
        }

        protected override void OnDisable()
        {
            Debug.DrawLine(transform.position, transform.position + Vector3.up * 1f, Color.green, 1f);
            // Debug.Log($"Sword {gameObject.GetInstanceID()} Disabled");
            _supplyPosition?.UnRegisterOnStopSupply(OnTargetDeath);
            moveCtrl?.OnDisable();
            transform.DOKill();
            base.OnDisable();
        }

        public override IEnumerator MoveCoroutine(float speed, float angle, float accelSpeed, float accelTurn,
            bool homing,
            Transform homingTarget, float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize,
            bool pauseAndResume, float pauseTime, float resumeTime, UbhUtil.AXIS axisMove)
        {
            StartCoroutine(SwitchMoveToTarget());
            return base.MoveCoroutine(speed, angle, accelSpeed, accelTurn, homing, homingTarget, homingAngleSpeed, wave,
                waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove);
        }

        private IEnumerator SwitchMoveToTarget()
        {
            float localDelay = 0;
            while (localDelay<delay)
            {
                localDelay += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
                yield return new WaitForSeconds( UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime);
            }
            // yield return new WaitForSeconds(delay);
            while (!findTarget.GetTargetTransform(out _,transform))
            {
                yield return new WaitForEndOfFrame();
            }
            StopCoroutine(_moveCoroutine);
            StartMoveAlter();
        }

        private ISupplyPosition _supplyPosition;

        private void StartMoveAlter()
        {
            if (findTarget.GetTargetTransform(out var targetTransform,transform))
            {
                if (targetTransform.TryGetComponent(out _supplyPosition))
                {
                    _supplyPosition.RegisterOnStopSupply(OnTargetDeath);
                    if (moveCtrl is IMoveCtrlNotifyArrived notifyArrived)
                    {
                        notifyArrived.RegisterOnArrived(OnMoveArrived);
                    }

                    moveCtrl.DoMove(_supplyPosition, gameObject, this);
                }
                else
                {
                    Recycle();
                }
            }
            else
            {
                Recycle();
            }
        }

        private void OnMoveArrived()
        {
            _supplyPosition.UnRegisterOnStopSupply(OnTargetDeath);
            moveCtrl.OnDisable();
            StartMoveAlter();
        }

        private void OnTargetDeath()
        {
            _supplyPosition.UnRegisterOnStopSupply(OnTargetDeath);
            moveCtrl.OnDisable();
            StartMoveAlter();
        }
    }
}