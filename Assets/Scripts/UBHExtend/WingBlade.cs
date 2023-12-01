using com.ootii.Messages;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WingBlade : UbhLinearShot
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

	public bool isRightWing;

	public Bossmini1AnimController bossAnimController;

	private UbhShotCtrl shotCtrl;

	private bool stillAim;

	protected override void Awake()
	{
		base.Awake();
		shotCtrl = base.ShotCtrl;
	}

	private void Start()
	{
		if (bossAtkPartern != null)
		{
			aimTime = bossAtkPartern.shotCtrlSetting.aimTime;
			lockTime = bossAtkPartern.shotCtrlSetting.laserDuration;
		}
		if (boss == null)
		{
			boss = UbhUtil.FindInParents<BossController>(gameObject);
			bossAnimController = boss.GetComponentInChildren<Bossmini1AnimController>();
		}
		if (bossAnimController != null)
		{
			if (!isRightWing)
			{
				transform.SetParent(bossAnimController.wing1Left);
			}
			else
			{
				transform.SetParent(bossAnimController.wing1Right);
			}
			transform.localPosition = Vector3.zero;
		}
	}

    private void OnEnable()
    {
		MessageDispatcher.AddListener(EventsMessages.ON_WING_2_START, OnWing2Start);
    }

    private void OnDestroy()
    {
		MessageDispatcher.RemoveListener(EventsMessages.ON_WING_2_START, OnWing2Start);
	}

    public override void Shot()
	{
		if (_Shooting)
		{
			return;
		}
		if (_repeat > 0 && countShot == _repeat)
		{
			countShot = 0;
		}
		if (boss == null) boss = UbhUtil.FindInParents<BossController>(gameObject);
		frameCount = 0;
		AimTarget();
		if (_TargetTransform == null)
		{
			UnityEngine.Debug.LogWarning("Cannot shot because TargetTransform is not set.");
			return;
		}
		if (countShot == 0)
		{
			var boss = UbhUtil.FindInParents<BossController>(gameObject);
			//boss.BossMove(true);
			if (bossAnimController != null)
			{
				if (!isRightWing)
				{
					transform.SetParent(bossAnimController.wing1Left);
				}
				else
				{
					transform.SetParent(bossAnimController.wing1Right);
				}
				transform.localPosition = Vector3.zero;
			}
		}
		
		//base.Shot(); 
		if (_Aiming)
		{

			StartCoroutine(AimingCoroutine());
		}
	}

	public override void StartAiming()
	{
		//base.StartAiming();
		stillAim = true;
		aimingLine.SetActive(true);
		Shot();
	}

	public override void StopAiming()
	{
		//base.StopAiming();
		stillAim = false;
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
			_Angle = UbhUtil.GetAngleFromTwoPosition(base.transform, _TargetTransform, UbhUtil.AXIS.X_AND_Y);
			
			transform.SetEulerAnglesZ(_Angle);
			if (boss != null)
			{
				var target = Vector3.Lerp(base.transform.position, _TargetTransform.position, 1f);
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
		aimingLine.SetActive(false);*/
		//MessageDispatcher.SendMessage(this, EventsMessages.ON_BOSS_START_SHOOTING, bossAtkPartern, 0f);
		//base.Shot();
		
	}

	public override void ShootAfterAim()
	{
		base.Shot();
		countShot++;
	}

	private void OnWing2Start(IMessage message)
    {
		Debug.Log("OnWing2Start");
		
		if (!isRightWing)
		{
			transform.SetParent(bossAnimController.wing2Left);
		}
		else
		{
			transform.SetParent(bossAnimController.wing2Right);
			//ShotCtrl.StartShotRoutine();
		}
		transform.localPosition = Vector3.zero;
		
	}

	public override void DisableAimLine()
    {
		aimingLine.SetActive(false);
    }
}