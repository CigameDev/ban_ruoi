using com.ootii.Messages;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShotLaserAim : UbhLinearShot
{

	public bool _SetTargetFromTag = true;

	public string _TargetTagName = "Player";

	public Transform _TargetTransform;

	public bool _Aiming;

	public GameObject aimingLine;

	public float aimTime = 0.7f;

	public float lockTime = 0.3f;

	public BossController boss;

	private float frameCount = 0;

	protected override void Awake()
	{
		base.Awake(); 
	}

    private void Start()
    {
		if (bossAtkPartern != null)
		{
			aimTime = bossAtkPartern.shotCtrlSetting.aimTime;
			lockTime = bossAtkPartern.shotCtrlSetting.laserDuration;
		}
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
		if(countShot == 0)
        {
			var boss = UbhUtil.FindInParents<BossController>(gameObject);
			boss.BossMove(true);
		}
		
		//base.Shot(); 
		if (_Aiming)
		{
			
			StartCoroutine(AimingCoroutine());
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
			aimingLine.SetActive(true);
			transform.SetEulerAnglesZ(_Angle);
			if(boss != null)
            {
				var target = Vector3.Lerp(base.transform.position, _TargetTransform.position, frameCount);
				boss.skeBone.transform.position = target;
            }
		}
	}

	private IEnumerator AimingCoroutine()
	{
		MessageDispatcher.SendMessage(this, EventsMessages.ON_BOSS_TARGET_SHOOTING, bossAtkPartern, 0f);
		while (_Aiming && frameCount <= 0.7f)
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
		base.Shot();
		countShot++;
		if (_repeat > 0 && countShot == _repeat)
		{
			base.ShotCtrl.StopShotRoutine();
			aimingLine.SetActive(false);
			base.TriggerCallback();
			return;
		}
	}
}