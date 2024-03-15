using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class ShotBulletCtrlDelayByIndex : BaseShotTiming<ShotBulletCtrlDelayByIndex>
    {
        public float delayByIndex;


        public override void OnStopShot()
        {
            
        }

        public override void ShotBullet(int i, UbhBullet bullet, float bulletSpeed, float angle)
        {
            bullet.StartCoroutine(DoDelayShot(delayByIndex * i, i, bullet, bulletSpeed, angle));
        }

        private IEnumerator DoDelayShot(float f, int i, UbhBullet bullet, float bulletSpeed, float angle)
        {
            yield return new WaitForSeconds(f);
            base.ShotBullet(i, bullet, bulletSpeed, angle);
        }

        public override IShotBulletCtrl Clone()
        {
            var clone = (ShotBulletCtrlDelayByIndex)base.Clone();
            clone.delayByIndex = delayByIndex;
            return base.Clone();
        }
    }
}