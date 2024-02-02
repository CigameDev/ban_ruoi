using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public interface ISelectPosition
	{
		bool GetTarget(out Vector3 target);
		bool GetTargetTransform(out Transform targetTransform,List<Transform> excludeList = null);
	}
	
}