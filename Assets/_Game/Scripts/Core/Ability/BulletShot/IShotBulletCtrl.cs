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
    }

    /// <summary>
    /// interface indicate control when bullet start move
    /// </summary>
    public interface IShotTimingCtrl : IShotBulletCtrl
    {
        void ShotBullet(UbhBullet bullet, float bulletSpeed, float angle);
    }
}