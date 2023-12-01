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
			//boss.BossMove(true);
			aimingLine.SetActive(false);
			
			_Shooting = false;
			_Charging = false;
			base.TriggerCallback();
			return;
        }
		if (_Aiming)
		{
			aimingLine.SetActive(true);
			StartCoroutine(AimingCoroutine());
		}
	}

	private void AimTarget()
	{
		if (_TargetTransform == null && _SetTargetFromTag)
		{
			_TargetTransform = UbhUtil.GetTransformFromTagName(_TargetTagName);
		}
		if (_TargetTransform != null)
		{
			_Angle = UbhUtil.GetAngleFromTwoPosition(base.transform, _TargetTransform, base.ShotCtrl._AxisMove);
			
			transform.SetEulerAnglesZ(_Angle);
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
		while (_Aiming && stillAim)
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

	private IEnumerator ShotBoss(Transform trans, float speed, float angle, float distance = 18f)
	{
		trans.SetEulerAnglesZ(angle - 180);
		var originalPos = trans.position;
		RaycastHit2D[] hits = Physics2D.RaycastAll(trans.position, trans.TransformDirection(Vector3.forward));
		if (hits.Length > 0) distance = 18f;
		foreach(RaycastHit2D hit in hits)
        {
			if (hit.collider != null && hit.collider.gameObject.CompareTag("Edge"))
			{
				distance += Vector3.Distance(hit.point, trans.position) + Camera.main.orthographicSize / 3;
				Debug.Log($"distance {distance} {hits.Length}");
			}
		}

		while (Vector3.Distance(trans.position, originalPos) < distance)
		{
			if (!_Charging) yield break;
			trans.position += -trans.up.normalized * speed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;

			yield return 0;
		}
	}
}
