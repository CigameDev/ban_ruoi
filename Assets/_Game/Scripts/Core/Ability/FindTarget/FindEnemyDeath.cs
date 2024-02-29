using System.Collections;
using System.Collections.Generic;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class FindEnemyDeath : IFindTargetSelfActive, MMEventListener<EnemyDieEvent>
    {
        private bool _isFound = false;
        private Vector3 _foundTargetPos;
        private Transform _foundTarget;
        private MonoBehaviour _owner;
        private UnityAction OnTargetDetect;

        public void Active(MonoBehaviour owner)
        {
            _owner = owner;
            MMEventManager.AddListener(this);
        }

        public void DeActive()
        {
            OnTargetDetect = null;
            MMEventManager.RemoveListener(this);
        }

        public bool GetCurrentTarget(out Vector3 target)
        {
            target = _foundTargetPos;
            return _isFound;
        }

        public bool GetTarget(out Vector3 target,Transform requestOwner)
        {
            target = Vector3.zero;
            if (_isFound)
            {
                target = _foundTargetPos;
                return true;
            }

            return false;
        }

        public bool GetTargetTransform(out Transform targetTransform,Transform requestOwner, List<Transform> excludeList = null)
        {
            targetTransform = null;
            if (_isFound)
            {
                targetTransform = _foundTarget;
                _foundTargetPos = _foundTarget.transform.position;
                return true;
            }

            return false;
        }

        public ISupplyPosition GetLockOn(Transform requestOwner,bool reValidTarget = false)
        {
            if (reValidTarget)
            {
                GetTarget(out _,requestOwner);
            }
            return new SupplyPositionPoint()
            {
                point = _foundTargetPos
            };
        }

        public IFindTarget Clone()
        {
            return new FindEnemyDeath();
        }


        public void RegisterOnTargetDetect(UnityAction callback)
        {
            OnTargetDetect += callback;
        }

        public void UnRegisterOnTargetDetect(UnityAction callback)
        {
            OnTargetDetect -= callback;
        }

        public void OnMMEvent(EnemyDieEvent eventType)
        {
            _isFound = true;
            _foundTarget = eventType.enemy.transform;
            _foundTargetPos = _foundTarget.position;
            OnTargetDetect?.Invoke();
        }
    }
}