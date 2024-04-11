using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class ShotAroundRadius : UbhBaseShot
	{
        [Header("Set Radius from the first one")]
        public float _radius = 1f;

        public float _BetweenDelay = 0.1f;
        public float ratioSceneWidthSize = 1f;
        public float ratioSceneHeightSize = 1f;
        public Vector2 normalizePos = new Vector2(0.5f, 0.5f);
        public Transform _TargetTransform;

        [Header("If Vector zero inherit shot rotation")]
        public Vector3 bulletRotation = Vector2.up;

        [Header("Link Bullet")]
        public LinkBullet linkBullet;

        protected override void Awake()
        {
            base.Awake();
        }

        public override void Shot()
        {
            if (_Shooting)
            {
                return;
            }

            StartCoroutine(ShotCoroutine());
        }

        private IEnumerator ShotCoroutine()
        {
            if (_BulletNum <= 0)
            {
                UnityEngine.Debug.LogWarning("Cannot shot because BulletNum or BulletSpeed is not set.");
            }
            else
            {
                if (_Shooting)
                {
                    yield break;
                }

                _Shooting = true;
                for (int i = 0; i < _BulletNum; i++)
                {
                    if (0 < i && 0f < _BetweenDelay)
                    {
                        yield return StartCoroutine(UbhUtil.WaitForSeconds(_BetweenDelay));
                    }


                    var camSize = Camera.main.orthographicSize;
                    var dimHeightHalf = camSize;
                    var dimWidthHalf = Camera.main.aspect * dimHeightHalf;
                    
                    var spawnPoint = (Vector3)_TargetTransform.transform.position;
                    var sourceSpawnPoint = Vector3.zero;
                    if (_TargetTransform.TryGetComponent(out UbhBullet ubhBullet)) {
                        Debug.Log($"ubhBullet {ubhBullet}");
                        var sourceShot = (UbhLinearLockOnShotRadius)ubhBullet.SourceShot;
                        sourceSpawnPoint = ubhBullet.SourceShot.transform.position;
                        var targetCtrl = sourceShot.memoryPos;
                        if (targetCtrl != null) {
                            Debug.Log($"target {targetCtrl}");
                            spawnPoint = targetCtrl;
                        }
                    }
                    var minX = -ratioSceneWidthSize * dimWidthHalf;
                    var maxX = ratioSceneWidthSize * dimWidthHalf;
                    var minY = -ratioSceneHeightSize * dimHeightHalf + _radius;
                    var maxY = ratioSceneHeightSize * dimHeightHalf;

                    Vector3 offsetFromTarget;
                    do
                    {
                        offsetFromTarget = new Vector3(
                            Random.Range(minX, maxX),
                            Random.Range(minY, maxY),0
                        ).normalized * _radius;
                    } while (offsetFromTarget.x < minX || offsetFromTarget.x > maxX || offsetFromTarget.y < minY || offsetFromTarget.y > maxY );
                    Vector3 newPosition = spawnPoint + offsetFromTarget;
                    Vector3 direction = (newPosition - spawnPoint).normalized;
                    spawnPoint += direction * _radius;
                    var rotation = bulletRotation;
                    if (rotation == Vector3.zero)
                    {
                        rotation = transform.rotation.eulerAngles;
                    }

                    UbhBullet bullet = GetBullet(sourceSpawnPoint, Quaternion.Euler(rotation));
                    if(linkBullet != null)
                    {
                        linkBullet.SetSecondPoint(bullet);
                        //linkBullet.SetRotate(true);
                    }
                    
                    if (bullet.TryGetComponent(out EnemyController enemy) && bossAtkPartern != null &&
                        bossAtkPartern.id > 0)
                    {
                        var boss = UbhUtil.FindInParents<BossController>(ShotCtrl.gameObject);
                        var hp = (bossAtkPartern.hpMul / 100) * boss.GetMaxHP();
                        enemy.SetHPMax(hp);
                    }

                    if (bullet == null)
                    {
                        break;
                    }

                    var _Angle = GetZangleFromTwoPosition(sourceSpawnPoint, spawnPoint);
                    if (bullet.TryGetComponent<IReceiveTarget>(out var receiveTarget))
                    {
                        receiveTarget.SetTarget(spawnPoint);
                    }
                    ShotBullet(bullet, _BulletSpeed, _Angle);
                    
                    AutoReleaseBulletGameObject(bullet.gameObject);
                }

                FinishedShot();
                if (bossAtkPartern != null && bossAtkPartern.offTime > 0)
                {
                    yield return new WaitForSeconds(bossAtkPartern.offTime);
                }

                TriggerCallback();
            }
        }

        private float GetZangleFromTwoPosition(Vector3 fromTrans, Vector3 toTrans)
        {
            if (fromTrans == null || toTrans == null)
            {
                return 0f;
            }

            Vector3 position = toTrans;
            float x = position.x;
            Vector3 position2 = fromTrans;
            float y = x - position2.x;
            Vector3 position3 = toTrans;
            float y2 = position3.y;
            Vector3 position4 = fromTrans;
            float x2 = y2 - position4.y;
            float angle = Mathf.Atan2(y, x2) * 57.29578f;
            return 0f - UbhUtil.Get360Angle(angle);
        }
    }
	
}