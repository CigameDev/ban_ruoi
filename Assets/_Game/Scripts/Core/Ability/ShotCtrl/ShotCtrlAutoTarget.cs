using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace SpaceShip.Core
{
    public class ShotCtrlAutoTarget : UbhShotCtrl
    {
        [SerializeReference] public IFindTargetSelfActive findTarget;

        [SerializeReference] public ICondition conditionShot;

        private bool _allowShot = false;

        protected override IEnumerator Start()
        {
            return base.Start();
        }

        public override void StartShotRoutine()
        {
            if(!_allowShot) return;
            base.StartShotRoutine();
            _allowShot = false;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            findTarget?.RegisterOnTargetDetect(OnTargetDetected);
            findTarget?.Active(this);
        }

        protected override void OnDisable()
        {
            findTarget?.DeActive();
            findTarget?.UnRegisterOnTargetDetect(OnTargetDetected);
            base.OnDisable();
        }

        

        private void OnTargetDetected()
        {
            if (!_Shooting && (conditionShot == null || conditionShot.IsMeetCondition()))
            {
                _allowShot = true;
                //all shot child should use shot ctrl find target
                foreach (var s in _ShotList)
                {
                    if (s._ShotObj != null)
                    {
                        s._ShotObj.TargetLockOnInfo = findTarget.GetLockOn(transform);
                    }
                }

                DoShot();
            }
        }
    }
}