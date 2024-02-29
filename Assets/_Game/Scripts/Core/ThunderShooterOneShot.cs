using System;
using System.Collections;
using System.Collections.Generic;
using MEC;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace SpaceShip.Core
{
	
	public class ThunderShooterOneShot : UbhBaseShot, ICustomFindTarget,ISupplyPosition
	{
		
        public float duration = 3f;

        public float _BetweenDelay = 0.1f;
        private float delayImpact = 1f;

        [FormerlySerializedAs("selectPosition")] [SerializeReference] public IFindTarget findTarget;
        private List<Transform> lstTarget = new();
        private List<GameObject> lstFx = new();

        private void OnEnable()
        {
            Timing.CallDelayed(0f, Segment.Update, () =>
            {
                Shot();
            });
        }

        public override void Shot()
        {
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


                    if (findTarget.GetTargetTransform(out var targetShot,transform, lstTarget))
                    {
                        var fx = prefabThunderFx.Spawn();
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
                        
                        UbhBullet bullet = GetBullet(base.transform.position, base.transform.rotation);
                        if (bullet == null)
                        {
                            // return;
                            break;
                        }
                        
                        
                        if (bullet.TryGetComponent<IReceiveTarget>(out var receiveTarget))
                        {
                            receiveTarget.SetTargetTransform(targetShot.GetComponent<EnemyController>());
                        }

                        ShotBullet(bullet, _BulletSpeed, 0);
                        bullet.SetDestroyDelay(timeDone);
                        
                        // AutoReleaseBulletGameObject(bullet.gameObject);
                    }
                    else
                    {
                        break;
                    }
                }


                lstFx.Clear();
                FinishedShot();


                if (bossAtkPartern != null && bossAtkPartern.offTime > 0)
                {
                    yield return new WaitForSeconds(bossAtkPartern.offTime);
                }

                TriggerCallback();
                yield return new WaitForSeconds(5f);
                gameObject.Recycle();
            }
        }

        public void UpdateSelectTargetPattern(IFindTarget findTarget)
        {
            this.findTarget = findTarget;
        }

        public IFindTarget GetCurrentSelectTargetPattern()
        {
            return findTarget;
        }

        public GameObject prefabThunderFx;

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