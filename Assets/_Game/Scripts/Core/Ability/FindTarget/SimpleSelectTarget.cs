using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class SimpleSelectTarget : IFindTarget
    {
        private bool _isFound;
        public bool targetPlayer;
        public bool targetFullScreen;
        public bool targetSelf;
        [ShowIf("@targetSelf")] public Transform parentTransform;

        private Vector3 _memoryTarget;

        public Vector3 GetTarget()
        {
            var camSize = Camera.main.orthographicSize;
            var dimHeightHalf = camSize;
            var dimWidthHalf = Camera.main.aspect * dimHeightHalf;
            var randomY = Random.Range(0f, dimHeightHalf);
            if (targetPlayer)
            {
                if (PlaneController.Instance != null && PlaneController.Instance.transform.position.y <= 0)
                {
                    randomY = Random.Range(-dimHeightHalf, 0f);
                }
                else if (PlaneController.Instance != null && PlaneController.Instance.transform.position.y > 0)
                {
                    randomY = Random.Range(0f, dimHeightHalf);
                }
            }

            if (targetFullScreen) randomY = Random.Range(-dimHeightHalf, dimHeightHalf);
            _memoryTarget = new Vector3(
                Random.Range(-dimWidthHalf, dimWidthHalf),
                randomY,
                0f
            );

            if(targetSelf)
            {
                _memoryTarget = parentTransform.position;
            }
            return _memoryTarget;
        }

        public bool GetCurrentTarget(out Vector3 target)
        {
            target = _memoryTarget;
            return _isFound;
        }

        public bool GetTarget(out Vector3 target, Transform requestOwner)
        {
            target = GetTarget();
            _isFound = true;
            return true;
        }


        public bool GetTargetTransform(out Transform targetTransform, Transform requestOwner,
            List<Transform> excludeList = null)
        {
            _isFound = false;
            Debug.LogWarning("SimpleSelectTarget not support Get Target Transform");
            targetTransform = null;
            return false;
        }

        public ISupplyPosition GetLockOn(Transform requestOwner, bool reValidTarget = false)
        {
            if (reValidTarget)
            {
                GetTarget();
            }
            return new SupplyPositionPoint() { point = _memoryTarget };
        }

        public IFindTarget Clone()
        {
            return new SimpleSelectTarget()
            {
                targetPlayer = targetPlayer,
                targetFullScreen = targetFullScreen
            };
        }
	}
}