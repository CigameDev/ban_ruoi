using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	

	public interface ICustomFindTarget
	{
		void UpdateSelectTargetPattern(IFindTarget findTarget);
		IFindTarget GetCurrentSelectTargetPattern();
	}

}