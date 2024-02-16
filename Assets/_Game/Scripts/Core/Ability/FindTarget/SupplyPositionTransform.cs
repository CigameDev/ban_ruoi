using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class SupplyPositionTransform : ISupplyPosition
	{
		public Transform target;
		private ISupplyPosition _targetSupplyPos;
		public Vector3 GetPosition()
		{
			return target.position;
		}

		public bool IsHasValidPosition()
		{
			return target != null;
		}

		public void RegisterOnStopSupply(UnityAction onStopSupply)
		{
			if (target.TryGetComponent(out _targetSupplyPos))
			{
				_targetSupplyPos.RegisterOnStopSupply(onStopSupply);
			}
		}

		public void UnRegisterOnStopSupply(UnityAction onStopSupply)
		{
			if (_targetSupplyPos != null)
			{
				_targetSupplyPos.UnRegisterOnStopSupply(onStopSupply);
			}
		}
	}
	
}