using System.Collections;
using UnityEngine;

[AddComponentMenu("UniBulletHell/Shot Pattern/Linear Shot (Lock On)")]
public class UbhLinearLockOnShot : UbhLinearShot
{
	public bool _SetTargetFromTag = true;

	public string _TargetTagName = "Player";

	public Transform _TargetTransform;

	public bool _Aiming;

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
		if (_repeat > 0 && countShot >= _repeat)
		{
			base.ShotCtrl.StopShotRoutine();
			base.TriggerCallback();
			return;
		}
		base.Shot();
		countShot++;
		if (_Aiming)
		{
			StartCoroutine(AimingCoroutine());
		}
	}

	protected virtual void AimTarget()
	{
		if (_TargetTransform == null && _SetTargetFromTag)
		{
			_TargetTransform = UbhUtil.GetTransformFromTagName(_TargetTagName);
		}
		if (_TargetTransform != null)
		{
			_Angle = UbhUtil.GetAngleFromTwoPosition(base.transform, _TargetTransform, base.ShotCtrl._AxisMove);
		}
	}

	protected IEnumerator AimingCoroutine()
	{
		while (_Aiming && _Shooting)
		{
			AimTarget();
			yield return 0;
		}
	}
}
