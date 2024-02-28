using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class FindEnemyMainBossTarget : IFindTarget
    {
        private FindEnemyTarget _findEnemyTarget;
        private bool _isFound;

        private FindEnemyTarget FindEnemyTarget
        {
            get
            {
                if (_findEnemyTarget == null)
                {
                    _findEnemyTarget = new FindEnemyTarget();
                }

                return _findEnemyTarget;
            }
        }

        private Vector3 _memoryTarget;
        private Transform _memoryTargetTransform;
        public Vector3 GetTarget()
        {
            Vector3 target = new Vector3(0, 100f, 0);
            if (GenEnemy.Instance.ListBossActive.Count > 0)
            {
                return GenEnemy.Instance.ListBossActive[Random.Range(0, GenEnemy.Instance.ListBossActive.Count)]
                    .transform.position;
            }

            return FindEnemyTarget.GetTarget();
        }

        public bool GetCurrentTarget(out Vector3 target)
        {
            target = _memoryTarget;
            return _isFound;
        }

        public bool GetTarget(out Vector3 target,Transform requestOwner)
        {
            _isFound = false;
            target = new Vector3(0, 100f, 0);
            if (GenEnemy.Instance.ListBossActive.Count > 0)
            {
                target = GenEnemy.Instance.ListBossActive[Random.Range(0, GenEnemy.Instance.ListBossActive.Count)]
                    .transform.position;
                _isFound = true;
                return true;
            }

            _isFound = FindEnemyTarget.GetTarget(out target, requestOwner);
            return _isFound;
        }

        public bool GetTargetTransform(out Transform targetTransform,Transform requestOwner, List<Transform> excludeList = null)
        {
            _isFound = false;
            targetTransform = null;
            if (GenEnemy.Instance.ListBossActive.Count > 0)
            {
                targetTransform = GenEnemy.Instance
                    .ListBossActive[Random.Range(0, GenEnemy.Instance.ListBossActive.Count)]
                    .transform;
                _memoryTargetTransform = targetTransform;
                _memoryTarget = _memoryTargetTransform.transform.position;
                _isFound = true;
                return true;
            }

            _isFound = FindEnemyTarget.GetTargetTransform(out targetTransform,requestOwner);
            return _isFound;
        }

        public ISupplyPosition GetLockOn(Transform requestOwner,bool reValidTarget = false)
        {
            if (reValidTarget)
            {
                GetTarget();
            }
            return new SupplyPositionTransform()
            {
                target = _memoryTargetTransform
            };
        }

        public IFindTarget Clone()
        {
            return new FindEnemyMainBossTarget();
        }
    }
}