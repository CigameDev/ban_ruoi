using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class ShotBulletCtrlWrapMulti : IShotTimingCtrl,ICtrlBulletSpawnPos
    {
        public int priorityTimingCtrl;
        public bool IsUseMulti => (shotBulletCtrls?.Count ?? 0) > 1;

        [InfoBox("Need to true to play multi bullet timing", InfoMessageType.Warning, "IsUseMulti")]
        public bool playMultiTiming;

        [SerializeReference] public List<IShotBulletCtrl> shotBulletCtrls = new();

        public IEnumerator OnBulletSpawn(UbhBullet bullet, int indexBullet)
        {
            foreach (var c in shotBulletCtrls)
            {
                if (c.IsCoroutineSpawn())
                {
                    yield return c.OnBulletSpawn(bullet, indexBullet);
                }
                else
                {
                    bullet.StartCoroutine(c.OnBulletSpawn(bullet, indexBullet));
                }
            }
        }

        public bool IsCoroutineSpawn()
        {
            foreach (var c in shotBulletCtrls)
            {
                if (c.IsCoroutineSpawn())
                {
                    return true;
                }
            }

            return false;
        }

        protected AbilityBaseUbhShot _shot;
        public void OnStartShot(AbilityBaseUbhShot abilityBaseUbhShot)
        {
            _shot = abilityBaseUbhShot;
            foreach (var c in shotBulletCtrls)
            {
                c.OnStartShot(abilityBaseUbhShot);
            }
        }

        public void OnShotEnable(AbilityBaseUbhShot abilityBaseUbhShot)
        {
            _shot = abilityBaseUbhShot;
            foreach (var c in shotBulletCtrls)
            {
                c.OnShotEnable(abilityBaseUbhShot);
            }
        }

        public void OnShotDisabled()
        {
            foreach (var c in shotBulletCtrls)
            {
                c.OnShotDisabled();
            }
        }

        public void OnFinishShot()
        {
            foreach (var c in shotBulletCtrls)
            {
                c.OnFinishShot();
            }
        }

        public IShotBulletCtrl Clone()
        {
            return new ShotBulletCtrlWrapMulti()
            {
                shotBulletCtrls = shotBulletCtrls.Select(x => x.Clone()).ToList(),
                priorityTimingCtrl = priorityTimingCtrl
            };
        }

        public void OnBeforeSpawnBullet(int indexBullet, AbilityBaseUbhShot abilityBaseUbhShot)
        {
            _shot = abilityBaseUbhShot;
            foreach (var c in shotBulletCtrls)
            {
                c.OnBeforeSpawnBullet(indexBullet, abilityBaseUbhShot);
            }
        }

        public void OnGetBulletDone(UbhBullet bullet, int i)
        {
            foreach (var c in shotBulletCtrls)
            {
                c.OnGetBulletDone(bullet, i);
            }
        }

        public void OnStopShot()
        {
            for (int i = shotBulletCtrls.Count - 1; i >= 0; i--)
            {
                shotBulletCtrls[i].OnStopShot();
            }
        }

        public void ShotBullet(int i, UbhBullet bullet, float bulletSpeed, float angle)
        {
            if (playMultiTiming)
            {
                foreach (var c in shotBulletCtrls)
                {
                    if (c is IShotTimingCtrl stc)
                    {
                        stc.ShotBullet(i, bullet, bulletSpeed, angle);
                    }
                }
            }
            else
            {
                ((IShotTimingCtrl)shotBulletCtrls.Where(x => x is IShotTimingCtrl)
                        .OrderByDescending(x => ((IShotTimingCtrl)x).GetPriority()).FirstOrDefault())
                    ?.ShotBullet(i, bullet, bulletSpeed, angle);
            }
        }

        public int GetPriority()
        {
            return priorityTimingCtrl;
        }

        public UbhBullet GetBullet(int indexBullet, Func<UbhBullet> defaultSupplyBullet)
        {
            foreach (var c in shotBulletCtrls)
            {
                if (c is ICtrlBulletSpawnPos cbs)
                {
                    return cbs.GetBullet(indexBullet,defaultSupplyBullet);
                }
            }

            return defaultSupplyBullet.Invoke();
        }
    }
}