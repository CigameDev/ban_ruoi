using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class BulletSubPartBurnArea : MonoBehaviour,IBulletSubPartCtrl
	{
		public void Init(UbhBullet bullet)
		{
			bullet.OnAttack += OnBulletEndLife;
		}

		private void OnBulletEndLife(Vector3 arg0)
		{
				
		}

		private void OnDisable()
		{
			gameObject.Recycle();
		}
	}
	
}