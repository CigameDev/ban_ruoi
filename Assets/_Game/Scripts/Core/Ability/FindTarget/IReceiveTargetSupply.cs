using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public interface IReceiveTargetSupply
	{
		void SetTarget(ISupplyPosition target);
		void OnTargetLost();
	}
	
}