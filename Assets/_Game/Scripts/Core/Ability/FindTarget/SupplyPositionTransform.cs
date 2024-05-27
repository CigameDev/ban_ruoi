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
        public bool refreshWhenLostTarget = false;
        private bool isListenStopSuppy;
        private IArea _area;
        private bool _cacheArea;
        public float ratioToCenter;
        private Vector3 _offsetCenter;
        private Vector3 _lastPos;
        public Vector3 GetPosition()
        {
            if (target == null) return _lastPos;
            if (!_cacheArea)
            {
                _area = target.GetComponent<IArea>();
                _cacheArea = true;
                if (_area != null)
                {
                    _offsetCenter = new Vector3(ratioToCenter * 0.5f * Random.Range(-_area.GetRadius().x, _area.GetRadius().x),
                        ratioToCenter * 0.5f * Random.Range(-_area.GetRadius().y, _area.GetRadius().y),
                        ratioToCenter * 0.5f * Random.Range(-_area.GetRadius().z, _area.GetRadius().z)
                    );
                }
            }

            if (_area != null)
            {
                _lastPos = _area.GetCenter() + _offsetCenter;
                // return _area.GetCenter() + _offsetCenter;
            }
            else
            {
                _lastPos = target.position;
            }
            return _lastPos;
        }

        public bool IsHasValidPosition()
        {
            return target != null && _isHasValidTarget;
        }

        public void RegisterOnStopSupply(UnityAction onStopSupply)
        {
            onStopSupplyListen.Add(onStopSupply);
            DoRegisterStopSupply();
        }

        private void DoRegisterStopSupply()
        {
            if (!isListenStopSuppy)
            {
                isListenStopSuppy = true;
                MarkTarget();
                if (target != null && target.TryGetComponent(out _targetSupplyPos))
                {
                    _targetSupplyPos.RegisterOnStopSupply(OnStopSupply);
                }
            }
        }

        public void UnRegisterOnStopSupply(UnityAction onStopSupply)
        {
            onStopSupplyListen.Remove(onStopSupply);
            DoUnRegisterStopSupply();
        }
        
        private void DoUnRegisterStopSupply()
        {
            if (isListenStopSuppy)
            {
                isListenStopSuppy = false;
                if (target != null && target.TryGetComponent(out _targetSupplyPos))
                {
                    _targetSupplyPos.UnRegisterOnStopSupply(OnStopSupply);
                }
            }
        }
        public bool RefreshSupply()
        {
            return DoRefreshSupply(true);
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
            DoRefreshSupply(false);
        }

        private bool DoRefreshSupply(bool force)
        {
            _area = null;
            _cacheArea = false;
            DoUnRegisterStopSupply();
            UnMarkTarget();

            target = null;
            _isHasValidTarget = false;
            if (findTarget != null && (force || refreshWhenLostTarget))
            {
                var newTarget = (SupplyPositionTransform)findTarget.GetLockOn(originRequestOwner, true);
                if (newTarget.IsHasValidPosition())
                {
                    target = newTarget.target;
                    _isHasValidTarget = true;
                    DoRegisterStopSupply();
                    MarkTarget();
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
                return false;
            }
            return true;
        }

        private void UnMarkTarget()
        {
            if (target != null && findTarget is IDoMarkTarget idmt)
            {
                foreach (var mt in target.GetComponents<IMarkTarget>())
                {
                    idmt.DoUnMarkTarget(this, mt);
                }
            }
        }

        private void MarkTarget()
        {
            if (target != null && findTarget is IDoMarkTarget idmt)
            {
                foreach (var mt in target.GetComponents<IMarkTarget>())
                {
                    idmt.DoMarkTarget(this, mt);
                }
            }
        }
    }
}