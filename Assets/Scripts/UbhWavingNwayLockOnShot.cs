using System.Collections;
using UnityEngine;

[AddComponentMenu("UniBulletHell/Shot Pattern/Waving nWay Shot (Lock On)")]
public class UbhWavingNwayLockOnShot : UbhWavingNwayShot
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
		base.Shot();
		if (_Aiming)
		{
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
			_WaveCenterAngle = UbhUtil.GetAngleFromTwoPosition(base.transform, _TargetTransform, base.ShotCtrl._AxisMove);
		}
	}

	private IEnumerator AimingCoroutine()
	{
		while (_Aiming && _Shooting)
		{
			AimTarget();
			yield return 0;
		}
	}
}
