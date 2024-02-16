using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class ShotBulletCtrlFormation : IShotTimingCtrl
    {
        private AbilityBaseUbhShot _shot;
        public List<BulletNumberToFormationConfig> formationCollection;
        private List<Vector3> lstPos = new();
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
                bullet.transform.position = _shot.transform.position + lstPos[indexBullet];
            }

            yield return null;
        }

        public bool IsCoroutineSpawn()
        {
            return false;
        }

        public void OnStartShot(AbilityBaseUbhShot abilityBaseUbhShot)
        {
            _shot = abilityBaseUbhShot;
            lstPos = formationCollection.FirstOrDefault(x => x.numberBullet.Contains(_shot._BulletNum))?.lstPos;
            if (lstPos == null)
            {
                lstPos = formationCollection.First()?.lstPos;
            }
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

    [System.Serializable]
    public class BulletNumberToFormationConfig
    {
        public List<int> numberBullet;
        public List<Vector3> lstPos = new();
    }
}