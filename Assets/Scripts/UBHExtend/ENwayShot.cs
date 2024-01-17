using System.Collections;
using System.Collections.Generic;
using SpaceShip.Core;
using UnityEditor;
using UnityEngine;
using SerializationUtility = Sirenix.Serialization.SerializationUtility;

[System.Serializable]
public class ENwayShot : UbhBaseShot, ISpreadConfig
{
	
	public int _WayNum = 5;

	[Range(0f, 360f)]
	public float _CenterAngle = 180f;

	[Range(0f, 360f)]
	public float _BetweenAngle = 10f;

	public float _NextLineDelay = 0.1f;

	public GameObject _bigBulletSprite;

	public GameObject _mediumBulletSprite;

	public int upgradeLevel;

	public bool isRightSide;

	public bool isLeftSide;

	public bool ignoreSettingGlobal = false;

	public bool autoDistributeAngle = false;
	public bool randomAngle = false;
    private void Start()
    {
		var settings = GameServiceManager.Instance.atkParternSettings;

		if (!ignoreSettingGlobal)
		{
			_BetweenAngle = settings.spreadAngle;
		}
	}

    public override void Shot()
	{
		StartCoroutine(ShotCoroutine());
	}

	protected virtual IEnumerator ShotCoroutine()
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
			int wayIndex = 0;
			for (int i = 0; i < _BulletNum; i++)
			{
				/*if (_WayNum <= wayIndex)
				{
					wayIndex = 0;
					if (0f < _NextLineDelay)
					{
						yield return StartCoroutine(UbhUtil.WaitForSeconds(_NextLineDelay));
					}
				}*/
				float baseAngle = (_WayNum % 2 != 0) ? _CenterAngle : (_CenterAngle - _BetweenAngle / 2f);
				if (autoDistributeAngle)
				{
					_BetweenAngle = 360f / _BulletNum;
				}
				var angle = UbhUtil.GetShiftedAngle(wayIndex, baseAngle, _BetweenAngle);
                if (isRightSide)
                {
					angle = UbhUtil.GetShiftedAngleRight(wayIndex, baseAngle, _BetweenAngle);
				}

                if (isLeftSide)
                {
					angle = UbhUtil.GetShiftedAngleLeft(wayIndex, baseAngle, _BetweenAngle);
                }

                GameObject prefab;
				if ((upgradeLevel == 4 || upgradeLevel == 7) && angle == 0)
				{
					prefab = _bigBulletSprite;
				} else
                {
					prefab = null;
                }

				if(upgradeLevel == 7 && Mathf.Floor((wayIndex + 1)/2) == Mathf.Floor(upgradeLevel/2))
                {
					prefab = _mediumBulletSprite;
                }

				UbhBullet bullet = GetBullet(base.transform.position, base.transform.rotation, false, prefab);
                
				if (bullet == null)
				{
					break;
				}

				// bullet.GetComponent<DeathCircleBullet>().delayRotate = delayRotate;
				// bullet.GetComponent<DeathCircleBullet>().speedMoveOut = speedMoveOut;
				// bullet.GetComponent<DeathCircleBullet>().speedMoveRotate = speedMoveRotate;
				// bullet.GetComponent<DeathCircleBullet>().centerPoint = transform.position;
				if (randomAngle)
				{
					angle = Random.Range(-70f, 70f);
				}
				ShotBullet(angle: angle, bullet: bullet, speed: _BulletSpeed);
				AutoReleaseBulletGameObject(bullet.gameObject);
				wayIndex++;
			}
			FinishedShot();
			if (bossAtkPartern != null && bossAtkPartern.offTime > 0)
			{
				yield return new WaitForSeconds(bossAtkPartern.offTime);
			}
			TriggerCallback();
		}
	}


    public void UpdateShiftAngle(float value)
    {
		_BetweenAngle = value;
	}

    public void UpdateWayNum(int numb,bool alsoBulletNum = false)
    {
		_WayNum = numb;
		if (alsoBulletNum)
		{
			_BulletNum = _WayNum;
		}
    }

    public int GetCurrentWayNum()
    {
	    return _WayNum;
    }

    public float GetCurrentShiftAngle()
    {
	    return _BetweenAngle;
    }

}
