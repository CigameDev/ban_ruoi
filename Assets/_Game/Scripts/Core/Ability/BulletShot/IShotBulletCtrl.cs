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
        void OnBeforeSpawnBullet(int indexBullet);
        void OnGetBulletDone(UbhBullet bullet, int i);
    }

    /// <summary>
    /// interface indicate control when bullet start move
    /// </summary>
    public interface IShotTimingCtrl : IShotBulletCtrl
    {
        void ShotBullet(int i, UbhBullet bullet, float bulletSpeed, float angle);
    }

    [System.Serializable]
    public abstract class BaseShotTiming<T> : IShotTimingCtrl where T : BaseShotTiming<T>,new()
    {
        protected AbilityBaseUbhShot shot;
        public float delayShot;
        public bool isWorld;

        public virtual IEnumerator OnBulletSpawn(UbhBullet bullet, int indexBullet)
        {
            if (!isWorld)
            {
                bullet.transform.SetParent(shot.transform);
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
            return clone;
        }

        public virtual void OnBeforeSpawnBullet(int indexBullet)
        {
            
        }

        public virtual void OnGetBulletDone(UbhBullet bullet, int i)
        {
            
        }

        public virtual void ShotBullet(int i, UbhBullet bullet, float bulletSpeed, float angle)
        {
            if (delayShot > 0)
            {
                shot.StartCoroutine(DelayShot(bullet, bulletSpeed, angle));
            }
            else
            {
                shot.ShotBullet(bullet, bulletSpeed, angle);
            }
        }

        private IEnumerator DelayShot(UbhBullet bullet, float bulletSpeed, float angle)
        {
            yield return new WaitForSeconds(delayShot);

            if (!isWorld)
            {
                bullet.transform.SetParent(null);
            }

            shot.ShotBullet(bullet, bulletSpeed, angle);
        }
    }
}