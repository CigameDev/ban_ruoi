using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class BulletMovePhase : BaseBulletMoveCtrlTargetSupply<BulletMovePhase>
    {
        public bool raiseEventEachMove;
        [SerializeReference] public List<IBulletMoveCtrl> bulletMoveCtrls = new();

        public int _currentMoveIndex;
        private MemoryDataMove _memoryDataMove;
        private List<IBulletMoveCtrl> AdditionalMoveCtrls = new();

        private IBulletMoveCtrl CurrentMoveCtrl
        {
            get
            {
                if (bulletMoveCtrls.Count > _currentMoveIndex)
                {
                    return bulletMoveCtrls[_currentMoveIndex];
                }

                return null;
            }
        }

        public override void OnTargetLost()
        {
            if (CurrentMoveCtrl is IReceiveTargetSupply rts)
            {
                rts.OnTargetLost();
            }
        }

        public override void OnEnable(UbhBullet _bullet)
        {
            base.OnEnable(_bullet);
            bullet = _bullet;
            foreach (var m in bulletMoveCtrls)
            {
                m.OnEnable(_bullet);
            }
        }

        public override void OnDisable()
        {
            CurrentMoveCtrl?.UnRegisterStartMove(OnStartMove);
            CurrentMoveCtrl?.UnRegisterMoveArrived(OnCurrentMoveArrived);
            CurrentMoveCtrl?.UnRegisterMoveFinish(OnFinishMove);
            foreach (var m in bulletMoveCtrls)
            {
                m.OnDisable();
            }
            foreach(var moveCtrl in AdditionalMoveCtrls)
            {
                var found = bulletMoveCtrls.FirstOrDefault(m => m.Equals(moveCtrl));
                bulletMoveCtrls.Remove(found);
            }
            base.OnDisable();
        }

        public override bool OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing,
            Transform homingTarget,
            float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume,
            float pauseTime,
            float resumeTime, UbhUtil.AXIS axisMove)
        {
            _currentMoveIndex = 0;
            _memoryDataMove = new MemoryDataMove()
            {
                speed = speed,
                angle = angle,
                accelSpeed = accelSpeed,
                accelTurn = accelTurn,
                homing = homing,
                homingTarget = homingTarget,
                homingAngleSpeed = homingAngleSpeed,
                wave = wave,
                waveSpeed = waveSpeed,
                waveRangeSize = waveRangeSize,
                pauseAndResume = pauseAndResume,
                pauseTime = pauseTime,
                resumeTime = resumeTime,
                axisMove = axisMove,
            };
            return StartCurrentMove();
        }

        private bool StartCurrentMove()
        {
            if (_currentMoveIndex >= bulletMoveCtrls.Count) return false;
            CurrentMoveCtrl.RegisterMoveFinish(OnCurrentMoveArrived);
            CurrentMoveCtrl.RegisterStartMove(OnStartMove);
            CurrentMoveCtrl.RegisterMoveBegin(OnMoveBegin);
            Debug.Log($"_memoryDataMove.speed {_memoryDataMove.speed}");
            return CurrentMoveCtrl.OnStartMove(
                _memoryDataMove.speed,
                _memoryDataMove.angle,
                _memoryDataMove.accelSpeed,
                _memoryDataMove.accelTurn,
                _memoryDataMove.homing,
                _memoryDataMove.homingTarget,
                _memoryDataMove.homingAngleSpeed,
                _memoryDataMove.wave,
                _memoryDataMove.waveSpeed,
                _memoryDataMove.waveRangeSize,
                _memoryDataMove.pauseAndResume,
                _memoryDataMove.pauseTime,
                _memoryDataMove.resumeTime,
                _memoryDataMove.axisMove
            );
        }

        private void OnMoveBegin()
        {
            CurrentMoveCtrl.UnRegisterMoveBegin(OnMoveBegin);
            onMoveBegin?.Invoke();
        }

        private void OnStartMove()
        {
            CurrentMoveCtrl.UnRegisterStartMove(OnStartMove);
            if (raiseEventEachMove || _currentMoveIndex == 0)
            {
                onStartMove?.Invoke();
            }
        }

        private void OnCurrentMoveArrived()
        {
            if (CurrentMoveCtrl != null)
            {
                CurrentMoveCtrl.UnRegisterMoveFinish(OnCurrentMoveArrived);
                if (CurrentMoveCtrl is IMoveMemory mm)
                {
                    _memoryDataMove = mm.GetCurrentMemoryDataMove(_memoryDataMove);
                }
            }

            _currentMoveIndex++;
            bool isFinishMove = bulletMoveCtrls.Count <= _currentMoveIndex;
            if (raiseEventEachMove || isFinishMove)
            {
                OnArrived();
                if (isFinishMove)
                {
                    return;
                }
            }

            StartCurrentMove();
        }

        public override IBulletMoveCtrl Clone()
        {
            var clone = (BulletMoveComplex)base.Clone();
            clone.bulletMoveCtrls = bulletMoveCtrls.Select(x => x.Clone()).ToList();
            clone.raiseEventEachMove = raiseEventEachMove;
            return clone;
        }

        public void StartMoveByIndex(int index)
        {
            _currentMoveIndex = index;
            StartCurrentMove();
        }

        public void AddBulletMoveCtrl(IBulletMoveCtrl moveCtrl)
        {
            AdditionalMoveCtrls.Add(moveCtrl);
            bulletMoveCtrls.Add(moveCtrl);
            moveCtrl.OnEnable(bullet);
        }

    }
}