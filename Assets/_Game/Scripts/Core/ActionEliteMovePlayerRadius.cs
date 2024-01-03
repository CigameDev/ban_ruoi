using System.Collections;
using System.Collections.Generic;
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
                yield return new WaitForSeconds(intervalSearchTarget);
                targetPosition = FindTarget();
            }
        }

        private Vector2 FindTarget()
        {
            var targetPos = LogicUtils.FindRandomPosInsideCircleClampScreenSize(GameManager.Instance.transformPlayer.position,radius,offsetScreen);
            Debug.DrawLine(transform.position,targetPos,Color.red,1f);
            return targetPos;
        }

        public override TaskStatus OnUpdate()
        {
            if (finishMove)
            {
                return TaskStatus.Success;
            }

            MoveToTarget();
            return TaskStatus.Running;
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