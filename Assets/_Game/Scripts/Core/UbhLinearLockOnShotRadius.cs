using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    public class UbhLinearLockOnShotRadius : UbhLinearLockOnShot,IReceiveTarget
    {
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
                // Debug.DrawLine(transform.position, memoryPos, Color.red, 1f);
            }
        }



        public override void ShotBullet(UbhBullet bullet, float speed, float angle, bool homing = false, Transform homingTarget = null,
            float homingAngleSpeed = 0, bool wave = false, float waveSpeed = 0, float waveRangeSize = 0)
        {
            base.ShotBullet(bullet, speed, angle, homing, homingTarget, homingAngleSpeed, wave, waveSpeed, waveRangeSize);
            
            if (bullet != null)
            {
                if (bullet.TryGetComponent<IReceiveTarget>(out var component))
                {
                    component.SetTarget(GetTarget());
                }
            }
        }

        protected virtual Vector3 GetTarget()
        {
            return memoryPos;
        }

        public void SetTarget(Vector3 memoryPos)
        {
            this.memoryPos = memoryPos;
        }

        public void SetTargetV2(Vector2 memoryPos)
        {
            this.memoryPos = memoryPos;
        }

        public void SetTargetTransform(ISupplyPosition target)
        {
            SetTarget(target.GetPosition());
        }
    }

    public interface IReceiveTarget
    {
        void SetTarget(Vector3 memoryPos);

        void SetTargetTransform(ISupplyPosition target);
    }
}