using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
	
	[System.Serializable]
    public class SwordMove : BaseMoveCtrl<SwordMove>, IMoveCtrlNotifyArrived
    {
        private UnityAction OnArrived;

        // public float speed = 0.5f;
        // public float speedRotate = 180f;
        private ISupplyPosition targetSupply;
        private Transform _targetCtrl;
        public float timeMove = 0.5f;

        public override void DoMove(Vector3 target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
            Debug.LogError("Should not call here");
        }

        public override void DoMove(ISupplyPosition target, GameObject gameObject, MonoBehaviour monoBehaviour)
        {
            _targetCtrl = gameObject.transform;
            _targetCtrl.transform.DOKill();
            Debug.Log($"Sword {_targetCtrl.gameObject.GetInstanceID()} Move ");
            targetSupply = target;
            float angel = Vector2.SignedAngle(Vector2.up, (Vector2)(targetSupply.GetPosition() - _targetCtrl.position));
            _targetCtrl.transform.DORotate(new Vector3(0f, 0f, angel), timeMove);
            _targetCtrl.transform.DOMove(target.GetPosition(), timeMove).SetEase(Ease.InCubic).OnComplete(() =>
            {
                Debug.Log($"Sword {_targetCtrl.gameObject.GetInstanceID()} Move ");
                _targetCtrl.transform.DOKill();
                OnArrived?.Invoke();
            });
        }

        // private IEnumerator MoveToTarget()
        // {
        //     while (true)
        //     {
        //         float angel = Vector2.SignedAngle(Vector2.up,(Vector2) (targetSupply.GetPosition() - _targetCtrl.position));
        //         _targetCtrl.transform.localRotation = Quaternion.RotateTowards(_targetCtrl.transform.localRotation,
        //             Quaternion.Euler(0f, 0f,   angel),
        //             speedRotate * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime);
        //     
        //         _targetCtrl.transform.position += -_targetCtrl.transform.up.normalized * speed *
        //                                           UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
        //         yield return new WaitForSeconds(UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime);
        //     }
        // }

        public override void OnDisable()
        {
            OnArrived = null;
            if (_targetCtrl != null)
            {
                _targetCtrl.transform.DOKill();
                // Debug.Log($"Sword {_targetCtrl.gameObject.GetInstanceID()} Move OnDisable");
            }
        }

        public override IMoveCtrl Clone()
        {
            var clone = (SwordMove)base.Clone();
            clone.timeMove = timeMove;
            return clone;
        }

        public void RegisterOnArrived(UnityAction unityAction)
        {
            OnArrived += unityAction;
        }

        public void UnRegisterOnArrived(UnityAction unityAction)
        {
            OnArrived -= unityAction;
        }
    }
	
}