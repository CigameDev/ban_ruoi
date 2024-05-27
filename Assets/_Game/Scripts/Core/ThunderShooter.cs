using System.Collections;
using System.Collections.Generic;
using MEC;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UIElements;

namespace SpaceShip.Core
{
    public class ThunderShooter : UbhBaseShot, ICustomFindTarget, ISupplyPosition,MMEventListener<CanMarkTargetEvent>
    {
        public float duration = 3f;

        public float _BetweenDelay = 0.1f;
        public float delayImpact = 0.1f;
        private List<Transform> lstTarget = new();
        private List<GameObject> lstFx = new();

        public bool refreshOnTargetDeath;
        public List<ThunderFxCtrl> thunderFxCtrls = new();
        public List<UbhBullet> bullets = new();
        private bool _waitNewTarget;

        protected override void OnEnable()
        {
            MMEventManager.AddListener(this);
            base.OnEnable();
        }

        protected override void OnDisable()
        {
            MMEventManager.RemoveListener(this);
            base.OnDisable();
            StopAllCoroutines();
        }

        public override void Shot()
        {
            StartCoroutine(ShotCoroutine());
        }

        public override void StopShot()
        {
            ClearAll();
            base.StopShot();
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
                thunderFxCtrls.Clear();
                bullets.Clear();

                for (int i = 0; i < _BulletNum; i++)
                {
                    if (0 < i && 0f < _BetweenDelay)
                    {
                        timeDone -= _BetweenDelay;
                        yield return StartCoroutine(UbhUtil.WaitForSeconds(_BetweenDelay));
                    }

                    ShotThunderBranch();
                    /*if (findTargetShot.GetTargetTransform(out var targetShot, transform, lstTarget))
                    {
                        MarkTransformAsTarget(targetShot);
                        // var enemyCtrl = targetShot.GetComponent<EnemyController>();
                        // if (enemyCtrl is IMarkTarget markTarget)
                        // {
                        //     markTarget.MarkTarget(0, this);
                        // }

                        var fx = i == 0
                            ? prefabThunderFx.Spawn()
                            : (prefabThunderFx2 != null ? prefabThunderFx2.Spawn() : prefabThunderFx.Spawn());
                        var ctrl = fx.GetComponent<ThunderFxCtrl>();
                        thunderFxCtrls.Add(ctrl);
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

                        var bulletDone = timeDone;
                        StartCoroutine(SpawnBulletForImpact(targetShot, bulletDone));


                        // AutoReleaseBulletGameObject(bullet.gameObject);
                    }
                    else
                    {
                        CheckCanWaitNewTarget();
                        // yield return new WaitForSeconds(timeDone);
                        break;
                    }*/
                }

                yield return new WaitForSeconds(timeDone);
                ClearAll();
                FinishedShot();


                if (bossAtkPartern != null && bossAtkPartern.offTime > 0)
                {
                    yield return new WaitForSeconds(bossAtkPartern.offTime);
                }

                TriggerCallback();
            }
        }

        private void ClearAll()
        {
            if (_ieWaitTarget != null)
            {
                StopCoroutine(_ieWaitTarget);
                _ieWaitTarget = null;
            }

            ReCalculateTarget(0,-1, false);
            lstTarget.Clear();
            thunderFxCtrls.Clear();
            bullets.Clear();
        }

        private bool ShotThunderBranch()
        {
            var i = lstTarget.Count;
            if (findTargetShot.GetTargetTransform(out var targetShot, transform, lstTarget))
            {
                MarkTransformAsTarget(targetShot);

                var fxPrefab = (i == 0
                    ? prefabThunderFx
                    : (prefabThunderFx2 != null ? prefabThunderFx2 : prefabThunderFx));
                ObjectPool.PoolObjectIfNotInPool(fxPrefab);
                var fx = fxPrefab.Spawn();
                var ctrl = fx.GetComponent<ThunderFxCtrl>();
                thunderFxCtrls.Add(ctrl);
                // fx.transform.SetParent(transform);
                // fx.transform.localPosition = Vector3.zero;
                // fx.transform.localRotation = Quaternion.identity;
                var startPoint = (ISupplyPosition)(lstTarget.Count == 0 ? this : lstTarget[^1].GetComponent<EnemyController>());
                if (i > 0)
                {
                    startPoint = thunderFxCtrls[i - 1].EndPoint;
                }
                ctrl.Show(
                    startPoint,
                    new SupplyPositionTransform()
                    {
                        target = targetShot
                    }
                    // targetShot.GetComponent<EnemyController>()
                );
                lstFx.Add(fx);
                lstTarget.Add(targetShot);
                bullets.Add(SpawnBulletForImpact(ctrl.EndPoint,targetShot.GetComponent<IBulletTarget>()));

                // AutoReleaseBulletGameObject(bullet.gameObject);
                return true;
            }
            else
            {
                CheckCanWaitNewTarget();
            }

            return false;
        }

        private void MarkTransformAsTarget(Transform targetShot)
        {
            var enemyCtrl = targetShot.GetComponent<EnemyController>();
            if (enemyCtrl is IMarkTarget markTarget)
            {
                markTarget.MarkTarget(0, this);
            }

            enemyCtrl.RegisterOnEndLife(OnTargetEndLife);
        }

