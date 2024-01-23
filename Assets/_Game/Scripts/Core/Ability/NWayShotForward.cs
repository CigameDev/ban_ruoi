using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    
    public class NWayShotForward : ENwayShot
    {
        public float offsetForward = 0f;
        protected override IEnumerator ShotCoroutine()
        {
            if (_BulletNum <= 0 || _BulletSpeed <= 0f || _WayNum <= 0)
            {
                UnityEngine.Debug.LogWarning("Cannot shot because BulletNum or BulletSpeed or WayNum is not set.");
            }
            else
            {
                if (_Shooting)
                {
                    yield break;
                }

                _Shooting = true;
                int wayIndex = 0;
                for (int i = 0; i < _BulletNum; i++)
                {
                    /*if (_WayNum <= wayIndex)
                    {
                        wayIndex = 0;
                        if (0f < _NextLineDelay)
                        {
                            yield return StartCoroutine(UbhUtil.WaitForSeconds(_NextLineDelay));
                        }
                    }*/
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


                    UbhBullet bullet = GetBullet(base.transform.position, base.transform.rotation, false, _BulletPrefab);

                    if (bullet == null)
                    {
                        break;
                    }

                    bullet.transform.position = transform.position + Quaternion.Euler(0f, 0f, angle) * transform.up * offsetForward;

                    ShotBullet(angle: 0, bullet: bullet, speed: _BulletSpeed);
                    AutoReleaseBulletGameObject(bullet.gameObject);
                    wayIndex++;
                }

                FinishedShot();
                if (bossAtkPartern != null && bossAtkPartern.offTime > 0)
                {
                    yield return new WaitForSeconds(bossAtkPartern.offTime);
                }

                TriggerCallback();
            }
        }

        private void OnDrawGizmos()
        {
            for (int i = 0; i < _BulletNum; i++)
            {
                float baseAngle = (_WayNum % 2 != 0) ? _CenterAngle : (_CenterAngle - _BetweenAngle / 2f);
                var angle = UbhUtil.GetShiftedAngle(i, baseAngle, _BetweenAngle);
                if (isRightSide)
                {
                    angle = UbhUtil.GetShiftedAngleRight(i, baseAngle, _BetweenAngle);
                }

                if (isLeftSide)
                {
                    angle = UbhUtil.GetShiftedAngleLeft(i, baseAngle, _BetweenAngle);
                }
                
                
                Gizmos.DrawLine(transform.position,transform.position + Quaternion.Euler(0f, 0f, angle) * transform.up * offsetForward);
            }
        }
    }
}