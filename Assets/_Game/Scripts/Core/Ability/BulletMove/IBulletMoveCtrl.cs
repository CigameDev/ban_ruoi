using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
    public interface IBulletMoveCtrl
    {
        void OnEnable(UbhBullet _bullet);
        void OnDisable();

        /// <summary>
        /// if custom move should cancel origin bullet move coroutine at first line of this method
        /// </summary>
        bool OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing,
            Transform homingTarget, float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize,
            bool pauseAndResume, float pauseTime, float resumeTime, UbhUtil.AXIS axisMove);

        IBulletMoveCtrl Clone();
        void RegisterMoveArrived(Action onMoveArrived);
        void UnRegisterMoveArrived(Action onMoveArrived);
        void RegisterMoveFinish(Action onCurrentMoveArrived);
        void UnRegisterMoveFinish(Action onCurrentMoveArrived);
        void RegisterStartMove(Action onStartMove);
        void UnRegisterStartMove(Action onStartMove);
        void RegisterMoveBegin(Action onMoveBegin);
        void UnRegisterMoveBegin(Action onMoveBegin);
    }

    [System.Serializable]
    public abstract class BaseBulletMoveCtrl<T> : IBulletMoveCtrl where T : BaseBulletMoveCtrl<T>, new()
    {
        protected Action onStartMove;
        protected Action onMoveBegin;
        protected Action onArrived;
        protected Action onFinishMove;
        [HideInInspector]
        public UbhBullet bullet;

        protected bool IsNeedTargetPoint()
        {
            return this.GetType() is IReceiveTarget;
        }

        public virtual void OnEnable(UbhBullet _bullet)
        {
            this.bullet = _bullet;
        }

        public virtual void OnDisable()
        {
            onStartMove = null;
            onMoveBegin = null;
            onArrived = null;
            onFinishMove = null;
        }

        public virtual bool OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing,
            Transform homingTarget,
            float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume,
            float pauseTime,
            float resumeTime, UbhUtil.AXIS axisMove)
        {
            StartMove();
            return true;
        }

        protected virtual void StartMove()
        {
            onStartMove?.Invoke();
            onMoveBegin?.Invoke();
        }

        public void CancelOriginBulletMove()
        {
            bullet.StopMove();
        }

        public virtual IBulletMoveCtrl Clone()
        {
            return new T();
        }


        public void RegisterMoveArrived(Action _onMoveArrived)
        {
            onArrived += _onMoveArrived;
        }

        public void UnRegisterMoveArrived(Action _onMoveArrived)
        {
            onArrived -= _onMoveArrived;
        }

        public virtual void OnArrived()
        {
            onArrived?.Invoke();
            OnFinishMove();
        }
        public virtual void OnFinishMove()
        {
            onFinishMove?.Invoke();
        }
        public void RegisterMoveFinish(Action actionFinishMove)
        {
            onFinishMove += actionFinishMove;
        }

        public void UnRegisterMoveFinish(Action actionFinishMove)
        {
            onFinishMove -= actionFinishMove;
        }

        public void RegisterStartMove(Action action)
        {
            onStartMove += action;
        }

        public void UnRegisterStartMove(Action action)
        {
            onStartMove -= action;
        }

        public void RegisterMoveBegin(Action action)
        {
            onMoveBegin += action;
        }

        public void UnRegisterMoveBegin(Action action)
        {
            onMoveBegin -= action;
        }
    }


    [System.Serializable]
    public abstract class BaseBulletMoveCtrlTargetSupply<T> : BaseBulletMoveCtrl<T>, IReceiveTargetSupply
        where T : BaseBulletMoveCtrlTargetSupply<T>, new()
    {
        [SerializeReference] public IFindTarget findTarget;
        public bool useShotFindTarget;
        public IFindTarget FindTarget
        {
            get
            {
                if (useShotFindTarget)
                {
                    return bullet.SourceShot.findTargetShot;
                }
                return findTarget;
            }
        }
        protected ISupplyPosition _supplyPosition;

        public ISupplyPosition SupplyPosition
        {
            get { return _supplyPosition; }
        }


        public override bool OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing,
            Transform homingTarget,
            float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume,
            float pauseTime,
            float resumeTime, UbhUtil.AXIS axisMove)
        {
            if (findTarget != null)
            {
                // Debug.Log("Target Find");
                SetTarget(findTarget.GetLockOn(bullet.transform, true));
            }

            return base.OnStartMove(speed, angle, accelSpeed, accelTurn, homing, homingTarget, homingAngleSpeed, wave,
                waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove);
        }

        public override void OnEnable(UbhBullet _bullet)
        {
            base.OnEnable(_bullet);
            if (_bullet.SourceShot.TargetLockOnInfo != null)
            {
                SetTarget(_bullet.SourceShot.TargetLockOnInfo);
            }
        }

        public override void OnDisable()
        {
            if (_supplyPosition != null)
            {
                _supplyPosition.UnRegisterOnStopSupply(OnTargetLost);
                _supplyPosition = null;
            }

            base.OnDisable();
        }

        public void SetTarget(ISupplyPosition target)
        {
            if (_supplyPosition != null)
            {
                _supplyPosition.UnRegisterOnStopSupply(OnTargetLost);
            }

            _supplyPosition = target;
            if (_supplyPosition != null)
            {
                _supplyPosition.RegisterOnStopSupply(OnTargetLost);
            }
        }

        protected virtual void OnArrived()
        {
            onArrived?.Invoke();
            onFinishMove?.Invoke();
        }

        public override IBulletMoveCtrl Clone()
        {
            var clone = (BaseBulletMoveCtrlTargetSupply<T>)base.Clone();
            clone.findTarget = findTarget?.Clone();
            clone.useShotFindTarget = useShotFindTarget;
            return clone;
        }

        public abstract void OnTargetLost();
    }
}