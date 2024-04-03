using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class ShotBulletSameTime : BaseShotTiming<ShotBulletSameTime>
    {
        public float delayLastBullet;
        private List<MemoryBulletShotData> _memoryBulletShotDatas = new List<MemoryBulletShotData>();
        private int totalBullet;
        public override void OnStopShot()
        {
            //coroutin on baseshot should already cancel
        }

        public override IEnumerator OnBulletSpawn(UbhBullet bullet, int indexBullet)
        {
            //cancel set parent world when spawn
            yield return null;
        }

        public override void ShotBullet(int i, UbhBullet bullet, float bulletSpeed, float angle)
        {
            if (i == 0)
            {
                _memoryBulletShotDatas.Clear();
                totalBullet = bullet.SourceShot._BulletNum;
            }

            _memoryBulletShotDatas.Add(new MemoryBulletShotData()
                { index = i, bullet = bullet, speed = bulletSpeed, angle = angle });

            if (i == (totalBullet - 1))
            {
                foreach (var d in _memoryBulletShotDatas)
                {
                    shot.StartCoroutine(DoDelayShot(delayLastBullet, d.index, d.bullet, d.speed, d.angle));
                }
            }
           
        }

        private IEnumerator DoDelayShot(float f, int i, UbhBullet bullet, float bulletSpeed, float angle)
        {
            yield return new WaitForSeconds(f);
            base.ShotBullet(i, bullet, bulletSpeed, angle);
        }

        public override IShotBulletCtrl Clone()
        {
            var clone = (ShotBulletSameTime)base.Clone();
            clone.delayLastBullet = delayLastBullet;
            return base.Clone();
        }
    }

    [System.Serializable]
    public class MemoryBulletShotData
    {
        public int index;
        public UbhBullet bullet;
        public float speed;
        public float angle;
    }
}