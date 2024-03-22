using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class BulletMoveComplex : BaseBulletMoveCtrlTargetSupply<BulletMoveComplex>
    {
        public bool raiseEventEachMove;
        [SerializeReference] public List<IBulletMoveCtrl> bulletMoveCtrls = new();

        private int _currentMoveIndex;
        private MemoryDataMove _memoryDataMove;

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
            CurrentMoveCtrl.RegisterStartMove(OnMoveBegin);
            if (raiseEventEachMove || _currentMoveIndex == 0)
            {
                onMoveBegin?.Invoke();
            }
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

    }

    public interface IMoveMemory
    {
        MemoryDataMove GetCurrentMemoryDataMove(MemoryDataMove memory);
    }
}