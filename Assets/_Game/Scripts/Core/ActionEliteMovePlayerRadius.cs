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
            StartCoroutine(CalculateTargetPosition());
            finishMove = false;
            Debug.Log("EL 006 OnStart");
            if (timeMove > 0)
            {
                var sequence = DOTween.Sequence();
                sequence.AppendInterval(timeMove).AppendCallback(() => { finishMove = true; });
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
            }
        }

        public override void OnPause(bool paused)
        {
            base.OnPause(paused);
            StopCoroutine(CalculateTargetPosition());
            Debug.Log("EL 006 OnPause");
            finishMove = true;
            StartCoroutine(UnFrozen());
        }

        private IEnumerator UnFrozen()
        {
            if (isFrozen == null) yield break;
            yield return new WaitUntil(() => { return !(bool)isFrozen.GetValue(); });
            
            OnUpdate();
        }

        public override void OnReset()
        {
            Debug.Log("EL 006 OnReset");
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
            Debug.Log("EL 006 OnUpdate");
            if (finishMove)
            {
                Debug.Log("EL 006 finishMove");
                return TaskStatus.Success;
            }

            if ((bool)isFrozen.GetValue())
            {
                Debug.Log("EL 006 Frozen");
                return TaskStatus.Success;
            }

            MoveToTarget();
            return TaskStatus.Running;
        }

        public override void OnFixedUpdate()
        {
            Debug.Log("EL 006 OnFixedUpdate");
        }

        private void MoveToTarget()
        {
            // bossController.transform.position = Vector2.MoveTowards(bossController.transform.position, targetPosition,
            //     speedMove * Time.deltaTime);
            float angel = Vector2.SignedAngle(Vector2.up, targetPosition - (Vector2)transform.position);
            bossController.transform.localRotation = Quaternion.RotateTowards(bossController.transform.localRotation,
                Quaternion.Euler(0f, 0f, 180 + angel),
                speedTurn * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime);

            bossController.transform.position += -bossController.transform.up.normalized * speedMove *
                                                 UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
            // bossController.transform.SetEulerAnglesZ(180 + angel);

            // if (bossController.transform.position == (Vector3)targetPosition)
            // {
            //     targetPosition = FindTarget();
            // }
        }
    }
}