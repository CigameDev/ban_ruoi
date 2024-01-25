using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using MEC;
using Microsoft.Unity.VisualStudio.Editor;
using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using UnityEditor;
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


    public interface IMoveCtrl
    {
        void DoMove(Vector3 target, GameObject gameObject, MonoBehaviour monoBehaviour);
        void DoMove(ISupplyPosition target, GameObject gameObject, MonoBehaviour monoBehaviour);
        void OnDisable();

        IMoveCtrl Clone();
    }

    public interface IMoveCtrlNotifyArrived
    {
        void RegisterOnArrived(UnityAction unityAction);
        void UnRegisterOnArrived(UnityAction unityAction);
    }

    [System.Serializable]
    public abstract class BaseMoveCtrl<T> : IMoveCtrl where T : BaseMoveCtrl<T>, new()
    {
        public abstract void DoMove(Vector3 target, GameObject gameObject, MonoBehaviour monoBehaviour);
        public abstract void DoMove(ISupplyPosition target, GameObject gameObject, MonoBehaviour monoBehaviour);

        public abstract void OnDisable();

        public virtual IMoveCtrl Clone()
        {
            return new T();
        }
    }

    [System.Serializable]
    public class SimpleMove : BaseMoveCtrl<SimpleMove>, IMoveCtrlNotifyArrived
    {
        public float durationMove = 1f;
        private UnityAction OnArrived;

        public override void DoMove(Vector3 target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
            gameObject.transform.DOMove(target, durationMove).OnComplete(() => { OnArrived?.Invoke(); });
        }

        public override void DoMove(ISupplyPosition target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
            DoMove(target.GetPosition(), gameObject, monoBehaviour);
        }

        public override void OnDisable()
        {
            OnArrived = null;
        }

        public override IMoveCtrl Clone()
        {
            var clone = (SimpleMove)base.Clone();
            clone.durationMove = durationMove;
            return clone;
        }

        public void RegisterOnArrived(UnityAction unityAction)
        {
            OnArrived += unityAction;
        }

        public void UnRegisterOnArrived(UnityAction unityAction)
        {
            OnArrived -= unityAction;
        }
    }

    [System.Serializable]
    public class NoMove : BaseMoveCtrl<NoMove>, IMoveCtrlNotifyArrived
    {
        private UnityAction OnArrived;

        public override void DoMove(Vector3 target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
            OnArrived?.Invoke();
        }

        public override void DoMove(ISupplyPosition target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
            DoMove(target.GetPosition(), gameObject, monoBehaviour);
        }

        public override void OnDisable()
        {
            OnArrived = null;
        }

        public override IMoveCtrl Clone()
        {
            var clone = (SimpleMove)base.Clone();
            return clone;
        }

        public void RegisterOnArrived(UnityAction unityAction)
        {
            OnArrived += unityAction;
        }

        public void UnRegisterOnArrived(UnityAction unityAction)
        {
            OnArrived -= unityAction;
        }
    }

    [System.Serializable]
    public class SwordMove : BaseMoveCtrl<SwordMove>, IMoveCtrlNotifyArrived
    {
        private UnityAction OnArrived;

        // public float speed = 0.5f;
        // public float speedRotate = 180f;
        private ISupplyPosition targetSupply;
        private Transform _targetCtrl;
        public float timeMove = 0.5f;

        public override void DoMove(Vector3 target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
            Debug.LogError("Should not call here");
        }

        public override void DoMove(ISupplyPosition target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
            _targetCtrl = gameObject.transform;
            _targetCtrl.transform.DOKill();
            Debug.Log($"Sword {_targetCtrl.gameObject.GetInstanceID()} Move ");
            targetSupply = target;
            float angel = Vector2.SignedAngle(Vector2.up, (Vector2)(targetSupply.GetPosition() - _targetCtrl.position));
            _targetCtrl.transform.DORotate(new Vector3(0f, 0f, angel), timeMove);
            _targetCtrl.transform.DOMove(target.GetPosition(), timeMove).SetEase(Ease.InCubic).OnComplete(() =>
            {
                Debug.Log($"Sword {_targetCtrl.gameObject.GetInstanceID()} Move ");
                _targetCtrl.transform.DOKill();
                OnArrived?.Invoke();
            });
        }

        // private IEnumerator MoveToTarget()
        // {
        //     while (true)
        //     {
        //         float angel = Vector2.SignedAngle(Vector2.up,(Vector2) (targetSupply.GetPosition() - _targetCtrl.position));
        //         _targetCtrl.transform.localRotation = Quaternion.RotateTowards(_targetCtrl.transform.localRotation,
        //             Quaternion.Euler(0f, 0f,   angel),
        //             speedRotate * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime);
        //     
        //         _targetCtrl.transform.position += -_targetCtrl.transform.up.normalized * speed *
        //                                           UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
        //         yield return new WaitForSeconds(UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime);
        //     }
        // }

        public override void OnDisable()
        {
            OnArrived = null;
            if (_targetCtrl != null)
            {
                _targetCtrl.transform.DOKill();
                Debug.Log($"Sword {_targetCtrl.gameObject.GetInstanceID()} Move OnDisable");
            }
        }

        public override IMoveCtrl Clone()
        {
            var clone = (SwordMove)base.Clone();
            clone.timeMove = timeMove;
            return clone;
        }

        public void RegisterOnArrived(UnityAction unityAction)
        {
            OnArrived += unityAction;
        }

        public void UnRegisterOnArrived(UnityAction unityAction)
        {
            OnArrived -= unityAction;
        }
    }

    [System.Serializable]
    public class MoveToOffsetTarget : BaseMoveCtrl<MoveToOffsetTarget>
    {
        public Vector3 offsetTarget;
        private Coroutine _coroutineKeepPos;
        private MonoBehaviour _monoBehaviour;

        public override void DoMove(Vector3 target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
            _monoBehaviour = monoBehaviour;
            _coroutineKeepPos = monoBehaviour.StartCoroutine(KeepPosition(target, gameObject));
        }

        public override void DoMove(ISupplyPosition target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
            DoMove(target.GetPosition(), gameObject, monoBehaviour);
        }

        public override void OnDisable()
        {
            if (_monoBehaviour != null)
            {
                _monoBehaviour.StopCoroutine(_coroutineKeepPos);
            }
        }

        public IEnumerator KeepPosition(Vector3 target, GameObject targetCtrl)
        {
            var wait = new WaitForEndOfFrame();
            while (true)
            {
                targetCtrl.transform.position = target + offsetTarget;
                yield return wait;
            }
        }

        public override IMoveCtrl Clone()
        {
            var clone = (MoveToOffsetTarget)base.Clone();
            clone.offsetTarget = offsetTarget;
            return clone;
        }
    }

    [System.Serializable]
    public class MoveToOffsetTargetClampScreen : BaseMoveCtrl<MoveToOffsetTargetClampScreen>
    {
        public bool isDebug;
        public Vector3 offsetTarget;
        public Vector3 offsetScreenEdge;
        private Coroutine _coroutineKeepPos;
        private MonoBehaviour _monoBehaviour;
        private Transform _originParent;
        private GameObject _targetCtrl;

        public override void DoMove(Vector3 target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
            _monoBehaviour = monoBehaviour;
            _originParent = gameObject.transform.parent;
            _targetCtrl = gameObject;
            if (isDebug)
            {
                Debug.Break();
            }

            _coroutineKeepPos = monoBehaviour.StartCoroutine(KeepPosition(target, gameObject));
        }

        public override void DoMove(ISupplyPosition target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
            DoMove(target.GetPosition(), gameObject, monoBehaviour);
        }

        public override void OnDisable()
        {
            if (_targetCtrl != null)
            {
                _targetCtrl.transform.parent = _originParent;
            }

            if (_monoBehaviour != null)
            {
                _monoBehaviour.StopCoroutine(_coroutineKeepPos);
            }
        }

        public IEnumerator KeepPosition(Vector3 target, GameObject targetCtrl)
        {
            var camSize = Camera.main.orthographicSize;
            var dimHeightHalf = camSize;
            var dimWidthHalf = Camera.main.aspect * dimHeightHalf;

            var wait = new WaitForEndOfFrame();
            yield return wait;
            targetCtrl.transform.parent = null;
            if (isDebug)
            {
                Debug.Break();
            }

            Vector3 pos;
            while (true)
            {
                pos = target + offsetTarget;
                pos = new Vector3(
                    Mathf.Clamp(pos.x, -dimWidthHalf + offsetScreenEdge.x, dimWidthHalf - offsetScreenEdge.x),
                    Mathf.Clamp(pos.y, -dimHeightHalf + offsetScreenEdge.y, dimHeightHalf - offsetScreenEdge.y),
                    0f
                );
                targetCtrl.transform.position = pos;
                if (isDebug)
                {
                    Debug.Break();
                }

                yield return wait;
            }
        }

        public override IMoveCtrl Clone()
        {
            var clone = (MoveToOffsetTargetClampScreen)base.Clone();
            clone.offsetTarget = offsetTarget;
            clone.offsetScreenEdge = offsetScreenEdge;
            return clone;
        }
    }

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


    [System.Serializable]
    public class MoveFollowTarget : BaseMoveCtrl<MoveFollowTarget>, IMoveCtrlNotifyArrived
    {
        public float delayMove;
        private ISupplyPosition _supplyPosition;
        private Coroutine _corouMove;
        private MonoBehaviour _monoCtrl;
        public float timeFollow = -1;

        public override void DoMove(Vector3 target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
        }

        private IEnumerator MoveCoroutine(UbhUtil.AXIS xAndY, Transform gameObjectTransform, ISupplyPosition target)
        {
            var wait = new WaitForEndOfFrame();
            if (delayMove > 0)
            {
                yield return new WaitForSeconds(delayMove);
            }

            gameObjectTransform.position = _supplyPosition.GetPosition();
            onArrived?.Invoke();
            float countTimeFollow = 0f;
            while (true)
            {
                gameObjectTransform.position = _supplyPosition.GetPosition();
                if (timeFollow == 0 || (timeFollow > 0 && countTimeFollow > timeFollow))
                {
                    yield break;
                }

                yield return wait;
                countTimeFollow += Time.deltaTime;
            }
        }

        public override void DoMove(ISupplyPosition target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
            _supplyPosition = target;
            _monoCtrl = monoBehaviour;
            _supplyPosition.RegisterOnStopSupply(OnStopSupplyPosition);
            _corouMove =
                monoBehaviour.StartCoroutine(MoveCoroutine(UbhUtil.AXIS.X_AND_Y, gameObject.transform, target));
        }

        private void OnStopSupplyPosition()
        {
            if (_supplyPosition != null)
            {
                _supplyPosition.UnRegisterOnStopSupply(OnStopSupplyPosition);
            }

            if (_corouMove != null)
            {
                _monoCtrl.StopCoroutine(_corouMove);
                _corouMove = null;
            }

            _supplyPosition = null;
        }

        public override void OnDisable()
        {
            if (_supplyPosition != null)
            {
                _supplyPosition.UnRegisterOnStopSupply(OnStopSupplyPosition);
                _supplyPosition = null;
            }

            if (_corouMove != null)
            {
                _monoCtrl.StopCoroutine(_corouMove);
                _corouMove = null;
            }

            onArrived = null;
        }

        private UnityAction onArrived;

        public void RegisterOnArrived(UnityAction unityAction)
        {
            onArrived += unityAction;
        }

        public void UnRegisterOnArrived(UnityAction unityAction)
        {
            onArrived -= unityAction;
        }
    }
}