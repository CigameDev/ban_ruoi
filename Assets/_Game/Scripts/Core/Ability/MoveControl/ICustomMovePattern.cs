using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	

	public interface ICustomMovePattern
	{
		void UpdateMovePattern(IMoveCtrl _moveCtrl);
		IMoveCtrl GetCurrentMovePattern();
	}

}