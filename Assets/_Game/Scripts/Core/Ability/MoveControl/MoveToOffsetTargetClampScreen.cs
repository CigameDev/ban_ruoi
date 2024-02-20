using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
    public class MoveToOffsetTargetClampScreen : BaseMoveCtrl<MoveToOffsetTargetClampScreen>
    {
        public bool isDebug;
        public Vector3 offsetTarget;
        public Vector3 offsetScreenEdge;
        private Coroutine _coroutineKeepPos;
        private MonoBehaviour _monoBehaviour;
        private Transform _originParent;
        private GameObject _targetCtrl;

        public override void DoMove(Vector3 target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
            _monoBehaviour = monoBehaviour;
            _originParent = gameObject.transform.parent;
            _targetCtrl = gameObject;
            if (isDebug)
            {
                Debug.Break();
            }

            _coroutineKeepPos = monoBehaviour.StartCoroutine(KeepPosition(target, gameObject));
        }

        public override void DoMove(ISupplyPosition target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
            DoMove(target.GetPosition(), gameObject, monoBehaviour);
        }

        public override void OnDisable()
        {
            if (_targetCtrl != null)
            {
                _targetCtrl.transform.parent = _originParent;
            }

            if (_monoBehaviour != null)
            {
                _monoBehaviour.StopCoroutine(_coroutineKeepPos);
            }
        }

        public IEnumerator KeepPosition(Vector3 target, GameObject targetCtrl)
        {
            var camSize = Camera.main.orthographicSize;
            var dimHeightHalf = camSize;
            var dimWidthHalf = Camera.main.aspect * dimHeightHalf;

            var wait = new WaitForEndOfFrame();
            yield return wait;
            targetCtrl.transform.parent = null;
            if (isDebug)
            {
                Debug.Break();
            }

            Vector3 pos;
            while (true)
            {
                pos = target + offsetTarget;
                pos = new Vector3(
                    Mathf.Clamp(pos.x, -dimWidthHalf + offsetScreenEdge.x, dimWidthHalf - offsetScreenEdge.x),
                    Mathf.Clamp(pos.y, -dimHeightHalf + offsetScreenEdge.y, dimHeightHalf - offsetScreenEdge.y),
                    0f
                );
                targetCtrl.transform.position = pos;
                if (isDebug)
                {
                    Debug.Break();
                }

                yield return wait;
            }
        }

        public override IMoveCtrl Clone()
        {
            var clone = (MoveToOffsetTargetClampScreen)base.Clone();
            clone.offsetTarget = offsetTarget;
            clone.offsetScreenEdge = offsetScreenEdge;
            return clone;
        }
    }
	
}