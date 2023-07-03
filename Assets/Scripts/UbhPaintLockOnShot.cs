using UnityEngine;

[AddComponentMenu("UniBulletHell/Shot Pattern/Paint Shot (Lock On)")]
public class UbhPaintLockOnShot : UbhPaintShot
{
	public bool _SetTargetFromTag = true;

	public string _TargetTagName = "Player";

	public Transform _TargetTransform;

	protected override void Awake()
	{
		base.Awake();
	}

	public override void Shot()
	{
		if (!_Shooting)
		{
			if (_TargetTransform == null && _SetTargetFromTag)
			{
				_TargetTransform = UbhUtil.GetTransformFromTagName(_TargetTagName);
			}
			if (_TargetTransform == null)
			{
				UnityEngine.Debug.LogWarning("Cannot shot because TargetTransform is not set.");
				return;
			}
			_PaintCenterAngle = UbhUtil.GetAngleFromTwoPosition(base.transform, _TargetTransform, base.ShotCtrl._AxisMove);
			base.Shot();
		}
	}
}
