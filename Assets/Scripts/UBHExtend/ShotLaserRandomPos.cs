using com.ootii.Messages;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShotLaserRandomPos : UbhBaseShot, ILaserConfig, IReceiveTarget
{
	[Range(0f, 360f)]
	public float _Angle = 180f;

	public float _BetweenDelay = 0.1f;

	public float aimingDuration = 1f;

	public float warningDuration = 1f;

	public float stopLaser = 0.5f;

	private EnemyController enemy;

	public Vector3 memoryPos;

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

			var spawnPoint = this.memoryPos == Vector3.zero ? transform.position : this.memoryPos;
			UbhBullet bullet = GetBullet(spawnPoint, base.transform.rotation);
			if (bullet == null)
			{
				yield break;
			}
			yield return new WaitForEndOfFrame();
			bullet.transform.SetParent(transform);
			//ShotBullet(bullet, _BulletSpeed, _Angle);
			AutoReleaseBulletGameObject(bullet.gameObject);
            if (bullet.TryGetComponent(out LaserAimingComp laserAimingComp))
            {
				laserAimingComp.SetAimingDuration(aimingDuration, warningDuration, stopLaser);
				laserAimingComp.StartLaserAiming(bullet, ShotCtrl);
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

	protected virtual Vector3 GetTarget()
	{
		return memoryPos;
	}

	public void SetTarget(Vector3 memoryPos)
	{
		this.memoryPos = memoryPos;
	}

	public void SetTargetV2(Vector2 memoryPos)
	{
		this.memoryPos = memoryPos;
	}

    public void SetTargetTransform(ISupplyPosition target)
    {
		SetTarget(target.GetPosition());
	}

	public void SetAimingDuration(float aimingDur, float warningDur, float stopDur)
	{
		aimingDuration = aimingDur;
		warningDuration = warningDur;
		stopLaser = stopDur;
	}
}
