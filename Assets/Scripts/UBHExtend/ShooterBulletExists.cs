using SpaceShip.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShooterBulletExists : AbilityBaseUbhShot
{
	private ShotConditionCheckExists conditionCheckExists;
	private UbhBullet bulletExist;
	public override void Shot()
	{
		if (bulletExist == null || !bulletExist.isActiveAndEnabled)
		{
			UbhBullet bullet = GetBullet(transform.position, transform.rotation);
			if (bullet == null)
			{
				return;
			}
			bulletExist = bullet;
			ShotBullet(bullet, _BulletSpeed, 0);
		}
	}

	public bool CheckBulletExists()
    {
		return bulletExist != null && bulletExist.isActiveAndEnabled;
	}
}
