using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using MEC;
using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace SpaceShip.Core
{
    public class BulletMonoMoveDragonAttack : MonoBehaviour, IMonoHandleBulletMove
    {
        public float delayMoveTarget = 0f;
        [Header("Time Perform Single Attack")] public float attackRate = 0.5f;

        [Header("Distance Stop Before Reach Target")]
        public float offsetMoveToTarget = 0.5f;

        [Header("Minimum Distance start perform attack")]
        public float distanceToAttack = 1f;

        [Header("Random distance calculate point when perform attack")]
        public float radiusMin;

        public float radiusMax;
        [FoldoutGroup("Reference")] public Transform modelHolder;
        [FoldoutGroup("Reference")] public MMF_Player mmAttack;
        [FoldoutGroup("Reference")] public MMF_Player mmStartMove;
        [FoldoutGroup("Reference")] public GameObject damagePart;

        private float timeMoveToTarget = 1f;

        private Coroutine ieMove;
        private Coroutine ieAttack;
        private Sequence _sequenceMove;
        private bool _attacking;
        private bool _hasTargetAttacking;

        private BulletMoveMonoHandle _bulletMoveMonoHandle;
        public UbhBullet Bullet => _bulletMoveMonoHandle.bullet;
        public ISupplyPosition SupplyPosition => _bulletMoveMonoHandle.SupplyPosition;

        public Transform TransAttack => Bullet.transform;

        private float _bulletSpeed;
        [SerializeField]
        private float speedMul;

        private Coroutine _ieWait;

        private void OnEnable()
        {
            var cam = Camera.main;
            var height = cam.orthographicSize * 2f;
            var width = height * cam.aspect;

            _rect = new Rect(-width / 2f, -height / 2f, width, height);
        }

        private void OnDisable()
        {
            if (SupplyPosition is IChangeSupplyPosition changeSupplyPosition)
            {
                changeSupplyPosition.UnRegisterOnChangeSupply(OnChangeSupplyPosition);
            }

            if (_sequenceMove != null)
            {
                _sequenceMove.Kill();
            }

            StopAllCoroutines();
        }

        public bool OnStartMove(BulletMoveMonoHandle bulletMoveMonoHandle, float speed, float angle, float accelSpeed,
            float accelTurn,
            bool homing, Transform homingTarget, float homingAngleSpeed, bool wave, float waveSpeed,
            float waveRangeSize,
            bool pauseAndResume, float pauseTime, float resumeTime, UbhUtil.AXIS axisMove)
        {
            _bulletMoveMonoHandle = bulletMoveMonoHandle;
            _bulletSpeed = speed * speedMul;
            if (SupplyPosition is IChangeSupplyPosition changeSupplyPosition)
            {
                changeSupplyPosition.RegisterOnChangeSupply(OnChangeSupplyPosition);
            }

            if (delayMoveTarget > 0)
            {
                StartCoroutine(DelayMoveToTarget());
            }
            else
            {
                MoveToTarget();
            }

            return (delayMoveTarget > 0); //cancel default bullet move coroutine
            // return false; //cancel default bullet move coroutine
        }

        private IEnumerator DelayMoveToTarget()
        {
            yield return new WaitForSeconds(delayMoveTarget);
            _bulletMoveMonoHandle.CancelOriginBulletMove();
            MoveToTarget();
        }

        private void OnChangeSupplyPosition()
        {
            if (ieAttack != null)
            {
                StopCoroutine(ieAttack);
                ieAttack = null;
            }

            if (SupplyPosition.IsHasValidPosition())
            {
                MoveToTarget();
            }
            else if(_ieWait == null)
            {
                _ieWait = StartCoroutine(WaitForTarget());
            }
        }

        private void MoveToTarget()
        {
            if (!SupplyPosition.IsHasValidPosition() && _ieWait== null)
            {
                // Bullet.Recycle();
                _ieWait = StartCoroutine(WaitForTarget());
                return;
            }

            if (ieMove != null)
            {
                StopCoroutine(ieMove);
                ieMove = null;
            }

            if (ieAttack != null)
            {
                StopCoroutine(ieAttack);
                ieAttack = null;
            }
            if (_ieWait != null)
            {
                StopCoroutine(_ieWait);
                _ieWait = null;
            }

            ieMove = StartCoroutine(IEMove());
        }

        private IEnumerator WaitForTarget()
        {
            var step = Time.fixedDeltaTime;
            while (true)
            {
                yield return new WaitForSeconds(step);
                SupplyPosition.RefreshSupply();
                if (SupplyPosition.IsHasValidPosition())
                {
                    MoveToTarget();
                    _ieWait = null;
                    yield break;
                }
            }
        }

        private IArea _targetArea;

        private IEnumerator IEMove()
        {
            Bullet.transform.SetParent(null);
            _targetArea = null;
            if (_bulletSpeed <= 0)
            {
                Bullet.Recycle();
                yield break;
            }

            Vector3 prevTargetPoint = transform.position;

            while (!CheckInRangeAttack())
            {
                if (!SupplyPosition.IsHasValidPosition())
                {
                    // Bullet.Recycle();
                    _ieWait = StartCoroutine(WaitForTarget());
                    yield break;
                }

                var targetPoint = SupplyPosition.GetPosition();
                if (SupplyPosition is SupplyPositionTransform spt)
                {
                    var transTarget = spt.target;
                    _targetArea = transTarget.GetComponent<IArea>();
                    if (_targetArea != null && _targetArea.GetCollider() != null)
                    {
                        targetPoint = _targetArea.GetCollider().ClosestPoint(transform.position);
                    }
                }

                targetPoint =
                    targetPoint +
                    (transform.position - targetPoint).normalized * offsetMoveToTarget; //move to near target
                // Debug.DrawLine(transform.position, targetPoint, Color.red, 1f);
                if (IsValidPointToMove(targetPoint) &&
                    Vector2.Distance(prevTargetPoint, targetPoint) >= 0.5f 
                    // &&(!_sequenceMove?.IsActive() ?? true)
                    ) //optimize reduce change move too much
                {
                    // if (mmStartMove != null) mmStartMove.PlayFeedbacks();

                    // var dir = targetPoint - Bullet.transform.position;
                    // var angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                    // var rot = Quaternion.AngleAxis(angle, Vector3.forward);
                    var angleToTarget = Vector2.SignedAngle(Vector2.up,
                        targetPoint - Bullet.transform.position);
                    timeMoveToTarget = Vector2.Distance(targetPoint, transform.position) / _bulletSpeed;
                    if (_sequenceMove != null)
                    {
                        _sequenceMove.Kill();
                    }

                    TransAttack.DOKill();

                    _sequenceMove = DOTween.Sequence();
                    _sequenceMove
                        .AppendCallback(() =>
                        {
                            Bullet.transform.DOMove(targetPoint, timeMoveToTarget);
                            modelHolder.DOLocalMoveY((Random.Range(0, 2) == 0 ? 1 : -1) * Random.Range(0.3f, 0.5f),
                                    timeMoveToTarget / 2f)
                                .OnComplete(() => { modelHolder.DOLocalMoveY(0f, timeMoveToTarget / 2f); });
                            Bullet.transform.DORotate(new Vector3(0f, 0f, angleToTarget), timeMoveToTarget);
                        })
                        .AppendInterval(timeMoveToTarget).OnComplete(() =>
                        {
                            if (CheckInRangeAttack())
                            {
                                StartAttack();
                                StopCoroutine(ieMove);
                                ieMove = null;
                            }
                        });
                    prevTargetPoint = targetPoint;
                }

                yield return new WaitForSeconds(0.1f);
            }

            StartAttack();
        }

        private Rect _rect;

        private bool IsValidPointToMove(Vector3 targetPoint)
        {
            return _rect.Contains(targetPoint);
        }

        private void StartAttack()
        {
            if (SupplyPosition.IsHasValidPosition())
            {
                if (ieAttack != null) return;
                ieAttack = StartCoroutine(DoAttack());
            }
            else
            {
                StartCoroutine(WaitForTarget());
            }
        }

        private bool CheckInRangeAttack()
        {
            if (!SupplyPosition.IsHasValidPosition()) return false;
            var target = SupplyPosition.GetPosition();
            if (_targetArea != null && _targetArea.GetCollider() != null)
            {
                target = _targetArea.GetCollider().ClosestPoint(Bullet.transform.position);
            }

            if (Vector2.Distance(target, Bullet.transform.position) <= distanceToAttack)
            {
                return true;
            }

            return false;
        }

        private IEnumerator DoAttack()
        {
            _attacking = true;
            _hasTargetAttacking = true;
            while (true)
            {
                yield return AttackPerform();
                if (!CheckInRangeAttack())
                {
                    MoveToTarget();
                    ieAttack = null;
                    yield break;
                }
            }
        }

        private IEnumerator AttackPerform()
        {
            if (!SupplyPosition.IsHasValidPosition())
            {
                yield break;
            }

            var targetPos = (Vector2)SupplyPosition.GetPosition();
            var curPos = (Vector2)Bullet.transform.position;
            if (_targetArea != null && _targetArea.GetCollider() != null)
            {
                var closestPoint = _targetArea.GetCollider().ClosestPoint(curPos);
                var centerTarget = (Vector2)_targetArea.GetCenter();
                targetPos = centerTarget + (centerTarget - closestPoint);
                // Debug.DrawLine(closestPoint, targetPos, Color.cyan, 1f);
                // Debug.DrawLine(centerTarget, centerTarget + Vector2.up * 10f, Color.cyan, 1f);
            }

            var forwardPoint = targetPos +
                               (Vector2)(Quaternion.Euler(0, 0, Random.Range(-70f, 70f)) *
                                         (targetPos - curPos).normalized * Random.Range(radiusMin, radiusMax));
            // Debug.DrawLine(curPos, curPos + (targetPos - curPos).normalized * 3f,
            //     Color.red, 1f);
            // Debug.DrawLine(curPos, curPos + (forwardPoint - curPos).normalized * 3f,
            //     Color.green, 1f);

            attackRate = (forwardPoint - (Vector2)transform.position).magnitude / _bulletSpeed;

            var angleToTarget = Vector2.SignedAngle(Vector2.up,
                forwardPoint - curPos);
            TransAttack.DOMove(forwardPoint, attackRate).SetEase(Ease.InCubic);
            TransAttack.DORotate(new Vector3(0f, 0f, angleToTarget), attackRate);
            yield return new WaitForSeconds(attackRate / 2f);

            if (SupplyPosition.IsHasValidPosition())
            {
                damagePart.transform.position = SupplyPosition.GetPosition();
                if (_targetArea != null)
                {
                    damagePart.transform.position = _targetArea.GetCenter();
                }

                damagePart.SetActive(true);
                if (mmAttack != null)
                {
                    mmAttack.PlayFeedbacks();
                }

                // Timing.CallDelayed(0f, Segment.LateUpdate, () =>
                // {
                //     Debug.Break();
                // });

                yield return new WaitForFixedUpdate();
                damagePart.SetActive(false);
                yield return new WaitForSeconds(attackRate / 2f);
            }
        }
    }
}