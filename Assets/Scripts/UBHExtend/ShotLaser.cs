using com.ootii.Messages;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShotLaser : UbhBaseShot,ILaserConfig
{
	[Range(0f, 360f)]
	public float _Angle = 180f;

	public float _BetweenDelay = 0.1f;

	public float stopLaser = 0.5f;

	private EnemyController enemy;

	

	protected override void Awake()
	{
		base.Awake();
		
	}

    public override void Shot()
	{
		StopAiming();
		enemy = FindInParents<EnemyController>(gameObject);
		//MessageDispatcher.SendMessage(this, EventsMessages.ON_BOSS_START_SHOOTING, bossAtkPartern, 0f);
		StartCoroutine(ShotCoroutine());
		countShot++;
	}

	protected virtual IEnumerator ShotCoroutine()
	{
		if (_BulletNum <= 0 || _BulletSpeed <= 0f)
		{
			UnityEngine.Debug.LogWarning("Cannot shot because BulletNum or BulletSpeed is not set.");
		}
		else
		{
			if (_Shooting)
			{
				yield break;
			}
			_Shooting = true;
			
			for (int i = 0; i < _BulletNum; i++)
			{
				if (0 < i && 0f < _BetweenDelay)
				{
					yield return StartCoroutine(UbhUtil.WaitForSeconds(_BetweenDelay));
				}
				UbhBullet bullet = GetBullet(base.transform.position, base.transform.rotation);
				if (bullet == null)
				{
					break;
				}
				
				bullet.transform.SetParent(enemy.transform);
				var laser = bullet.GetComponent<LaserBeam>();
				//laser.UpdatePower(ShotCtrl.power);
				laser.UpdatePower(ShotCtrl.owner.GetStatValue(StatType.damage));
				laser.SetOwner(ShotCtrl.owner);
				laser.transform.SetEulerAnglesZ(180);
				laser.gameObject.SetActive(true);
				laser.actvieLaser();
				//ShotBullet(bullet, _BulletSpeed, _Angle);
				AutoReleaseBulletGameObject(bullet.gameObject);
				yield return new WaitForSeconds(stopLaser);
				laser.Reset();
				laser.gameObject.SetActive(value: false);
			}
			FinishedShot();
			if (bossAtkPartern != null && bossAtkPartern.offTime > 0)
			{
				yield return new WaitForSeconds(bossAtkPartern.offTime);
			}
			TriggerCallback();
		}
	}

	private T FindInParents<T>(GameObject go) where T : Component
	{
		if (go == null) return null;
		var comp = go.GetComponent<T>();

		if (comp != null) return comp;

		var t = go.transform.parent;
		while (t != null && comp == null)
		{
			comp = t.gameObject.GetComponent<T>();
			t = t.parent;
		}

		return comp;
	}

	public override void StartAiming()
	{
		aimingLine.SetActive(true);
	}

	public override void StopAiming()
	{
		base.StopAiming();
	}

	public void UpdateLaserDuration(float value)
	{
		stopLaser = value;
	}

	public float GetCurrentLaserDuration()
	{
		return stopLaser;
	}
}
