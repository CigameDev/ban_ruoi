using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class NoMove : BaseMoveCtrl<NoMove>, IMoveCtrlNotifyArrived
	{
		private UnityAction OnArrived;

		public override void DoMove(Vector3 target, GameObject gameObject, MonoBehaviour monoBehaviour)
		{
			OnArrived?.Invoke();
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