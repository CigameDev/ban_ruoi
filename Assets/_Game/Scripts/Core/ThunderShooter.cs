using System.Collections;
using System.Collections.Generic;
using MEC;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace SpaceShip.Core
{
    public class ThunderShooter : UbhBaseShot, ICustomFindTarget, ISupplyPosition
    {
        public float duration = 3f;

        public float _BetweenDelay = 0.1f;
        public float delayImpact = 0.1f;
        private List<Transform> lstTarget = new();
        private List<GameObject> lstFx = new();

        protected override void OnDisable()
        {
            base.OnDisable();
            StopAllCoroutines();
        }

        public override void Shot()
        {
            //Debug.Log("Thunder Shot");
            StartCoroutine(ShotCoroutine());
        }

        private IEnumerator ShotCoroutine()
        {
            if (_BulletNum <= 0)
            {
                UnityEngine.Debug.LogWarning("Cannot shot because BulletNum is not set.");
            }
            else
            {
                if (_Shooting)
                {
                    yield break;
                }

                lstTarget.Clear();
                _Shooting = true;
                float timeDone = duration;

                for (int i = 0; i < _BulletNum; i++)
                {
                    if (0 < i && 0f < _BetweenDelay)
                    {
                        timeDone -= _BetweenDelay;
                        yield return StartCoroutine(UbhUtil.WaitForSeconds(_BetweenDelay));
                    }

                    if (findTargetShot.GetTargetTransform(out var targetShot, transform, lstTarget))
                    {
                        var enemyCtrl = targetShot.GetComponent<EnemyController>();
                        if (enemyCtrl is IMarkTarget markTarget)
                        {
                            markTarget.MarkTarget(0, this);
                        }

                        var fx = i == 0 ? prefabThunderFx.Spawn() : (prefabThunderFx2 !=null ? prefabThunderFx2.Spawn() : prefabThunderFx.Spawn());
                        var ctrl = fx.GetComponent<ThunderFxCtrl>();
                        // fx.transform.SetParent(transform);
                        // fx.transform.localPosition = Vector3.zero;
                        // fx.transform.localRotation = Quaternion.identity;
                        ctrl.Show(
                            lstTarget.Count == 0 ? this : lstTarget[^1].GetComponent<EnemyController>(),
                            targetShot.GetComponent<EnemyController>()
                        );
                        ctrl.SetDuration(timeDone);
                        lstFx.Add(fx);
                        lstTarget.Add(targetShot);
                        enemyCtrl.RegisterOnEndLife(OnTargetEndLife);

                        var bulletDone = timeDone;
                        StartCoroutine(SpawnBulletForImpact(targetShot,bulletDone));
                        

                        // AutoReleaseBulletGameObject(bullet.gameObject);
                    }
                    else
                    {
                        // yield return new WaitForSeconds(timeDone);
                        break;
                    }
                }

                yield return new WaitForSeconds(timeDone);
                foreach (var target in lstTarget)
                {
                    if (target.TryGetComponent<EnemyController>(out var enemyCtrl))
                    {
                        enemyCtrl.UnMarkTarget(this);
                        enemyCtrl.UnRegisterOnEndLife(OnTargetEndLife);
                    }
                }

                lstFx.Clear();
                FinishedShot();


                if (bossAtkPartern != null && bossAtkPartern.offTime > 0)
                {
                    yield return new WaitForSeconds(bossAtkPartern.offTime);
                }

                TriggerCallback();
            }
        }

        private IEnumerator SpawnBulletForImpact(Transform targetShot,float bulletDone)
        {
            yield return new WaitForSeconds(delayImpact);
            UbhBullet bullet = GetBullet(base.transform.position, base.transform.rotation);
            if (bullet == null)
            {
                yield break;
                // break;
            }

                        
            ShotBullet(bullet, _BulletSpeed, 0);
            if (bullet.TryGetComponent<IReceiveTarget>(out var receiveTarget))
            {
                receiveTarget.SetTargetTransform(targetShot.GetComponent<EnemyController>());
            }

            bullet.SetDestroyDelay(bulletDone);
        }
        private void OnTargetEndLife(GameObject target)
        {
            if (target.TryGetComponent<EnemyController>(out var enemyCtrl))
            {
                lstTarget.Remove(target.transform);
                enemyCtrl.UnMarkTarget(this);
                enemyCtrl.UnRegisterOnEndLife(OnTargetEndLife);
            }
        }

        public void UpdateSelectTargetPattern(IFindTarget findTarget)
        {
            this.findTargetShot = findTarget;
        }

        public IFindTarget GetCurrentSelectTargetPattern()
        {
            return findTargetShot;
        }

        public GameObject prefabThunderFx;
        public GameObject prefabThunderFx2;

        private void EmitParticles(Vector3 position)
        {
            var emitParams = new ParticleSystem.EmitParams { position = position };
            particle.Emit(emitParams, 1);
        }

        public ParticleSystem particle;

        public Vector3 GetPosition()
        {
            return transform.position;
        }

        public bool IsHasValidPosition()
        {
            return true;
        }

        public void RegisterOnStopSupply(UnityAction onStopSupply)
        {
        }

        public void UnRegisterOnStopSupply(UnityAction onStopSupply)
        {
        }

        public bool RefreshSupply()
        {
            return false;
        }
    }
}