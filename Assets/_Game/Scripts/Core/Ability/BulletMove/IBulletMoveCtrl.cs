using System;
using System.Collections;
using System.Collections.Generic;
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
        void OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing,
            Transform homingTarget, float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize,
            bool pauseAndResume, float pauseTime, float resumeTime, UbhUtil.AXIS axisMove);

        IBulletMoveCtrl Clone();
        void RegisterStartMove(Action onStartMove);
        void UnRegisterStartMove(Action onStartMove);
        void RegisterMoveArrived(Action onMoveArrived);
        void UnRegisterMoveArrived(Action onMoveArrived);
    }

    [System.Serializable]
    public abstract class BaseBulletMoveCtrl<T> : IBulletMoveCtrl where T : BaseBulletMoveCtrl<T>, new()
    {
        private Action onStartMove;
        private Action onArrived;
        protected UbhBullet bullet;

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
        }

        public virtual void OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing,
            Transform homingTarget,
            float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume,
            float pauseTime,
            float resumeTime, UbhUtil.AXIS axisMove)
        {
            onStartMove?.Invoke();
        }

        protected void CancelOriginBulletMove()
        {
            bullet.StopMove();
        }

        public virtual IBulletMoveCtrl Clone()
        {
            return new T();
        }

        public void RegisterStartMove(Action _onStartMove)
        {
            onStartMove += _onStartMove;
        }

        public void UnRegisterStartMove(Action _onStartMove)
        {
            onStartMove -= _onStartMove;
        }

        public void RegisterMoveArrived(Action _onMoveArrived)
        {
            onArrived += _onMoveArrived;
        }

        public void UnRegisterMoveArrived(Action _onMoveArrived)
        {
            onArrived -= _onMoveArrived;
        }
    }


    [System.Serializable]
    public abstract class BaseBulletMoveCtrlTargetSupply<T> : BaseBulletMoveCtrl<T>, IReceiveTargetSupply
        where T : BaseBulletMoveCtrlTargetSupply<T>, new()
    {
        public UnityAction onArrived;   
        protected ISupplyPosition _supplyPosition;
        public override void OnEnable(UbhBullet _bullet)
        {
            base.OnEnable(_bullet);
            if (_bullet.SourceShot.TargetLockOnInfo != null)
            {
                SetTarget(_bullet.SourceShot.TargetLockOnInfo);
            }
        }

        public void SetTarget(ISupplyPosition target)
        {
            _supplyPosition = target;
        }

        protected void OnArrived()
        {
            onArrived?.Invoke();
        }
    }
}