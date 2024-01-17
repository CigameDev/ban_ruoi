using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class BulletSubPartBurnArea : MonoBehaviour,UbhBullet.IBulletSubPartCtrl
	{
		public void Init(UbhBullet bullet)
		{
			bullet.OnAttack += OnBulletEndLife;
		}

		private void OnBulletEndLife()
		{
				
		}

		private void OnDisable()
		{
			gameObject.Recycle();
		}
	}
	
}