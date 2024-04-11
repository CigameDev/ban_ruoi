using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class SelectTargetPointInScreen : IFindTarget
    {
        public float ratioSceneWidthSize = 1f;
        public float ratioSceneHeightSize = 1f;
        [Header("Negative make area smaller, Positive make area bigger")]
        public Vector3 extraSpaceUnit;
        public Vector2 normalizeCenterPoint = new Vector2(0.5f, 0.5f);

        
        private bool _isFound;
        private Vector3 _memoryTarget;

        public Vector3 GetTarget()
        {
            _memoryTarget = GetRandomPos();
            return _memoryTarget;
        }
        
        private Vector3 GetRandomPos()
        {
            var camSize = Camera.main.orthographicSize;
            var dimHeightHalf = camSize;
            var dimWidthHalf = Camera.main.aspect * dimHeightHalf;

            var spawnPoint = (new Vector2(-dimWidthHalf, -dimHeightHalf) + new Vector2(normalizeCenterPoint.x * 2 * dimWidthHalf,
                    normalizeCenterPoint.y * 2 * dimHeightHalf));

            spawnPoint = spawnPoint + new Vector2(
                Random.Range(-ratioSceneWidthSize * dimWidthHalf - extraSpaceUnit.x, ratioSceneWidthSize * dimWidthHalf + extraSpaceUnit.x),
                Random.Range(-ratioSceneHeightSize * dimHeightHalf - extraSpaceUnit.y, ratioSceneHeightSize * dimHeightHalf + extraSpaceUnit.y)
            );
            return spawnPoint;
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
            return new SelectTargetPointInScreen()
            {
                ratioSceneWidthSize = ratioSceneWidthSize,
                ratioSceneHeightSize = ratioSceneHeightSize,
                extraSpaceUnit = extraSpaceUnit,
                normalizeCenterPoint = normalizeCenterPoint,
            };
        }
	}
	
}