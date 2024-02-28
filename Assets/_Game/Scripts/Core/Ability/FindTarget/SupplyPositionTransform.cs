using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class SupplyPositionTransform : IChangeSupplyPosition
    {
        public Transform target;
        private ISupplyPosition _targetSupplyPos;

        public FindEnemyTarget findTarget;

        public Transform originRequestOwner;
        private bool _isHasValidTarget = true;

        public Vector3 GetPosition()
        {
            return target.position;
        }

        public bool IsHasValidPosition()
        {
            return target != null && _isHasValidTarget;
        }

        public void RegisterOnStopSupply(UnityAction onStopSupply)
        {
            onStopSupplyListen.Add(onStopSupply);
            if (onStopSupplyListen.Count > 0)
            {
                if (target != null && target.TryGetComponent(out _targetSupplyPos))
                {
                    _targetSupplyPos.RegisterOnStopSupply(OnStopSupply);
                }
            }
        }

        public void UnRegisterOnStopSupply(UnityAction onStopSupply)
        {
            onStopSupplyListen.Remove(onStopSupply);
            if (onStopSupplyListen.Count == 0)
            {
                if (target != null && target.TryGetComponent(out _targetSupplyPos))
                {
                    _targetSupplyPos.UnRegisterOnStopSupply(OnStopSupply);
                }
            }
        }

        public void RegisterOnChangeSupply(UnityAction onChangeSupply)
        {
            onChangeSupplyListen.Add(onChangeSupply);
        }

        public void UnRegisterOnChangeSupply(UnityAction onChangeSupply)
        {
            onChangeSupplyListen.Remove(onChangeSupply);
        }

        private List<UnityAction> onStopSupplyListen = new();
        private List<UnityAction> onChangeSupplyListen = new();

        private void OnStopSupply()
        {
            target = null;
            if (findTarget != null)
            {
                var newTarget = (SupplyPositionTransform)findTarget.GetLockOn(originRequestOwner, true);
                if (newTarget.IsHasValidPosition())
                {
                    target = newTarget.target;
                    foreach (var l in onChangeSupplyListen)
                    {
                        l.Invoke();
                    }
                }
            }

            if (target == null)
            {
                _isHasValidTarget = false;
                var count = onStopSupplyListen.Count;
                for (int i = count - 1; i >= 0; i--)
                {
                    onStopSupplyListen[i].Invoke();
                }
            }
        }
    }
}