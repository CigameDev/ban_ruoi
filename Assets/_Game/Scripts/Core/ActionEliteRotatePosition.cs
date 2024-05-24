using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;

namespace SpaceShip.Core
{
    public class ActionEliteRotatePosition : Action
    {
        public BossController bossController;
        public string tagetTagName = "Player";
        [Header("negative no rotate")]
        public float rotateDuration = 0.5f;
        private bool finishRotate;
        public Vector2 offsetScreen = Vector2.zero;


        public SharedVector2 targetPos;
        public float radiusPos;
        public bool disableReset;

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
                // aimPos = FindAimPos2(aimPos);
                aimPos = LogicUtils.FindRandomPosInsideCircleClampScreenSize(aimPos, radiusPos, offsetScreen);
            }

            targetPos.SetValue((Vector2)aimPos);

            if (rotateDuration < 0) //no rotate if rotateduration below 0
            {
                finishRotate = true;
                return;
            }

            // var angle = UbhUtil.GetAngleFromTwoPosition(bossController.transform, targetTransform, UbhUtil.AXIS.X_AND_Y);
            var angle = UbhUtil.GetAngleFromTwoPosition(bossController.transform.position, aimPos,
                UbhUtil.AXIS.X_AND_Y);
            // bossController.gameObject.transform.SetEulerAnglesZ(angle + 180);
            bossController.gameObject.transform.DORotate(new Vector3(0, 0, angle + 180), rotateDuration).OnComplete(
                () =>
                {
                    finishRotate = true;
                    if(!disableReset) bossController.ResetSkePosition();
                });
        }

        private Vector3 FindAimPos2(Vector3 playerPos)
        {
            var camSize = Camera.main.orthographicSize;
            var dimHeightHalf = camSize;
            var dimWidthHalf = Camera.main.aspect * dimHeightHalf;
            
            //clamp x by screen size
            var minX = Mathf.Max(-dimWidthHalf + offsetScreen.x, playerPos.x - radiusPos);
            var maxX = Mathf.Min(dimWidthHalf - offsetScreen.x, playerPos.x + radiusPos);
            var posX = minX + Random.Range(0f, 1f) * (maxX - minX);
            var r2 = Mathf.Pow(radiusPos, 2);
            //distance pos x to player center
            var pureX = Mathf.Abs(playerPos.x - posX);
            //calculate range y by radius
            var maxY = Mathf.Sqrt(r2 - Mathf.Pow(pureX, 2));
            var minY = -maxY;
            
            //clamp y by screen height
            minY = Mathf.Max(-dimHeightHalf + offsetScreen.y, playerPos.y + minY);
            maxY = Mathf.Min(dimHeightHalf - offsetScreen.y, playerPos.y + maxY);
            
            //random y 
            var posY = minY + Random.Range(0f, 1f) * (maxY - minY);
            // Debug.Log($"FindAimPos2 {r2}/{pureX}/{minY}/{maxY}/{posX}/{posY}");
            return new Vector2(posX, posY);
        }

        private Vector2 FindAimPos(Vector3 playerPos)
        {
            var camSize = Camera.main.orthographicSize;
            var dimHeightHalf = camSize;
            var dimWidthHalf = Camera.main.aspect * dimHeightHalf;
            var minX = Mathf.Max(-dimWidthHalf, playerPos.x - radiusPos);
            var maxX = Mathf.Min(dimWidthHalf, playerPos.x + radiusPos);
            var minY = Mathf.Max(-dimHeightHalf, playerPos.y - radiusPos);
            var maxY = Mathf.Min(dimHeightHalf, playerPos.y + radiusPos);
            // Debug.DrawLine(new Vector2(minX, minY), new Vector2(maxX, maxY), Color.cyan, 10f);

            var randomPoint = (Vector2)playerPos + (Random.insideUnitCircle * radiusPos);
            // Debug.DrawLine(targetTransform.position,randomPoint,Color.blue,1f);
            // Debug.Log($"test size {randomPoint}/{dimWidthHalf}/{Mathf.Clamp(-dimWidthHalf,dimWidthHalf,randomPoint.x)}/{dimHeightHalf}/{Mathf.Clamp(-dimHeightHalf,dimHeightHalf,randomPoint.y)}");
            return new Vector2(Mathf.Clamp(randomPoint.x, -dimWidthHalf, dimWidthHalf),
                Mathf.Clamp(randomPoint.y, -dimHeightHalf, dimHeightHalf));
        }

        // private IEnumerator StopRotate()
        // {
        //     yield return new WaitForSeconds(rotateDuration);
        //     finishRotate = true;
        //     bossController.ResetSkePosition();
        // }
    }
}