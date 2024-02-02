using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class SimpleMove : BaseMoveCtrl<SimpleMove>, IMoveCtrlNotifyArrived
	{
		public float durationMove = 1f;
		private UnityAction OnArrived;

		public override void DoMove(Vector3 target, GameObject gameObject, MonoBehaviour monoBehaviour)
		{
			gameObject.transform.DOMove(target, durationMove).OnComplete(() => { OnArrived?.Invoke(); });
		}

		public override void DoMove(ISupplyPosition target, GameObject gameObject, MonoBehaviour monoBehaviour)
		{
			DoMove(target.GetPosition(), gameObject, monoBehaviour);
		}

		public override void OnDisable()
		{
			OnArrived = null;
		}

		public override IMoveCtrl Clone()
		{
			var clone = (SimpleMove)base.Clone();
			clone.durationMove = durationMove;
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