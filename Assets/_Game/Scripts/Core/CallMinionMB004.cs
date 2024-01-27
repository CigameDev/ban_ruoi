using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using SpaceShip.SO_Data;
using UnityEngine;

namespace SpaceShip.Core
{
    public class CallMinionMB004 : UbhBaseShot
    {
        [InlineEditor] public CallMinionConfig callMinionConfig;
        [Range(0f, 360f)] public float _Angle = 180f;

        public float _BetweenDelay = 0.1f;

        public bool _SetTargetFromTag = true;

        public string _TargetTagName = "Player";

        public Transform _TargetTransform;

        public bool _Aiming;

        private int _currentWave = 0;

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
            if (_Aiming)
            {
                StartCoroutine(AimingCoroutine());
            }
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
                _Angle = GetZangleFromTwoPosition(spawnPoint, _TargetTransform.position);
            }
        }

        private IEnumerator AimingCoroutine()
        {
            while (_Aiming && _Shooting)
            {
                AimTarget();
                yield return 0;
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
                    var delay = callMinionConfig.GetDelayBetween();
                    if (0 < i && 0f < delay)
                    {
                        yield return StartCoroutine(UbhUtil.WaitForSeconds(delay));
                    }

                    Debug.Log($"Spawn Wave {i}");


                    var camSize = Camera.main.orthographicSize;
                    var dimHeightHalf = camSize;
                    var dimWidthHalf = Camera.main.aspect * dimHeightHalf;

                    var cellSize = dimWidthHalf * 2 / callMinionConfig.totalColumn;
                    var wave = callMinionConfig.GetWavePath(i);
                    _currentWave++;
                    if (_currentWave >= callMinionConfig.totalWave)
                    {
                        _currentWave = 0;
                    }

                    var dataWave = wave.Split(",");
                    for (int j = 0; j < dataWave.Length; j++)
                    {
                        if (dataWave[j] == "1")
                        {
                            var spawnPoint = new Vector3( -dimWidthHalf + j * cellSize + cellSize / 2f, dimHeightHalf + 1.5f, 0);
                            UbhBullet bullet = GetBullet(spawnPoint, Quaternion.identity);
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
                            // ShotBullet(bullet, _BulletSpeed, 0);
                            bullet.transform.position = spawnPoint;
                            AutoReleaseBulletGameObject(bullet.gameObject);
                        }
                    }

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