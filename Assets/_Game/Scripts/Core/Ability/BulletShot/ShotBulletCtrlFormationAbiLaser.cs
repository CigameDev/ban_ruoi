using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.Serialization;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class ShotBulletCtrlFormationAbiLaser : ShotBulletCtrlFormation
    {
        public Vector3 targetPos = Vector3.zero;
        public float timeMove = 0.5f;
        public float timeDelay = 0.5f;
        public override void ShotBullet(int i, UbhBullet bullet, float bulletSpeed, float angle)
        {
            bullet.StartCoroutine(WaitToMove(bullet));
            base.ShotBullet(i, bullet, bulletSpeed, angle);
        }

        private IEnumerator WaitToMove(UbhBullet bullet)
        {
            yield return new WaitForSeconds(timeDelay);
            bullet.transform.DOLocalMove(targetPos, timeMove);
            bullet.transform.DOLocalRotate(Vector3.zero, timeMove);
        }

        public override IShotBulletCtrl Clone()
        {
            var clone = (ShotBulletCtrlFormationAbiLaser)SerializationUtility.CreateCopy(this);
            return clone;
        }
    }
}