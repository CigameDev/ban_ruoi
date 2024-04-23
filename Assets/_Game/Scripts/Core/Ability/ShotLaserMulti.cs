using System.Collections;
using System.Collections.Generic;
using MEC;
using UnityEngine;

namespace SpaceShip.Core
{
    public class ShotLaserMulti : ENwayShot, ICustomFindTarget,ILaserConfig
    {
        public string debugId;
        [SerializeReference] public IFindTarget selectTargetPosition;
        
        
        public float offsetForward = 0f;
        public float stopLaser = 0.5f;
        public GameObject prefabAim;
        public float timeAim;
        private List<LaserBeam> activeLaser;
        public override void Shot()
        {
            var shotCtrl = ShotCtrl; //preload
            StartCoroutine(ShotCoroutine());
            Debug.Log("ban laser");
        }

        protected IEnumerator ShotCoroutine()
        {
            if (_BulletNum <= 0 || _BulletSpeed <= 0f)
            {
                UnityEngine.Debug.LogWarning("Cannot shot because BulletNum or BulletSpeed is not set.");
            }
            else
            {
                if (_Shooting)
                {
                    yield break;
                }

                _Shooting = true;
                activeLaser = new List<LaserBeam>();

                for (int i = 0; i < _BulletNum; i++)
                {
                    var wayIndex = i;
                    var target = Vector3.zero;
                    var hasTarget = selectTargetPosition?.GetTarget(out target,transform) ?? false;
                    
                    if (hasTarget && prefabAim)
                    {
                        var aim = prefabAim.Spawn();
                        aim.transform.position = target;
                        yield return new WaitForSeconds(timeAim);
                    }
                    
                    float baseAngle = (_WayNum % 2 != 0) ? _CenterAngle : (_CenterAngle - _BetweenAngle / 2f);
                    var angle = UbhUtil.GetShiftedAngle(wayIndex, baseAngle, _BetweenAngle);
                    if (isRightSide)
                    {
                        angle = UbhUtil.GetShiftedAngleRight(wayIndex, baseAngle, _BetweenAngle);
                    }

                    if (isLeftSide)
                    {
                        angle = UbhUtil.GetShiftedAngleLeft(wayIndex, baseAngle, _BetweenAngle);
                    }
                    
                    UbhBullet bullet = GetBullet(transform.position, transform.rotation);
                    if (debugId == "test")
                    {
                        var stop = true;
                    }
                    
                    if (bullet == null)
                    {
                        break;
                    }

                    bullet.transform.SetParent(transform);
                    bullet.transform.position = transform.position + Quaternion.Euler(0f, 0f, angle) * transform.up * offsetForward;

                    var laser = bullet.GetComponent<LaserBeam>();
                    activeLaser.Add(laser);
                    laser.UpdatePower(damage * multiDamage);
                    laser.SetOwner(ShotCtrl.owner);
                    // laser.transform.SetEulerAnglesZ(0);
                    laser.gameObject.SetActive(true);
                    laser.actvieLaser();
                    if (hasTarget && bullet.TryGetComponent<IReceiveTarget>(out var receiveTarget))
                    {
                        receiveTarget.SetTarget(target);
                    }
                    //ShotBullet(bullet, _BulletSpeed, _Angle);
                    AutoReleaseBulletGameObject(bullet.gameObject);
                    // yield return new WaitForSeconds(stopLaser);
                }
                yield return new WaitForSeconds(stopLaser);
                ForceStopLaser();

                FinishedShot();
                if (bossAtkPartern != null && bossAtkPartern.offTime > 0)
                {
                    yield return new WaitForSeconds(bossAtkPartern.offTime);
                }

                TriggerCallback();
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            StopAllCoroutines();
        }

        public void ForceStopLaser()
        {
            foreach (var laser in activeLaser)
            {
                laser.Reset();
                Timing.CallDelayed(laser.warmupTime, Segment.Update, () =>
                {
                    laser.gameObject.SetActive(value: false);
                });
            }
            FinishedShot();
            TriggerCallback();
        }

        public void ForceStopLaser(float delay)
        {
            foreach (var laser in activeLaser)
            {
                laser.StopLaser(delay);
                Timing.CallDelayed(delay, Segment.Update, () =>
                {
                    laser.gameObject.SetActive(value: false);
                });
            }
            FinishedShot();
            TriggerCallback();
        }
        public void UpdateSelectTargetPattern(IFindTarget findTarget)
        {
            selectTargetPosition = findTarget;
        }

        public IFindTarget GetCurrentSelectTargetPattern()
        {
            return selectTargetPosition;
        }

        public void UpdateLaserDuration(float value)
        {
            stopLaser = value;
        }

        public float GetCurrentLaserDuration()
        {
            return stopLaser;
        }
    }
}