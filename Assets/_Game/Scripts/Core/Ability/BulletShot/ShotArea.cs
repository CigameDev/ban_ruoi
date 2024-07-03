using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace SpaceShip.Core
{
    public class ShotArea : UbhBaseShot
    {
        public float _BetweenDelay = 0.1f;

        public bool _SetTargetFromTag = true;

        public string _TargetTagName = "Player";

        public Transform _TargetTransform;

        public float ratioSceneWidthSize = 1f;
        public float ratioSceneHeightSize = 1f;
        public Vector2 normalizePos = new Vector2(0.5f, 0.5f);
        public bool centerPlayer = false;
        [Header("If Vector zero inherit shot rotation")]
        public Vector3 bulletRotation = Vector2.up;
        public bool exactTarget;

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

            AimTarget();
            if (_TargetTransform == null)
            {
                UnityEngine.Debug.LogWarning("Cannot shot because TargetTransform is not set.");
                return;
            }

            StartCoroutine(ShotCoroutine());
        }

        private void AimTarget()
        {
            if (_TargetTransform == null && _SetTargetFromTag)
            {
                _TargetTransform = UbhUtil.GetTransformFromTagName(_TargetTagName);
            }

            if (_TargetTransform != null)
            {
                var camHeight = Camera.main.orthographicSize;
                var randomX = UnityEngine.Random.Range(-camHeight / 2, camHeight / 2);
                var spawnPoint = new Vector3(randomX, camHeight + 1.5f, 0);
            }
        }


        private IEnumerator ShotCoroutine()
        {
            if (_BulletNum <= 0 || _BulletSpeed <= 0f)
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

                    var spawnPoint = centerPlayer
                        ? (Vector2)_TargetTransform.transform.position
                        : (new Vector2(-dimWidthHalf, -dimHeightHalf) + new Vector2(normalizePos.x * 2 * dimWidthHalf,
                            normalizePos.y * 2 * dimHeightHalf));
                    
                    spawnPoint = spawnPoint + new Vector2(
                        Random.Range(-ratioSceneWidthSize * dimWidthHalf,ratioSceneWidthSize * dimWidthHalf),
                        Random.Range(-ratioSceneHeightSize * dimHeightHalf,ratioSceneHeightSize * dimHeightHalf)
                        );
                    if(i == 0 && exactTarget)
                    {
                        spawnPoint = (Vector2)_TargetTransform.transform.position;
                    }
                    var rotation = bulletRotation;
                    if (rotation == Vector3.zero)
                    {
                        rotation = transform.rotation.eulerAngles;
                    }
                    
                    UbhBullet bullet = GetBullet(spawnPoint, Quaternion.Euler(rotation));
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

                    // _Angle = GetZangleFromTwoPosition(spawnPoint, _TargetTransform.position);
                    ShotBullet(bullet, _BulletSpeed, rotation.z);
                    if (bullet.TryGetComponent<IReceiveTarget>(out var receiveTarget))
                    {
                        receiveTarget.SetTarget(spawnPoint);
                    }
                    OnAttackAfterAim -= bullet.TryEnterAttack;
                    OnAttackAfterAim += bullet.TryEnterAttack;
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