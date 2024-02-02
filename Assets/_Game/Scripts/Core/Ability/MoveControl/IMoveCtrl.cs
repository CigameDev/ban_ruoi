using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	public interface IMoveCtrl
	{
		void DoMove(Vector3 target, GameObject gameObject, MonoBehaviour monoBehaviour);
		void DoMove(ISupplyPosition target, GameObject gameObject, MonoBehaviour monoBehaviour);
		void OnDisable();

		IMoveCtrl Clone();
	}
}