using System.Collections;
using System.Collections.Generic;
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
        public float _BetweenDelay = 0.1f;
        public float delayFinishShot = 0f;
        public UnityAction<int> OnBeforeShotBullet;
        [SerializeReference] public IBulletMoveCtrl bulletMoveCtrl;

        [SerializeReference] public IBulletBehavior bulletBehavior;
        [SerializeReference] public List<IBulletBehavior> lstBulletBehavior = new();
        public MMF_Player fbShotBullet;

        public IShotBulletCtrl ShotBulletCtrl
        {
            set
            {
                if (shotBulletCtrl != value)
                {
                    shotBulletCtrl?.OnShotDisabled();
                    shotBulletCtrl = value;
                    shotBulletCtrl?.OnShotEnable(this);
                }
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
                    shotBulletCtrl?.OnBeforeSpawnBullet(i, this);
                    UbhBullet bullet = null;
                    if (shotBulletCtrl is ICtrlBulletSpawnPos ctrlBulletSpawnPos)
                    {
                        bullet = ctrlBulletSpawnPos.GetBullet(i,
                            () => { return GetBullet(base.transform.position, base.transform.rotation); });
                    }
                    else
                    {
                        bullet = GetBullet(base.transform.position, base.transform.rotation);
                    }

                    if (bullet == null)
                    {
                        break;
                    }

                    if (bulletBehavior != null)
                    {
                        bullet.AddBulletBehavior(bulletBehavior.Clone());
                    }

                    if (lstBulletBehavior != null && lstBulletBehavior.Count > 0)
                    {
                        foreach (var b in lstBulletBehavior)
                        {
                            bullet.AddBulletBehavior(b.Clone());
                        }
                    }

                    if (shotBulletCtrl != null)
                    {
                        shotBulletCtrl.OnGetBulletDone(bullet, i);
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


                    if (bulletMoveCtrl != null)
                    {
                        bullet.ChangeBulletMoveCtrl(bulletMoveCtrl.Clone());
                    }

                    if (shotBulletCtrl is IShotTimingCtrl stc)
                    {
                        stc.ShotBullet(i, bullet, _BulletSpeed, Vector2.SignedAngle(bullet.transform.up, transform.up));
                    }
                    else
                    {
                        ShotBullet(bullet, _BulletSpeed, Vector2.SignedAngle(bullet.transform.up, transform.up));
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

        public override void ShotBullet(UbhBullet bullet, float speed, float angle, bool homing = false,
            Transform homingTarget = null,
            float homingAngleSpeed = 0, bool wave = false, float waveSpeed = 0, float waveRangeSize = 0)
        {
            angle = Vector2.SignedAngle(bullet.transform.up, transform.up); //update angle 

            if (fbShotBullet != null)
            {
                fbShotBullet.PlayFeedbacks(bullet.transform.position);
            }

            base.ShotBullet(bullet, speed, angle, homing, homingTarget, homingAngleSpeed, wave, waveSpeed,
                waveRangeSize);
        }

        public override void StopShot()
        {
            shotBulletCtrl?.OnStopShot();
            base.StopShot();
        }

        public void UpdateBetweenDelay(float value)
        {
            _BetweenDelay = value;
        }

        public float GetBetweenDelay()
        {
            return _BetweenDelay;
        }

        public void ChangeBulletMoveCtrl(IBulletMoveCtrl newBulletMoveCtrl)
        {
            bulletMoveCtrl = newBulletMoveCtrl;
        }
    }
}