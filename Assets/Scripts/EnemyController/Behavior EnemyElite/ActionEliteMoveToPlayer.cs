using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionEliteMoveToPlayer : Action
{
    public BossController bossController;
    public float speedMove = 15f;
    public float minDistanceMove = 4f;

    private bool finishMove;
    private Vector2 targetPosition;
    private float screenPosXMax;
    private float screenPosYMax;
    public SharedVector2 targetPlayer;
    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
        screenPosXMax = GameManager.Instance.screenPosXMax;
        screenPosYMax = GameManager.Instance.screenPosYMax;
    }

    public override void OnStart()
    {
        bossController.ChangeState(EnemyStates.Atk);
        targetPosition = (Vector2)targetPlayer.GetValue();
        float distance = Vector2.Distance(targetPosition, bossController.transform.position);
        if(distance <minDistanceMove)
        {
            targetPosition = Vector2.LerpUnclamped(bossController.transform.position, targetPosition, minDistanceMove/distance);
        }
        if (targetPosition.x >screenPosXMax )
        {
            Vector2 newTarget = Vector2.zero;
            float k = (targetPosition.x - bossController.transform.position.x) / (screenPosXMax - bossController.transform.position.x);
            newTarget.y = (targetPosition.y - bossController.transform.position.y)/k +bossController.transform.position.y;
            newTarget.x = screenPosXMax;

            targetPosition = newTarget;

        }
        else if(targetPosition.x < -screenPosXMax)
        {
            Vector2 newTarget = Vector2.zero;
            float k = (targetPosition.x - bossController.transform.position.x) / (-screenPosXMax - bossController.transform.position.x);
            newTarget.y = (targetPosition.y - bossController.transform.position.y) / k + bossController.transform.position.y;
            newTarget.x = -screenPosXMax;

            targetPosition = newTarget;

        }
        else if (targetPosition.y > screenPosYMax )
        {
            Vector2 newTarget = Vector2.zero;
            float k = (targetPosition.y - bossController.transform.position.y) / (screenPosYMax - bossController.transform.position.y);
            newTarget.x = (targetPosition.x - bossController.transform.position.x) / k + bossController.transform.position.x;
            newTarget.y = screenPosYMax;

            targetPosition = newTarget;

        }
        else if(targetPosition.y < -screenPosYMax)
        {
            Vector2 newTarget = Vector2.zero;
            float k = (targetPosition.y - bossController.transform.position.y) / (-screenPosYMax - bossController.transform.position.y);
            newTarget.x = (targetPosition.x - bossController.transform.position.x) / k + bossController.transform.position.x;
            newTarget.y = -screenPosYMax;

            targetPosition = newTarget;

        }
        finishMove = false;
    }

    public override TaskStatus OnUpdate()
    {
        TriggerFinishMove();
        if (finishMove)
        {
            return TaskStatus.Success;
        }
        MoveToPlayer();
        return TaskStatus.Running;
    }

    private void TriggerFinishMove()
    {
        if(Vector2.Distance(bossController.transform.position, targetPosition) < 0.1f)
        {
            //bossController.transform.position = targetPosition;
            finishMove = true;
        }    
    }

    private void MoveToPlayer()
    {
        if (float.IsNaN(targetPosition.x)) targetPosition = Vector3.zero;
        bossController.transform.position = Vector2.MoveTowards(bossController.transform.position, targetPosition, speedMove * Time.deltaTime);
    }
}
