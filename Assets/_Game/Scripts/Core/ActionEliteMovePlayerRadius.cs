using System.Collections;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using DG.Tweening;
using UnityEngine;

namespace SpaceShip.Core
{
    public class ActionEliteMovePlayerRadius : Action
    {
        public BossController bossController;
        public float speedMove = 1f;
        public float speedTurn = 30f;

        private bool finishMove;
        private Vector2 targetPosition;

        public float intervalSearchTarget;
        public float timeMove = 10f;
        public float radius;
        public Vector2 offsetScreen;
        public SharedBool isFrozen;
        public SharedFloat moveSpeedMultiply = 1;
        private float _timeMoving = 0f;
        private IEnumerator _ieFindTarget;

        private EnemyController _enemyController;
        private float speedMoveFinal;
        public override void OnAwake()
        {
            if (bossController == null)
            {
                bossController = GetComponent<BossController>();
            }
        }

        public override void OnStart()
        {
            bossController.ChangeState(EnemyStates.Atk);
            _enemyController = bossController.GetComponent<EnemyController>();
            if (_enemyController != null)
            {
                _enemyController.OnBeforeChangedState += CheckForDisableState;
            }
            finishMove = false;
            _timeMoving = 0f;
            speedMoveFinal = speedMove * moveSpeedMultiply.Value;
            StartIeFindTarget();
        }

        private void CheckForDisableState(EnemyStates newState, EnemyState enemyState)
        {
            if (enemyState.IsDisableAction())
            {
                enemyState.RequestResumeOnExit();
            }
        }

        private void StartIeFindTarget()
        {
            StopIeFindTarget();
            _ieFindTarget = CalculateTargetPosition();
            StartCoroutine(_ieFindTarget);
        }

        private void StopIeFindTarget()
        {
            if (_ieFindTarget != null)
            {
                StopCoroutine(_ieFindTarget);
                _ieFindTarget = null;
            }
        }
        private IEnumerator CalculateTargetPosition()
        {
            targetPosition = FindTarget();
            if (intervalSearchTarget <= 0)
            {
                yield break;
            }

            while (true)
            {
                if (finishMove) break;
                yield return new WaitForSeconds(intervalSearchTarget);
                targetPosition = FindTarget();
                Debug.DrawLine(transform.position,targetPosition,Color.red,1f);
            }
        }

        public override void OnPause(bool paused)
        {
            base.OnPause(paused);
            // StopIeFindTarget();
            // finishMove = true;
            StartCoroutine(UnFrozen());
        }

        private void OnActionEnd()
        {
            if (_enemyController != null)
            {
                _enemyController.OnBeforeChangedState -= CheckForDisableState;
            }
        }


        private IEnumerator UnFrozen()
        {
            if (isFrozen == null) yield break;
            yield return new WaitUntil(() => { return !(bool)isFrozen.GetValue(); });
            
            // OnUpdate();
        }

        public override void OnReset()
        {
            finishMove = true;
        }

        private Vector2 FindTarget()
        {
            var targetPos = LogicUtils.FindRandomPosInsideCircleClampScreenSize(GameManager.Instance.transformPlayer.position,radius,offsetScreen);
            Debug.DrawLine(transform.position,targetPos,Color.red,1f);
            return targetPos;
        }

        public override TaskStatus OnUpdate()
        {
            _timeMoving += Time.deltaTime;
            if (timeMove > 0 && _timeMoving >= timeMove)
            {
                finishMove = true;
            }
            if (finishMove)
            {
                StopIeFindTarget();
                return TaskStatus.Success;
            }

            if ((bool)isFrozen.GetValue())
            {
                return TaskStatus.Running;
            }

            MoveToTarget();
            return TaskStatus.Running;
        }

        public override void OnFixedUpdate()
        {
        }

        private void MoveToTarget()
        {
            // bossController.transform.position = Vector2.MoveTowards(bossController.transform.position, targetPosition,
            //     speedMove * Time.deltaTime);
            float angel = Vector2.SignedAngle(Vector2.up, targetPosition - (Vector2)transform.position);
            bossController.transform.localRotation = Quaternion.RotateTowards(bossController.transform.localRotation,
                Quaternion.Euler(0f, 0f, 180 + angel),
                speedTurn * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime);
            
            bossController.transform.position += -bossController.transform.up.normalized * speedMoveFinal * 
                                                 UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
            // bossController.transform.SetEulerAnglesZ(180 + angel);

            // if (bossController.transform.position == (Vector3)targetPosition)
            // {
            //     targetPosition = FindTarget();
            // }
        }
    }
}