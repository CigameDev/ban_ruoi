using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    public class UbhLinearLockOnShotRadius : UbhLinearLockOnShot,IReceiveTarget
    {
        public float radius;
        public Vector3 memoryPos;

        // public override void Shot()
        // {
        //     var bullet = Instantiate(_BulletPrefab);
        //     bullet.transform.position = transform.position;
        //     
        //     _Angle = UbhUtil.GetAngleFromTwoPosition(transform.position, memoryPos, base.ShotCtrl._AxisMove);
        //     bullet.transform.SetEulerAnglesZ(_Angle);
        //     
        //     if (bullet.TryGetComponent<IReceiveTarget>(out var component))
        //     {
        //         component.SetTarget(memoryPos);
        //     }
        // }

        public override void Shot()
        {
            if (_Shooting)
            {
                return;
            }

            AimTarget();
            if (_TargetTransform == null)
            {
                UnityEngine.Debug.LogWarning("Cannot shot because TargetTransform is not set.");
                return;
            }

            if (_repeat > 0 && countShot >= _repeat)
            {
                base.ShotCtrl.StopShotRoutine();
                base.TriggerCallback();
                return;
            }

            base.Shot();
            countShot++;
            if (_Aiming)
            {
                StartCoroutine(AimingCoroutine());
            }
        }

        protected override void AimTarget()
        {
            if (_TargetTransform == null && _SetTargetFromTag)
            {
                _TargetTransform = UbhUtil.GetTransformFromTagName(_TargetTagName);
            }
            
            if (_TargetTransform != null)
            {
                _Angle = UbhUtil.GetAngleFromTwoPosition(transform.position, memoryPos, base.ShotCtrl._AxisMove);
                transform.SetEulerAnglesZ(_Angle);
                Debug.DrawLine(transform.position, memoryPos, Color.red, 1f);
            }
        }



        protected override void ShotBullet(UbhBullet bullet, float speed, float angle, bool homing = false, Transform homingTarget = null,
            float homingAngleSpeed = 0, bool wave = false, float waveSpeed = 0, float waveRangeSize = 0)
        {
            base.ShotBullet(bullet, speed, angle, homing, homingTarget, homingAngleSpeed, wave, waveSpeed, waveRangeSize);
            
            if (bullet != null)
            {
                if (bullet.TryGetComponent<IReceiveTarget>(out var component))
                {
                    component.SetTarget(memoryPos);
                }
            }
        }

        public void SetTarget(Vector3 memoryPos)
        {
            this.memoryPos = memoryPos;
        }
    }

    public interface IReceiveTarget
    {
        void SetTarget(Vector3 memoryPos);
    }
}