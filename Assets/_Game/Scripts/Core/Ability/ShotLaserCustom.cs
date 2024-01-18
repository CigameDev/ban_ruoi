using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    public class ShotLaserCustom : ShotLaser, ICustomFindTarget
    {
        public string debugId;
        [SerializeReference] public ISelectPosition selectTargetPosition;

        public GameObject prefabAim;
        public float timeAim;

        public override void Shot()
        {
            var shotCtrl = ShotCtrl; //preload
            StartCoroutine(ShotCoroutine());
        }

        protected override IEnumerator ShotCoroutine()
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

                for (int i = 0; i < _BulletNum; i++)
                {
                    if (0 < i && 0f < _BetweenDelay)
                    {
                        yield return StartCoroutine(UbhUtil.WaitForSeconds(_BetweenDelay));
                    }

                    var target = Vector3.zero;
                    var hasTarget = selectTargetPosition?.GetTarget(out target) ?? false;
                    
                    if (hasTarget && prefabAim)
                    {
                        var aim = prefabAim.Spawn();
                        aim.transform.position = target;
                        yield return new WaitForSeconds(timeAim);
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

                    var laser = bullet.GetComponent<LaserBeam>();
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
                    yield return new WaitForSeconds(stopLaser);
                    laser.Reset();
                    laser.gameObject.SetActive(value: false);
                }

                FinishedShot();
                if (bossAtkPartern != null && bossAtkPartern.offTime > 0)
                {
                    yield return new WaitForSeconds(bossAtkPartern.offTime);
                }

                TriggerCallback();
            }
        }

        public void UpdateSelectTargetPattern(ISelectPosition _selectPosition)
        {
            selectTargetPosition = _selectPosition;
        }

        public ISelectPosition GetCurrentSelectTargetPattern()
        {
            return selectTargetPosition;
        }
    }
}