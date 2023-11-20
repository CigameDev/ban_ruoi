using System.Collections;
using UnityEngine;

[AddComponentMenu("UniBulletHell/Shot Pattern/Spread nWay Shot")]
public class UbhSpreadNwayShot : UbhBaseShot
{
	public int _WayNum = 8;

	[Range(0f, 360f)]
	public float _CenterAngle = 180f;

	[Range(0f, 360f)]
	public float _BetweenAngle = 10f;

	public float _DiffSpeed = 0.5f;

	protected override void Awake()
	{
		base.Awake();
		
	}

    private void Start()
    {
		if (bossAtkPartern != null && bossAtkPartern.id > 0)
		{
			_WayNum = bossAtkPartern.shotCtrlSetting.wayNum > 0? bossAtkPartern.shotCtrlSetting.wayNum: _WayNum;
			_BetweenAngle = bossAtkPartern.shotCtrlSetting.betweenAngle;
		}
	}

    public override void Shot()
	{
		StartCoroutine(ShotCoroutine());
	}

	private IEnumerator ShotCoroutine()
	{
		if (_BulletNum <= 0 || _BulletSpeed <= 0f || _WayNum <= 0)
		{
			UnityEngine.Debug.LogWarning("Cannot shot because BulletNum or BulletSpeed or WayNum is not set.");
		}
		else
		{
			if (_Shooting)
			{
				yield break;
			}
			_Shooting = true;
			int num = 0;
			float num2 = _BulletSpeed;
			for (int i = 0; i < _BulletNum; i++)
			{
				if (_WayNum <= num)
				{
					num = 0;
					for (num2 -= _DiffSpeed; num2 <= 0f; num2 += Mathf.Abs(_DiffSpeed))
					{
					}
				}
				UbhBullet bullet = GetBullet(base.transform.position, base.transform.rotation);
				if (bullet == null)
				{
					break;
				}
				float baseAngle = (_WayNum % 2 != 0) ? _CenterAngle : (_CenterAngle - _BetweenAngle / 2f);
				float shiftedAngle = UbhUtil.GetShiftedAngle(num, baseAngle, _BetweenAngle);
				ShotBullet(bullet, num2, shiftedAngle);
				AutoReleaseBulletGameObject(bullet.gameObject);
				num++;
			}
			
			FinishedShot();
			if (bossAtkPartern != null && bossAtkPartern.offTime > 0)
			{
				yield return new WaitForSeconds(bossAtkPartern.offTime);
			}
			TriggerCallback();
		}
	}
}
