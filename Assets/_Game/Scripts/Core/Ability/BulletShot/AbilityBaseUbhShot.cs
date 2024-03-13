using System.Collections;
using MEC;
using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
    public abstract class AbilityBaseUbhShot : UbhBaseShot, ILinearConfig
    {
        public UnityEvent OnShotBullet;
        [SerializeReference] public IShotBulletCtrl shotBulletCtrl;
        [Range(0f, 360f)] public float _Angle = 180f;
        public float _BetweenDelay = 0.1f;
        public float delayFinishShot = 0f;
        public UnityAction<int> OnBeforeShotBullet;

        [SerializeReference]
        public IBulletBehavior bulletBehavior;
        public IShotBulletCtrl ShotBulletCtrl
        {
            set
            {
                shotBulletCtrl = value;
                shotBulletCtrl?.OnShotEnable(this);
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            shotBulletCtrl?.OnShotEnable(this);
        }

        protected override void OnDisable()
        {
            shotBulletCtrl?.OnShotDisabled();
            base.OnDisable();
        }

        public override void Shot()
        {
            StartCoroutine(ShotCoroutine());
        }

        protected IEnumerator ShotCoroutine()
        {
            // if (_BulletNum <= 0 || _BulletSpeed <= 0f)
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
                shotBulletCtrl?.OnStartShot(this);
                for (int i = 0; i < _BulletNum; i++)
                {
                    if (0 < i && 0f < _BetweenDelay)
                    {
                        yield return StartCoroutine(UbhUtil.WaitForSeconds(_BetweenDelay));
                    }
                    OnBeforeShotBullet?.Invoke(i);
                    shotBulletCtrl?.OnBeforeSpawnBullet(i,this);
                    UbhBullet bullet = GetBullet(base.transform.position, base.transform.rotation);
                    if (bullet == null)
                    {
                        break;
                    }

                    if (bulletBehavior != null)
                    {
                        bullet.AddBulletBehavior(bulletBehavior.Clone());
                    }

                    if (shotBulletCtrl != null)
                    {
                        shotBulletCtrl.OnGetBulletDone(bullet,i);
                        // shotBulletCtrl.OnBulletSpawn(bullet,i);
                        if (shotBulletCtrl.IsCoroutineSpawn())
                        {
                            yield return shotBulletCtrl.OnBulletSpawn(bullet, i);
                        }
                        else
                        {
                            StartCoroutine(shotBulletCtrl.OnBulletSpawn(bullet, i));
                        }
                    }

                    if (shotBulletCtrl is IShotTimingCtrl stc)
                    {
                        stc.ShotBullet(i, bullet, _BulletSpeed, _Angle);
                    }
                    else
                    {
                        ShotBullet(bullet, _BulletSpeed, _Angle);
                    }
                    OnShotBullet?.Invoke();

                    AutoReleaseBulletGameObject(bullet.gameObject);
                }

                // Timing.CallDelayed(0f, Segment.LateUpdate, () =>
                // {
                //     Debug.Break();
                // });

                yield return new WaitForSeconds(delayFinishShot);
                shotBulletCtrl?.OnFinishShot();
                FinishedShot();
                TriggerCallback();
            }
        }

        public void UpdateBetweenDelay(float value)
        {
            _BetweenDelay = value;
        }

        public float GetBetweenDelay()
        {
            return _BetweenDelay;
        }
    }
}