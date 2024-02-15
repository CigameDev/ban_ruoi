using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class ShotBulletCtrlFormation : IShotTimingCtrl
    {
        private AbilityBaseUbhShot _shot;
        public List<Vector3> lstPos = new();
        public bool isWorld;
        public float delayShot;

        public IEnumerator OnBulletSpawn(UbhBullet bullet, int indexBullet)
        {
            if (!isWorld)
            {
                bullet.transform.SetParent(_shot.transform);
            }

            if (lstPos.Count > indexBullet && indexBullet >= 0)
            {
                bullet.transform.localPosition = lstPos[indexBullet];
            }

            yield return new WaitForEndOfFrame();
        }

        public void OnStartShot(AbilityBaseUbhShot abilityBaseUbhShot)
        {
            _shot = abilityBaseUbhShot;
        }

        public void OnShotEnable(AbilityBaseUbhShot abilityBaseUbhShot)
        {
            _shot = abilityBaseUbhShot;
        }

        public void OnShotDisabled()
        {
        }

        public void OnFinishShot()
        {
            
        }

        public void ShotBullet(UbhBullet bullet, float bulletSpeed, float angle)
        {
            if (delayShot > 0)
            {
                _shot.StartCoroutine(DelayShot(bullet, bulletSpeed, angle));
            }
            else
            {
                _shot.ShotBullet(bullet, bulletSpeed, angle);
            }
        }

        private IEnumerator DelayShot(UbhBullet bullet, float bulletSpeed, float angle)
        {
            yield return new WaitForSeconds(delayShot);
            
            if (!isWorld)
            {
                bullet.transform.SetParent(null);
            }

            _shot.ShotBullet(bullet, bulletSpeed, angle);
        }
    }
}