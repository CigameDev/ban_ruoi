using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class ActionMoveForward : Action
	{
		public float timeMove;
		public float speedMove;
		public Transform target;
		public Transform transDirection;
		private float _accumMove;

		public override void OnStart()
		{
			base.OnStart();
			_accumMove = 0;
		}

		public override TaskStatus OnUpdate()
		{
			_accumMove += Time.deltaTime;
			if (_accumMove <= timeMove)
			{
				MoveForward();
			}
			return base.OnUpdate();
		}

		private void MoveForward()
		{
			target.position += transDirection.up * speedMove * Time.deltaTime;
		}
	}
	
}