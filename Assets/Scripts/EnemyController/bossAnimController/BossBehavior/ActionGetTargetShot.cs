using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;

public class ActionGetTargetEdge : Action
{
    public BossController bossController;
    public string tagetTagName = "Player";
    private bool finishRotate;
    public Vector2 offsetScreen = Vector2.zero;


    public SharedVector2 targetPos;
    public float radiusPos;
    private int shotCount = 0;

    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }

    public override void OnStart()
    {
        finishRotate = false;
        Rotate();
        // StartCoroutine(StopRotate());
    }

    public override TaskStatus OnUpdate()
    {
        if (finishRotate)
        {
            return TaskStatus.Success;
        }

        return TaskStatus.Running;
    }

    private void Rotate()
    {
        var targetTransform = UbhUtil.GetTransformFromTagName(tagetTagName);
        if (targetTransform == null)
        {
            finishRotate = true;
            return;
        }
        var aimPos = targetTransform.position;
        if (radiusPos > 0)
        {
            aimPos = FindEdgePos(aimPos);
            //aimPos = LogicUtils.FindRandomPosInsideCircleClampScreenSize(aimPos, radiusPos, offsetScreen);
        }

        targetPos.SetValue((Vector2)aimPos);
        shotCount++;
        finishRotate = true;
        return;
    }

    private Vector2 FindEdgePos(Vector3 playerPos)
    {
        var camSize = Camera.main.orthographicSize;
        var dimHeightHalf = camSize;
        var dimWidthHalf = Camera.main.aspect * dimHeightHalf;
        var minX = -dimWidthHalf + offsetScreen.x;
        var maxX = dimWidthHalf - offsetScreen.x;
        var minY = Mathf.Max(-dimHeightHalf, playerPos.y - radiusPos);
        var maxY = Mathf.Min(dimHeightHalf, playerPos.y + radiusPos);
        // Debug.DrawLine(new Vector2(minX, minY), new Vector2(maxX, maxY), Color.cyan, 10f);
        var posX = minX;
        if (shotCount%2 == 1)
        {
            posX = maxX;
        }
        var randomPoint = (Vector2)playerPos + (Random.insideUnitCircle * radiusPos);
        // Debug.DrawLine(targetTransform.position,randomPoint,Color.blue,1f);
        // Debug.Log($"test size {randomPoint}/{dimWidthHalf}/{Mathf.Clamp(-dimWidthHalf,dimWidthHalf,randomPoint.x)}/{dimHeightHalf}/{Mathf.Clamp(-dimHeightHalf,dimHeightHalf,randomPoint.y)}");
        return new Vector2(posX,
            Mathf.Clamp(randomPoint.y, -dimHeightHalf + offsetScreen.y, dimHeightHalf - offsetScreen.y));
    }

    // private IEnumerator StopRotate()
    // {
    //     yield return new WaitForSeconds(rotateDuration);
    //     finishRotate = true;
    //     bossController.ResetSkePosition();
    // }
}
