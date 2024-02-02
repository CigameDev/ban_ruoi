using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public abstract class BaseMoveCtrl<T> : IMoveCtrl where T : BaseMoveCtrl<T>, new()
	{
		public abstract void DoMove(Vector3 target, GameObject gameObject, MonoBehaviour monoBehaviour);
		public abstract void DoMove(ISupplyPosition target, GameObject gameObject, MonoBehaviour monoBehaviour);

		public abstract void OnDisable();

		public virtual IMoveCtrl Clone()
		{
			return new T();
		}
	}
	
}