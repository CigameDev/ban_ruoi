using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
	
	public interface ISupplyPosition
	{
		Vector3 GetPosition();

		public void RegisterOnStopSupply(UnityAction onStopSupply);
		public void UnRegisterOnStopSupply(UnityAction onStopSupply);
	}
	
}