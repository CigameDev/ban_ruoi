using System.Collections;
using System.Collections.Generic;
using MEC;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
	
	[System.Serializable]
    public class MoveFollowTarget : BaseMoveCtrl<MoveFollowTarget>, IMoveCtrlNotifyArrived
    {
        public float delayMove;
        private ISupplyPosition _supplyPosition;
        private Coroutine _corouMove;
        private MonoBehaviour _monoCtrl;
        public float timeFollow = -1;

        public override void DoMove(Vector3 target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
        }

        private IEnumerator MoveCoroutine(UbhUtil.AXIS xAndY, Transform gameObjectTransform, ISupplyPosition target)
        {
            var wait = new WaitForEndOfFrame();
            if (delayMove > 0)
            {
                yield return new WaitForSeconds(delayMove);
            }

            gameObjectTransform.position = _supplyPosition.GetPosition();
            var bullet = gameObjectTransform.GetComponent<UbhBullet>().GetInstanceID();
            float countTimeFollow = 0f;
            while (true)
            {
                gameObjectTransform.position = _supplyPosition.GetPosition();
                if (timeFollow == 0 || (timeFollow > 0 && countTimeFollow > timeFollow))
                {
                    onArrived?.Invoke();
                    yield break;
                }

                yield return new WaitForEndOfFrame();;
                countTimeFollow += Time.deltaTime;
            }
        }

        public override void DoMove(ISupplyPosition target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
            _supplyPosition = target;
            _monoCtrl = monoBehaviour;
            _supplyPosition.RegisterOnStopSupply(OnStopSupplyPosition);
            
            _corouMove =
                monoBehaviour.StartCoroutine(MoveCoroutine(UbhUtil.AXIS.X_AND_Y, gameObject.transform, target));
            // Timing.CallDelayed(0.1f, Segment.Update, () =>
            // {
            // });
        }

        private void OnStopSupplyPosition()
        {
            if (_supplyPosition != null)
            {
                _supplyPosition.UnRegisterOnStopSupply(OnStopSupplyPosition);
            }

            if (_corouMove != null && _monoCtrl!=null)
            {
                _monoCtrl.StopCoroutine(_corouMove);
                _corouMove = null;
            }

            _supplyPosition = null;
        }

        public override void OnDisable()
        {
            if (_supplyPosition != null)
            {
                _supplyPosition.UnRegisterOnStopSupply(OnStopSupplyPosition);
                _supplyPosition = null;
            }

            if (_corouMove != null)
            {
                _monoCtrl.StopCoroutine(_corouMove);
                _corouMove = null;
            }

            onArrived = null;
        }

        private UnityAction onArrived;

        public void RegisterOnArrived(UnityAction unityAction)
        {
            onArrived += unityAction;
        }

        public void UnRegisterOnArrived(UnityAction unityAction)
        {
            onArrived -= unityAction;
        }
    }
	
}