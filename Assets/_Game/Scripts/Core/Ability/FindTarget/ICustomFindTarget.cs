using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	

	public interface ICustomFindTarget
	{
		void UpdateSelectTargetPattern(ISelectPosition _selectPosition);
		ISelectPosition GetCurrentSelectTargetPattern();
	}

}