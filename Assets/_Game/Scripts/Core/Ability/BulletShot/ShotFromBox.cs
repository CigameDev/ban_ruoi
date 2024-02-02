using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace SpaceShip.Core
{
    public class ShotFromBox : UbhBaseShot
    {
        public float _NextLineDelay = 0.1f;
        [Header("x size left, y size right")]
        public Vector2 widthBoxSize = Vector2.one;
        [Header("x size back, y size forward")]
        public Vector2 heightBoxSize = Vector2.one;

        private int minNumBullet =2;
        private int maxNumBullet =5;
        public override void Shot()
        {
            StartCoroutine(ShotCoroutine());
        }

        protected virtual IEnumerator ShotCoroutine()
        {

            int r = UnityEngine.Random.Range(minNumBullet, maxNumBullet + 1);
            _BulletNum = r;
            if (_BulletNum <= 0 || _BulletSpeed <= 0f)
            {
                UnityEngine.Debug.LogWarning("Cannot shot because BulletNum or BulletSpeed or WayNum is not set.");
            }
            else
            {
                if (_Shooting)
                {
                    yield break;
                }

                _Shooting = true;
                int wayIndex = 0;
                for (int i = 0; i < _BulletNum; i++)
                {
                    if (0f < _NextLineDelay)
                    {
                        yield return StartCoroutine(UbhUtil.WaitForSeconds(_NextLineDelay));
                    }

                    Vector3 bulletPosition = base.transform.position;
                    
                    var randomPos = bulletPosition +
                                    (Vector3)(transform.right * Random.Range(-widthBoxSize.x, widthBoxSize.y));
                    randomPos = randomPos + transform.up * Random.Range(-heightBoxSize.x, heightBoxSize.y);
                    // Debug.DrawLine(randomPos, randomPos + transform.up * 3f, Color.green, 1f);

                    UbhBullet bullet = GetBullet(randomPos, base.transform.rotation, false, _BulletPrefab);

                    if (bullet == null)
                    {
                        break;
                    }

                    ShotBullet(angle: 0, bullet: bullet, speed: _BulletSpeed);
                    AutoReleaseBulletGameObject(bullet.gameObject);
                    wayIndex++;
                }

                FinishedShot();
                if (bossAtkPartern != null && bossAtkPartern.offTime > 0)
                {
                    yield return new WaitForSeconds(bossAtkPartern.offTime);
                }

                TriggerCallback();
            }
        }

        public bool drawGizmo = false;
        private void OnDrawGizmos()
        {
            if (drawGizmo)
            {
                Gizmos.color= Color.red;
                var center = transform.position;
                var centerA = center + transform.right * widthBoxSize.y + transform.up * heightBoxSize.y;
                var centerB = center + transform.right * -widthBoxSize.x + transform.up * heightBoxSize.y;
                var centerC = center + transform.right * -widthBoxSize.x + transform.up * -heightBoxSize.x;
                var centerD = center + transform.right * widthBoxSize.y + transform.up * -heightBoxSize.x;
                Gizmos.DrawLine(centerA,centerB);
                Gizmos.DrawLine(centerB,centerC);
                Gizmos.DrawLine(centerC,centerD);
                Gizmos.DrawLine(centerD,centerA);
            }
        }

        public void SetBulletNum(int min,int max)
        {
            maxNumBullet = max;
            minNumBullet = min;
        }
    }
}