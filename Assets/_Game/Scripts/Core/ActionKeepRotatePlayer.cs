using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using MoreMountains.Tools;
using UnityEngine;

namespace SpaceShip.Core
{
    public class ActionKeepRotatePlayer : Action
    {
        public BossController bossController;
        public string tagetTagName = "Player";
        public float rotateSpeed = 30;
        public SharedBool keepRotatePlayer;
        private Transform targetTransform;

        public override void OnAwake()
        {
            if (bossController == null)
            {
                bossController = GetComponent<BossController>();
            }
        }

        public override void OnStart()
        {
            keepRotatePlayer.Value = true;
            targetTransform = UbhUtil.GetTransformFromTagName(tagetTagName);
        }

        public override TaskStatus OnUpdate()
        {
            if (targetTransform == null)
            {
                return TaskStatus.Success;
            }

            Rotate();
            return TaskStatus.Running;
        }

        private void Rotate()
        {
            if (!keepRotatePlayer.Value) return;
            var angle = UbhUtil.GetAngleFromTwoPosition(bossController.transform, targetTransform,
                UbhUtil.AXIS.X_AND_Y);
            // bossController.gameObject.transform.SetEulerAnglesZ(angle + 180);
            var curRotation = bossController.gameObject.transform.localRotation;
            bossController.transform.localRotation = Quaternion.RotateTowards(curRotation,
                Quaternion.Euler(curRotation.eulerAngles.MMSetZ(angle + 180))
                , rotateSpeed * Time.deltaTime);
            //bossController.gameObject.transform.DORotate(target, rotateDuration).OnComplete(() => { finishRotate = true; });
        }
    }


    public class ActionKeepRotatePlayerOnOff : Action
    {
        public SharedBool keepRotatePlayer;
        public bool state;


        public override void OnStart()
        {
            keepRotatePlayer.Value = state;
        }

        public override TaskStatus OnUpdate()
        {
            return TaskStatus.Success;
        }
    }
}