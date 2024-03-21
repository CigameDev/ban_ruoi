using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class ShotBulletCtrlFromArea : BaseShotTiming<ShotBulletCtrlFromBox>, ICtrlBulletSpawnPos
    {
        public float ratioSceneWidthSize = 1f;
        public float ratioSceneHeightSize = 1f;
        [Header("Make Shot center")] public bool centerShot = false;
        [ShowIf("@!centerShot")] public Vector2 normalizeCenterPoint = new Vector2(0.5f, 0.5f);

        [Header("If Vector zero inherit shot rotation, reference direction in 2d")]
        public Vector3 bulletRotation = Vector2.zero;


        public UbhBullet GetBullet(int indexBullet, Func<UbhBullet> defaultSupplyBullet)
        {
            var pos = GetRandomPos();

            var rotation = Quaternion.Euler(0f,0f,Vector2.SignedAngle(Vector2.up,bulletRotation));
            if (bulletRotation == Vector3.zero)
            {
                rotation = shot.transform.rotation;
            }

            var rot = rotation;
            return shot.GetBullet(pos, rot);
        }

        public override IEnumerator OnBulletSpawn(UbhBullet bullet, int indexBullet)
        {
            yield return base.OnBulletSpawn(bullet, indexBullet);

            yield return null;
        }

        private Vector3 GetRandomPos()
        {
            var camSize = Camera.main.orthographicSize;
            var dimHeightHalf = camSize;
            var dimWidthHalf = Camera.main.aspect * dimHeightHalf;

            var spawnPoint = centerShot
                ? (Vector2)shot.transform.position
                : (new Vector2(-dimWidthHalf, -dimHeightHalf) + new Vector2(normalizeCenterPoint.x * 2 * dimWidthHalf,
                    normalizeCenterPoint.y * 2 * dimHeightHalf));

            spawnPoint = spawnPoint + new Vector2(
                Random.Range(-ratioSceneWidthSize * dimWidthHalf, ratioSceneWidthSize * dimWidthHalf),
                Random.Range(-ratioSceneHeightSize * dimHeightHalf, ratioSceneHeightSize * dimHeightHalf)
            );
            return spawnPoint;
        }

        public override IShotBulletCtrl Clone()
        {
            var clone = (ShotBulletCtrlFromArea)base.Clone();
            clone.ratioSceneWidthSize = ratioSceneWidthSize;
            clone.ratioSceneHeightSize = ratioSceneHeightSize;
            clone.normalizeCenterPoint = normalizeCenterPoint;
            clone.centerShot = centerShot;
            clone.bulletRotation = bulletRotation;
            return clone;
        }

        public override void OnStopShot()
        {
        }

    }
}