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
            CurrentMoveCtrl.RegisterMoveFinish(OnCurrentMoveArrived);
            CurrentMoveCtrl.RegisterStartMove(OnStartMove);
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

        private void OnStartMove()
        {
            CurrentMoveCtrl.UnRegisterStartMove(OnStartMove);
            onStartMove?.Invoke();
        }

        private void OnCurrentMoveArrived()
        {
            CurrentMoveCtrl.UnRegisterMoveFinish(OnCurrentMoveArrived);
            _currentMoveIndex++;
            if (bulletMoveCtrls.Count <= _currentMoveIndex)
            {
                OnArrived();
                return;
            }
            StartCurrentMove();
        }

        public override IBulletMoveCtrl Clone()
        {
            var clone = (BulletMoveComplex)base.Clone();
            clone.bulletMoveCtrls = bulletMoveCtrls.Select(x => x.Clone()).ToList();
            return clone;
        }
        
        
    }

}