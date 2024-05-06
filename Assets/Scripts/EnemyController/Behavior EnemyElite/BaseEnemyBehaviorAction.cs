using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace SpaceShip.Utils
{
	[System.Serializable]
	public abstract class BaseEnemyBehaviorAction : Action
	{
		public SharedBool isFrozen;
	}
	
}