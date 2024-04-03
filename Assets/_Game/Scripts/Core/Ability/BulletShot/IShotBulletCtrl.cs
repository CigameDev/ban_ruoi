using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    public interface IShotBulletCtrl
    {
        /// <summary>
        /// call right after bullet spawn to set position
        /// </summary>
        /// <param name="bullet"></param>
        /// <param name="indexBullet"></param>
        /// <returns></returns>
        IEnumerator OnBulletSpawn(UbhBullet bullet, int indexBullet);

        bool IsCoroutineSpawn();
        void OnStartShot(AbilityBaseUbhShot abilityBaseUbhShot);
        void OnShotEnable(AbilityBaseUbhShot abilityBaseUbhShot);
        void OnShotDisabled();
        void OnFinishShot();

        IShotBulletCtrl Clone();
        void OnBeforeSpawnBullet(int indexBullet, AbilityBaseUbhShot abilityBaseUbhShot);
        void OnGetBulletDone(UbhBullet bullet, int i);
        void OnStopShot();
    }

    /// <summary>
    /// interface indicate control when bullet start move
    /// </summary>
    public interface IShotTimingCtrl : IShotBulletCtrl
    {
        void ShotBullet(int i, UbhBullet bullet, float bulletSpeed, float angle);

        public int GetPriority();
    }

    public interface ICtrlBulletSpawnPos
    {
        UbhBullet GetBullet(int indexBullet,Func<UbhBullet> defaultSupplyBullet);
    }

    [System.Serializable]
    public abstract class BaseShotBulletCtrl : IShotBulletCtrl
    {
        protected AbilityBaseUbhShot shotCtrl;

        /// <summary>
        /// coroutine spawn bullet, use to set bullet position when spawn, and animate appear
        /// </summary>
        /// <param name="bullet"></param>
        /// <param name="indexBullet"></param>
        /// <returns></returns>
        public virtual IEnumerator OnBulletSpawn(UbhBullet bullet, int indexBullet)
        {
            yield return null;
        }

        /// <summary>
        /// if true OnBulletSpawn will be called with yield(affect time ShotCoroutine), false will be called with StartCoroutine(not affect time shotcoroutine)
        /// </summary>
        /// <returns></returns>
        public virtual bool IsCoroutineSpawn()
        {
            return false;
        }

        /// <summary>
        /// call before start shot bullet section
        /// </summary>
        /// <param name="abilityBaseUbhShot"></param>
        public virtual void OnStartShot(AbilityBaseUbhShot abilityBaseUbhShot)
        {
            shotCtrl = abilityBaseUbhShot;
        }


        /// <summary>
        /// call when finish shot section
        /// </summary>
        public virtual void OnFinishShot()
        {
        }

        /// <summary>
        /// call when shot enable and shot bullet ctrl already assign for shot before enable 
        /// </summary>
        /// <param name="abilityBaseUbhShot"></param>
        public virtual void OnShotEnable(AbilityBaseUbhShot abilityBaseUbhShot)
        {
            shotCtrl = abilityBaseUbhShot;
        }

        /// <summary>
        /// call when shot disabled and shot bullet ctrl already assign for shot before disabled 
        /// </summary>
        /// <param name="abilityBaseUbhShot"></param>
        public virtual void OnShotDisabled()
        {
        }

        /// <summary>
        /// must implement, create new instance copy from current bullet ctrl
        /// </summary>
        /// <returns></returns>
        public abstract IShotBulletCtrl Clone();

        /// <summary>
        /// call before spawn bullet, can change bullet prefab before spawn
        /// </summary>
        /// <param name="indexBullet"></param>
        public virtual void OnBeforeSpawnBullet(int indexBullet, AbilityBaseUbhShot abilityBaseUbhShot)
        {
        }

        /// <summary>
        /// call after spawn bullet done, can add behavior, set position
        /// </summary>
        /// <param name="bullet"></param>
        /// <param name="i"></param>
        public virtual void OnGetBulletDone(UbhBullet bullet, int i)
        {
        }

        public abstract void OnStopShot();
    }

    [System.Serializable]
    public abstract class BaseShotTiming<T> : IShotTimingCtrl where T : BaseShotTiming<T>, new()
    {
        public int priorityTimingCtrl;
        protected AbilityBaseUbhShot shot;

        /// <summary>
        /// spawn but delay to shot
        /// </summary>
        public float delayShot;

        public bool isWorld = true;

        public virtual IEnumerator OnBulletSpawn(UbhBullet bullet, int indexBullet)
        {
            if (!isWorld)
            {
                bullet.transform.SetParentKeepScale(shot.transform);
            }

            yield return null;
        }

        public virtual bool IsCoroutineSpawn()
        {
            return false;
        }

        public virtual void OnStartShot(AbilityBaseUbhShot abilityBaseUbhShot)
        {
            shot = abilityBaseUbhShot;
        }

        public virtual void OnShotEnable(AbilityBaseUbhShot abilityBaseUbhShot)
        {
            shot = abilityBaseUbhShot;
        }

        public virtual void OnShotDisabled()
        {
        }

        public virtual void OnFinishShot()
        {
        }

        public virtual IShotBulletCtrl Clone()
        {
            var clone = (BaseShotTiming<T>)new T();
            clone.delayShot = delayShot;
            clone.isWorld = isWorld;
            clone.priorityTimingCtrl = priorityTimingCtrl;
            return clone;
        }

        public virtual void OnBeforeSpawnBullet(int indexBullet, AbilityBaseUbhShot abilityBaseUbhShot)
        {
        }

        public virtual void OnGetBulletDone(UbhBullet bullet, int i)
        {
        }

        public abstract void OnStopShot();

        public virtual void ShotBullet(int i, UbhBullet bullet, float bulletSpeed, float angle)
        {
            if (!bullet.gameObject.activeInHierarchy)
            {
                return;
            }
            if (delayShot > 0)
            {
                shot.StartCoroutine(DelayShot(bullet, bulletSpeed, angle));
            }
            else
            {
                shot.ShotBullet(bullet, bulletSpeed, angle);
            }
        }

        public int GetPriority()
        {
            return priorityTimingCtrl;
        }

        private IEnumerator DelayShot(UbhBullet bullet, float bulletSpeed, float angle)
        {
            yield return new WaitForSeconds(delayShot);
            if (!bullet.gameObject.activeInHierarchy)
            {
                yield break;
            }

            if (!isWorld)
            {
                bullet.transform.SetParent(null);
            }

            shot.ShotBullet(bullet, bulletSpeed, angle);
        }
    }
}