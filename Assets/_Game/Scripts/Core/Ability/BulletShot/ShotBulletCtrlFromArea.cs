using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class ShotBulletCtrlFromArea : BaseShotTiming<ShotBulletCtrlFromBox>
    {
        public float ratioSceneWidthSize = 1f;
        public float ratioSceneHeightSize = 1f;
        public Vector2 normalizeCenterPoint = new Vector2(0.5f, 0.5f);
        public bool centerShot = false;

        [Header("If Vector zero inherit shot rotation")]
        public Vector3 bulletRotation = Vector2.up;
        
        public override IEnumerator OnBulletSpawn(UbhBullet bullet, int indexBullet)
        {
            yield return base.OnBulletSpawn(bullet, indexBullet);

            bullet.transform.position = GetRandomPos();

            var rotation = bulletRotation;
            if (rotation == Vector3.zero)
            {
                rotation = shot.transform.rotation.eulerAngles;
            }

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
                Random.Range(-ratioSceneWidthSize * dimWidthHalf,ratioSceneWidthSize * dimWidthHalf),
                Random.Range(-ratioSceneHeightSize * dimHeightHalf,ratioSceneHeightSize * dimHeightHalf)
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
    }
}