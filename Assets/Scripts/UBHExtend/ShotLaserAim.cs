using com.ootii.Messages;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShotLaserAim : UbhLinearShot, ILaserConfig
{

	public bool _SetTargetFromTag = true;

	public string _TargetTagName = "Player";

	public Transform _TargetTransform;

	public bool _Aiming;

	public float aimTime = 0.7f;

	public float lockTime = 0.3f;

	public BossController boss;

	public float stopLaser = 0.5f;

	public bool shotLaser;

	public bool noNeedApplyAngle;

	private float frameCount = 0;

	private bool stillAim;

	protected override void Awake()
	{
		base.Awake(); 
	}

    public override void Shot()
	{
		if (_Shooting)
		{
			return;
		}
		if (boss == null) boss = UbhUtil.FindInParents<BossController>(gameObject);
		frameCount = 0;
		AimTarget();
		if (_TargetTransform == null)
		{
			UnityEngine.Debug.LogWarning("Cannot shot because TargetTransform is not set.");
			return;
		}
		//base.Shot(); 
		if (_Aiming)
		{
			aimingLine.SetActive(true);
			StartCoroutine(AimingCoroutine());
		}
	}

    public override void StartAiming()
    {
        base.StartAiming();
		stillAim = true;
		Shot();
    }

    public override void StopAiming()
    {
        base.StopAiming();
		stillAim = false;
		StopCoroutine(AimingCoroutine());
		//aimingLine.SetActive(false);
	}

    private void AimTarget()
	{
		//Debug.Log("Aiming target");
		if (_TargetTransform == null && _SetTargetFromTag)
		{
			_TargetTransform = UbhUtil.GetTransformFromTagName(_TargetTagName);
		}
		if (_TargetTransform != null)
		{
			_Angle = UbhUtil.GetAngleFromTwoPosition(base.transform, _TargetTransform, base.ShotCtrl._AxisMove);

			if (!noNeedApplyAngle) transform.SetEulerAnglesZ(_Angle);
			if(boss != null && boss.skeBone != null)
            {
				var target = Vector3.Lerp(base.transform.position, _TargetTransform.position, frameCount);
				boss.skeBone.transform.position = target;
            }
		}
	}

	private IEnumerator AimingCoroutine()
	{
		while (_Aiming && stillAim)
		{
			AimTarget();
			frameCount += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
			yield return 0;
		}
		yield return new WaitForSeconds(0.3f);
		/*StopCoroutine(AimingCoroutine());
		aimingLine.SetActive(false);
		MessageDispatcher.SendMessage(this, EventsMessages.ON_BOSS_START_SHOOTING, bossAtkPartern, 0f);
		//base.Shot();
		
		frameCount = 0;*/
	}

	public override void ShootAfterAim()
    {
        if (shotLaser)
        {
			StartCoroutine(ShotLaserCoroutine()); // shot Laser
		} else
        {
			base.Shot(); // shot bullet
        }
		/*countShot++;
		if (_repeat > 0 && countShot == _repeat)
		{
			Debug.Log($"Reset Laser {countShot}");
			base.ShotCtrl.StopShotRoutine();
			aimingLine.SetActive(false);
			base.TriggerCallback();
			return;
		}*/
	}

	private IEnumerator ShotLaserCoroutine()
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
				bullet.transform.SetParent(transform);
				var laser = bullet.GetComponent<LaserReflect>();

				if (!noNeedApplyAngle) laser.transform.SetEulerAnglesZ(_Angle);
				laser.UpdatePower(ShotCtrl.power);
				laser.SetOwner(ShotCtrl.owner);
				yield return new WaitForEndOfFrame();
				laser.gameObject.SetActive(true);
				//laser.actvieLaser();
				//ShotBullet(bullet, _BulletSpeed, _Angle);
				AutoReleaseBulletGameObject(bullet.gameObject);
				yield return new WaitForSeconds(stopLaser);
				//laser.Reset();
				laser.gameObject.SetActive(value: false);
				bullet.Recycle();
			}
			FinishedShot();
			if (bossAtkPartern != null && bossAtkPartern.offTime > 0)
			{
				yield return new WaitForSeconds(bossAtkPartern.offTime);
			}
			TriggerCallback();
		}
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