        private UbhBullet SpawnBulletForImpact(ISupplyPosition targetShot, IBulletTarget lockTarget)
        {
            // yield return new WaitForSeconds(delayImpact);
            UbhBullet bullet = GetBullet(base.transform.position, base.transform.rotation);
            if (bullet == null)
            {
                // yield break;
                return null;
                // break;
            }

            bullet.SetLockTarget(lockTarget);
            ShotBullet(bullet, _BulletSpeed, 0);
            if (bullet.TryGetComponent<IReceiveTarget>(out var receiveTarget))
            {
                receiveTarget.SetTargetTransform(targetShot);
            }

            return bullet;

            // bullet.SetDestroyDelay(bulletDone);
        }

        private void OnTargetEndLife(GameObject target)
        {
            var index = lstTarget.IndexOf(target.transform);
            ReCalculateTarget(index, -1,true);
            // ReCalculateAtIndex(index);
        }

        private void ReCalculateAtIndex(int index, bool continueAttack = true)
        {
            if (lstTarget.Count <= index || index < 0) return;
            var target = lstTarget[index];
            if (target!=null && target.TryGetComponent<EnemyController>(out var enemyCtrl))
            {
                enemyCtrl.UnMarkTarget(this);
                enemyCtrl.UnRegisterOnEndLife(OnTargetEndLife);
                bullets[index].Recycle();
                lstTarget.RemoveAt(index);

                var thunderCtrl = thunderFxCtrls[index];
                //Debug.Log("Thunder Target endlife");

                var startPoint = index == 0
                    ? (ISupplyPosition)this
                    : thunderFxCtrls[index - 1].EndPoint;
                var debugStart = startPoint.GetPosition();
                var debugEnd = debugStart;
                if (continueAttack && findTargetShot.GetTargetTransform(out var targetShot, transform, lstTarget))
                {
                    //Debug.Log("Thunder Target new target");
                    MarkTransformAsTarget(targetShot);
                    //can find new target
                    //update fx
                    lstTarget.Insert(index, targetShot);
                    
                    thunderCtrl.Show(startPoint,new SupplyPositionTransform()
                    {
                        target = targetShot
                    });
                    bullets[index] = SpawnBulletForImpact(thunderCtrl.EndPoint,targetShot.GetComponent<IBulletTarget>());
                    // if (bullets[index].TryGetComponent<IReceiveTarget>(out var receiveTarget))
                    // {
                    //     receiveTarget.SetTargetTransform(targetShot.GetComponent<EnemyController>());
                    // }
                    debugEnd = thunderCtrl.EndPoint.GetPosition();

                    //update next segment thunder start point
                    if (index < (lstTarget.Count - 1))
                    {
                        var nextThunderCtrl = thunderFxCtrls[index + 1];
                        // nextThunderCtrl.Show(targetShot.GetComponent<EnemyController>(), nextThunderCtrl.EndPoint);
                        nextThunderCtrl.Show(thunderCtrl.EndPoint, nextThunderCtrl.EndPoint);
                    }
                    Debug.DrawLine(debugStart,debugStart + (Vector3)Vector2.up *3f,Color.red,1f);
                    Debug.DrawLine(debugEnd,debugEnd + (Vector3)Vector2.up *3f,Color.red,1f);
                }
                else
                {
                    //Debug.Log("Thunder Target no new target");
                    thunderFxCtrls[index].Recycle();
                    bullets.RemoveAt(index);

                    thunderFxCtrls.RemoveAt(index);

                    if (index < lstTarget.Count)
                    {
                        thunderCtrl = thunderFxCtrls[index];
                        // var startPoint = index == 0
                        //     ? (ISupplyPosition)this
                        //     : lstTarget[index - 1].GetComponent<EnemyController>();
                        thunderCtrl.Show(startPoint, thunderCtrl.EndPoint);
                    }

                    if (continueAttack)
                        CheckCanWaitNewTarget();
                }
            }
        }

        private void ReCalculateTarget(int indexFrom, int count,bool continueAttack)
        {
            var total = count < 0 ? lstTarget.Count : Mathf.Min(indexFrom + count, lstTarget.Count);
            if (continueAttack)
            {
                for (int i = indexFrom; i < total; i++)
                {
                    ReCalculateAtIndex(i,continueAttack);
                }
            }
            else
            {
                for (int i = total - 1; i >= indexFrom; i--)
                {
                    ReCalculateAtIndex(i,continueAttack);
                }
            }
        }


        private Coroutine _ieWaitTarget;

        private void CheckCanWaitNewTarget()
        {
            if(!_Shooting || !gameObject.activeInHierarchy) return;
            _waitNewTarget = lstTarget.Count < _BulletNum;
            if (_waitNewTarget)
            {
                if (_ieWaitTarget == null)
                {
                    _ieWaitTarget = StartCoroutine(WaitForTarget());
                }
            }
        }

        private IEnumerator WaitForTarget()
        {
            var count = GenEnemy.Instance.GetListEnemies().Count;
            yield return new WaitUntil(() => GenEnemy.Instance.GetListEnemies().Count > count);
            _ieWaitTarget = null;
            if (ShotThunderBranch())
            {
                CheckCanWaitNewTarget();
            }
        }
        
        
        public void OnMMEvent(CanMarkTargetEvent eventType)
        {
            if (_ieWaitTarget != null)
            {
                StopCoroutine(_ieWaitTarget);
                _ieWaitTarget = null;
                if (ShotThunderBranch())
                {
                    CheckCanWaitNewTarget();
                }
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