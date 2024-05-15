using DG.Tweening;
using Spine.Unity.Examples;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ECharge : UbhLinearShot
{

	public bool _SetTargetFromTag = true;

	public string _TargetTagName = "Player";

	public Transform _TargetTransform;

	public Transform _EnemyTransform;

	public bool _Aiming;

	private int countCharge = 0;

	private bool _Charging;

	private bool stillAim;

	public SkeletonGhost skeletonGhost;

	public UnityEvent OnCharge;
	protected override void Awake()
	{
		base.Awake();
		EnemyController boss = UbhUtil.FindInParents<EnemyController>(gameObject);
		_EnemyTransform = boss.transform;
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
			_Angle = UbhUtil.GetAngleFromTwoPosition(_EnemyTransform, _TargetTransform, base.ShotCtrl._AxisMove);

			_EnemyTransform.SetEulerAnglesZ(_Angle - 180);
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
		LoadSkeletonGhost();
		skeletonGhost.enabled = true;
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
			OnCharge?.Invoke();
			StartCoroutine(ShotBoss(boss.transform, _BulletSpeed, _Angle));
			FinishedShot();
		}
	}

	private IEnumerator ShotBoss(Transform trans, float speed, float angle, float distance = 18f)
	{
		//trans.SetEulerAnglesZ(angle - 180);
		var originalPos = trans.position;
	
		var cam = Camera.main;
		if (Mathf.Abs(originalPos.x) > cam.orthographicSize/2 || Mathf.Abs(originalPos.y) > cam.orthographicSize)
        {
			while (Vector3.Distance(originalPos, trans.position) < 
			       Mathf.Sqrt(Mathf.Pow(cam.orthographicSize, 2) + Mathf.Pow(cam.orthographicSize * 2, 2)) + 2 * cam.orthographicSize)
			{
				if (!_Charging) yield break;
				trans.position += -trans.up.normalized * speed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;

				yield return 0;
			}
		} else
        {
			while (Mathf.Abs(trans.position.x) < cam.orthographicSize && Mathf.Abs(trans.position.y) < 2* cam.orthographicSize)
			{
				if (!_Charging) yield break;
				trans.position += -trans.up.normalized * speed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;

				yield return 0;
			}
		}
		skeletonGhost.enabled = false;
	}

	private void LoadSkeletonGhost()
    {
		if (skeletonGhost == null) skeletonGhost = UbhUtil.FindInParents<SkeletonGhost>(gameObject);
    }
}
