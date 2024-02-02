using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using MEC;
using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;
using Object = System.Object;

namespace SpaceShip.Core
{
    public class BulletCtrlTarget : BulletController, IReceiveTarget, ICustomMovePattern
    {
        private Vector3 target;
        private Transform _targetTransform;
        private UbhBullet ubhBullet;
        private bool isArrived;
        public UnityEvent eventOnArrived;
        public UnityEvent eventOnAttack;
        public UnityEvent eventOnShot;
        public MMF_Player fbStartTravel;
        public MMF_Player fbArrived;
        public MMF_Player fbAttack;
        private Vector3 _lastPos;
        public bool customMove = false;

        [ShowIf("@customMove")] [SerializeReference]
        public IMoveCtrl moveCtrl;

        public IMoveCtrl MoveCtrl
        {
            get
            {
                if (moveCtrl == null)
                {
                    moveCtrl = new SimpleMove();
                }

                return moveCtrl;
            }
        }

        public UbhBullet Bullet
        {
            get
            {
                if (ubhBullet == null)
                {
                    ubhBullet = GetComponent<UbhBullet>();
                }

                return ubhBullet;
            }
        }

        protected virtual void OnDisable()
        {
            if (customMove)
            {
                MoveCtrl?.OnDisable();
            }

            StopAllCoroutines();
        }

        public void SetTarget(Vector3 memoryPos)
        {
            isArrived = false;
            target = memoryPos;
            // Debug.Log("MonoBehaviorEventUtils SetTarget");
            OnStartMove();
            // transform.DOMove(target, speed);
            StartCoroutine(WaitForArrived());
            if (customMove)
            {
                Bullet?.StopAllCoroutines();
                MoveCtrl?.DoMove(target, gameObject, this);
            }
        }

        public void SetTargetTransform(ISupplyPosition targetTransform)
        {
            // transform.SetParent(targetTransform);
            // transform.localPosition = Vector3.zero;
            // transform.localRotation = Quaternion.identity;
            isArrived = false;
            fbStartTravel?.PlayFeedbacks();

            StopAllCoroutines();
            Bullet.StopMove();
            bool autoArrived = true;
            if (customMove)
            {
                if (MoveCtrl is IMoveCtrlNotifyArrived moveCtrlNotifyArrived)
                {
                    autoArrived = false;
                    moveCtrlNotifyArrived.RegisterOnArrived(OnArrived);
                }

                MoveCtrl?.DoMove(targetTransform, gameObject, this);
            }

            if (autoArrived)
            {
                Timing.CallDelayed(fbStartTravel.TotalDuration, Segment.FixedUpdate, () =>
                {
                    OnArrived();

                    // fbArrived?.PlayFeedbacks();
                    // Bullet.RaiseCustomEvent("arrived");
                    // if (TryGetComponent<Rigidbody2D>(out var body))
                    // {
                    //     body.velocity = Vector2.zero;
                    //     body.angularVelocity = 0f;
                    // }
                    //
                    // eventOnArrived?.Invoke();
                });
            }
        }

        private void OnStartMove()
        {
            eventOnShot?.Invoke();
            Bullet.RaiseCustomEvent("startMove");
            fbStartTravel?.ResetFeedbacks();
            fbStartTravel?.PlayFeedbacks();
        }


        public void OnAttack()
        {
            eventOnAttack?.Invoke();
            Bullet.RaiseCustomEvent("attack");
            fbAttack?.PlayFeedbacks();
        }

        private IEnumerator WaitForArrived()
        {
            _lastPos = transform.position;
            while (true)
            {
                // Debug.DrawLine(transform.position, target, Color.green, Time.deltaTime);
                float distance = Vector3.SqrMagnitude(transform.position - target);
                if (distance <= 0.1f)
                {
                    OnArrived();
                    yield break;
                }

                _lastPos = transform.position;

                yield return new WaitForFixedUpdate();
            }
        }

        private bool IsOverTarget()
        {
            var prevV = target - _lastPos;
            var curV = target - transform.position;
            float dotProduct = Vector3.Dot(prevV, curV);


            // Kiểm tra xem hai vector có cùng hướng hay không
            if (Mathf.Approximately(dotProduct, Vector3.Magnitude(prevV) * Vector3.Magnitude(curV)))
            {
                // Debug.Log("Hai vector cùng hướng.");
                return false;
            }
            else
            {
                // Debug.Log("Hai vector không cùng hướng.");
                return true;
            }
        }


        private void OnArrived()
        {
            isArrived = true;
            // Debug.Log($"OnArrived {GetInstanceID()} ");
            StopAllCoroutines();
            Bullet.StopMove();
            // Bullet.StopAllCoroutines();
            fbArrived?.PlayFeedbacks();
            Bullet.RaiseCustomEvent("arrived");
            if (TryGetComponent<Rigidbody2D>(out var body))
            {
                body.velocity = Vector2.zero;
                body.angularVelocity = 0f;
            }

            eventOnArrived?.Invoke();
        }

        public void ReleaseBullet()
        {
            UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(gameObject);
        }

        public void UpdateMovePattern(IMoveCtrl _moveCtrl)
        {
            if (_moveCtrl != null)
            {
                customMove = true;
                moveCtrl = _moveCtrl;
            }
            else
            {
                customMove = false;
                moveCtrl = null;
            }
        }

        public IMoveCtrl GetCurrentMovePattern()
        {
            return customMove ? moveCtrl : null;
        }
    }
}