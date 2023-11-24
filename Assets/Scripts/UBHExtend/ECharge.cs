using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ECharge : UbhLinearShot
{

	public bool _SetTargetFromTag = true;

	public string _TargetTagName = "Player";

	public Transform _TargetTransform;

	public Transform _EnemyTransform;

	public bool _Aiming;

	public GameObject aimingLine;

	private int countCharge = 0;

	private bool _Charging;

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
		AimTarget();
		if (_TargetTransform == null)
		{
			UnityEngine.Debug.LogWarning("Cannot shot because TargetTransform is not set.");
			return;
		}
		//base.Shot(); 
		if(_repeat > 1 && countShot == _repeat)
        {
			base.ShotCtrl.StopShotRoutine();
			BossController boss = _EnemyTransform.GetComponent<BossController>();
			boss.BossMove(true);
			aimingLine.SetActive(false);
			
			_Shooting = false;
			_Charging = false;
			base.TriggerCallback();
			return;
        }
		if (_Aiming)
		{
			StartCoroutine(AimingCoroutine());
		}
	}

	private void AimTarget()
	{
		Debug.Log("Aiming target");
		if (_TargetTransform == null && _SetTargetFromTag)
		{
			_TargetTransform = UbhUtil.GetTransformFromTagName(_TargetTagName);
		}
		if (_TargetTransform != null)
		{
			_Angle = UbhUtil.GetAngleFromTwoPosition(base.transform, _TargetTransform, base.ShotCtrl._AxisMove);
			aimingLine.SetActive(true);
			transform.SetEulerAnglesZ(_Angle);
		}
	}

	public override void StartAiming()
	{
		base.StartAiming();
		Shot();
	}

	public override void StopAiming()
	{
		base.StopAiming();
		StopCoroutine(AimingCoroutine());
		aimingLine.SetActive(false);
	}

    public override void ShootAfterAim()
    {
        base.ShootAfterAim();
		Charge();
	}

    private IEnumerator AimingCoroutine()
	{
		float selfFrameCnt = 0;
		while (_Aiming && selfFrameCnt <= 0.7f)
		{
			AimTarget();
			selfFrameCnt += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
			yield return 0;
		}
		yield return new WaitForSeconds(0.3f);
		
	}

	private void Charge()
    {
		StartCoroutine(ChargeCoroutine());
		countShot++;
	}

	private IEnumerator ChargeCoroutine()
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
			_Charging = true;
			EnemyController boss = UbhUtil.FindInParents<EnemyController>(gameObject);
			_EnemyTransform = boss.transform;
			if (boss == null)
			{
				yield break;
			}
			StartCoroutine(ShotBoss(boss.transform, _BulletSpeed, _Angle));
			FinishedShot();
		}
	}

	private IEnumerator ShotBoss(Transform trans, float speed, float angle, float distance = 12f)
	{
		trans.SetEulerAnglesZ(angle - 180);
		var originalPos = trans.position;
		while (Vector3.Distance(trans.position, originalPos) < distance)
		{
			if (!_Charging) yield break;
			trans.position += -trans.up.normalized * speed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;

			yield return 0;
		}
	}
}
