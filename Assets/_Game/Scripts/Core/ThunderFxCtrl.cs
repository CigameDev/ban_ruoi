using System;
using System.Collections;
using System.Collections.Generic;
using DigitalRuby.ThunderAndLightning;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace SpaceShip.Core
{
    public class ThunderFxCtrl : MonoBehaviour
    {
        public GameObject[] points;
        public GameObject fxHolder;
        public ISupplyPosition StartPoint => _from;
        public ISupplyPosition EndPoint => _to;
        protected ISupplyPosition _from;
        protected ISupplyPosition _to;
        public bool isShow = false;
        public float random = 0.5f;
        private LightningSplineScript _lightning;
        private Vector3 _lastFromPos;
        private Vector3 offsetCenter;
        public float ratioToCenter = 0.6f;
        private IChangeActive _changeActive;
        private IArea _areaTarget;
        private bool _isAlive;

        private LightningSplineScript LightningSplineScript
        {
            get
            {
                if (_lightning == null)
                {
                    _lightning = GetComponentInChildren<LightningSplineScript>(true);
                }

                return _lightning;
            }
        }

        private void Awake()
        {
            _changeActive = GetComponentInChildren<IChangeActive>(true);
        }

        private void OnEnable()
        {
            _isAlive = true;
            UpdateThunderPoints();
        }

        private void OnDisable()
        {
            _isAlive = false;
            if (isShow)
            {
                Clear();
            }
        }

        protected virtual void Update()
        {
            if (CheckValidUpdate())
            {
                UpdateThunderPoints();
            }
        }

        protected void UpdateThunderPoints()
        {
            if (!isShow || !_isAlive) return;

            if (_from != null && !ReferenceEquals(_from, null))
            {
                _lastFromPos = _from.GetPosition();
            }

            transform.position = _lastFromPos;
            var distance = Vector3.Distance(transform.position, _to.GetPosition());
            var totalSpace = points.Length - 1;
            var spaceDistance = distance / totalSpace;

            points[^1].transform.position = GetTargetPoint();

            var vDirection = (points[^1].transform.position - transform.position).normalized;
            var perDirection = new Vector3(-vDirection.x, vDirection.y, 0);
            for (int i = 1; i < (points.Length - 1); i++)
            {
                points[i].transform.position = (_lastFromPos + vDirection * (spaceDistance * i))
                                               + (perDirection * Random.Range(0, random))
                    ;
            }
        }

        protected virtual bool CheckValidUpdate()
        {
            if (_to == null || ReferenceEquals(_to, null))
            {
                LightningSplineScript?.StopAllCoroutines();
                Recycle();
                return false;
            }

            return true;
        }


        [Button]
        private void ShowTest(Transform from, Transform to)
        {
            Show(new SupplyPositionTransform() { target = from }, new SupplyPositionTransform() { target = to });
        }

        public virtual void Show(ISupplyPosition from, ISupplyPosition to)
        {
            _from = from;
            _to = to;
            isShow = true;
            offsetCenter = Vector3.zero;
            _areaTarget = null;
            if (_to is SupplyPositionTransform sup)
            {
                sup.ratioToCenter = ratioToCenter;
            }
            // if (_to is IArea area)
            // {
            //     _areaTarget = area;
            //
            //     // points[^1].transform.position += (Vector3)Vector2.one * Random.Range(0f, area.GetRadius());
            // }

            UpdateThunderPoints();
            _changeActive?.MakeActive();
            fxHolder.gameObject.SetActive(true);
            // _from.RegisterOnStopSupply(OnFromTargetStop);
            // _to.RegisterOnStopSupply(OnToTargetStop);
        }

        private Vector3 GetTargetPoint()
        {
            if (_areaTarget != null)
            {
                offsetCenter = new Vector3(ratioToCenter * 0.5f * Random.Range(-_areaTarget.GetRadius().x, _areaTarget.GetRadius().x),
                    ratioToCenter * 0.5f * Random.Range(-_areaTarget.GetRadius().y, _areaTarget.GetRadius().y),
                    ratioToCenter * 0.5f * Random.Range(-_areaTarget.GetRadius().z, _areaTarget.GetRadius().z)
                );
                return _to.GetPosition() + offsetCenter;
            }

            return _to.GetPosition();
        }

        protected virtual void Clear()
        {
            if (_to != null)
            {
                _to.UnRegisterOnStopSupply(OnToTargetStop);
                _to = null;
            }

            if (_from != null)
            {
                _from.UnRegisterOnStopSupply(OnFromTargetStop);
                _from = null;
            }

            LightningSplineScript?.StopAllCoroutines();
            isShow = false;
            Recycle();
        }

        protected void OnToTargetStop()
        {
            Recycle();
        }

        protected void OnFromTargetStop()
        {
            _from = null;
        }

        public void SetDuration(float timeDone)
        {
            StartCoroutine(DelayRecycle(timeDone));
        }

        private IEnumerator DelayRecycle(float time)
        {
            yield return new WaitForSeconds(time);
            Recycle();
        }

        public void Recycle()
        {
            if (_isAlive && gameObject.activeSelf)
            {
                gameObject.Recycle();
            }
        }
    }

    public interface IChangeActive
    {
        public void MakeActive();
    }
}