using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class ShotBulletCtrlFromBox : BaseShotTiming<ShotBulletCtrlFromBox>
    {
        public Vector3 halfSizeBox;
        public Vector3 offsetToShot;

        public override IEnumerator OnBulletSpawn(UbhBullet bullet, int indexBullet)
        {
            yield return base.OnBulletSpawn(bullet, indexBullet);


            bullet.transform.position = GetRandomPos();

            yield return null;
        }

        private Vector3 GetRandomPos()
        {
            var pos = shot.transform.position + offsetToShot;
            return pos + new Vector3(
                Random.Range(-halfSizeBox.x, halfSizeBox.x),
                Random.Range(-halfSizeBox.y, halfSizeBox.y),
                Random.Range(-halfSizeBox.z, halfSizeBox.z)
            );
        }

        public override IShotBulletCtrl Clone()
        {
            var clone = (ShotBulletCtrlFromBox)base.Clone();
            clone.halfSizeBox = halfSizeBox;
            clone.offsetToShot = offsetToShot;
            return clone;
        }
    }
}