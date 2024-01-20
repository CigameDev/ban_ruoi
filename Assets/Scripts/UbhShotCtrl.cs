using com.ootii.Messages;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("UniBulletHell/Controller/Shot Controller")]
public class UbhShotCtrl : UbhMonoBehaviour
{
	[Serializable]
	public class ShotInfo
	{
		public UbhBaseShot _ShotObj;

		public float _AfterDelay;
	}

	public UbhUtil.AXIS _AxisMove;

	public bool _StartOnAwake = true;

	public float _StartOnAwakeDelay = 1f;

	public bool _Loop = true;

	public bool _AtRandom;

	public List<ShotInfo> _ShotList = new List<ShotInfo>();

	private bool _Shooting;

	public int weight;

	public PhaseName phase;

	public int atkParternId;

	public BossAtkPartern bossAtkPartern;

	public bool allowShot;

	public bool AllowShot
	{
		get => allowShot;
		set => allowShot = value;
	}

	public bool isEnemy;

	public float power;

	public CharacterStatComponent owner;

	[SerializeField] GameObject muzzleVfx;
	[SerializeField] Transform muzzleSpawnPos;
	private IEnumerator Start()
	{
		if (_StartOnAwake)
		{
			if (0f < _StartOnAwakeDelay)
			{
				yield return StartCoroutine(UbhUtil.WaitForSeconds(_StartOnAwakeDelay));
			}
			StartShotRoutine();
		}
		if (atkParternId < 0)
        {
			allowShot = true;
        }

		owner = UbhUtil.FindInParents<CharacterStatComponent>(gameObject);
	}

	private void OnDisable()
	{
		_Shooting = false;
	}

	public void StartShotRoutine()
	{
		if(owner == null) owner = UbhUtil.FindInParents<CharacterStatComponent>(gameObject);
		StartCoroutine(ShotCoroutine());
	}

	private IEnumerator ShotCoroutine()
	{
		if (_ShotList == null || _ShotList.Count <= 0)
		{
			UnityEngine.Debug.LogWarning("Cannot shot because ShotList is not set.");
			yield break;
		}
		bool enableShot = false;
		for (int i = 0; i < _ShotList.Count; i++)
		{
			if (_ShotList[i]._ShotObj != null)
			{
				enableShot = true;
				break;
			}
		}
		bool enableDelay = false;
		for (int j = 0; j < _ShotList.Count; j++)
		{
			if (0f < _ShotList[j]._AfterDelay)
			{
				enableDelay = true;
				break;
			}
		}
		if (!enableShot || !enableDelay)
		{
			if (!enableShot)
			{
				UnityEngine.Debug.LogWarning("Cannot shot because all ShotObj of ShotList is not set.");
			}
			if (!enableDelay)
			{
				UnityEngine.Debug.LogWarning("Cannot shot because all AfterDelay of ShotList is zero.");
			}
		}
		else
		{
			if (_Shooting)
			{
				yield break;
			}
			_Shooting = true;
			List<ShotInfo> tmpShotInfoList = new List<ShotInfo>(_ShotList);
			int nowIndex = 0;
			while (true)
			{
				if (_AtRandom)
				{
					nowIndex = UnityEngine.Random.Range(0, tmpShotInfoList.Count);
				}
				if (tmpShotInfoList[nowIndex]._ShotObj != null)
				{
					if (GetComponent<Animator>() != null)
					{
						GetComponent<Animator>().SetTrigger("isAnim");
						yield return new WaitForSeconds(0.75f);
					}
					tmpShotInfoList[nowIndex]._ShotObj.SetShotCtrl(this);
					if(!allowShot && bossAtkPartern != null && atkParternId > 0 && !bossAtkPartern.aming)
                    {
						if(nowIndex == 0) MessageDispatcher.SendMessage(this, EventsMessages.ON_BOSS_PRE_SHOOTING, bossAtkPartern, 0f);
						break;
					} else
                    {
						tmpShotInfoList[nowIndex]._ShotObj.Shot();
						//if (isEnemy) Debug.Log($"tmpShotInfoList.Count {tmpShotInfoList.Count} {nowIndex} {allowShot}");
					}
				}
				var bonusAtkSpeed = owner.GetStatValue(StatType.atkSpeed);
				if(bonusAtkSpeed < 1)
                {
					Debug.Log($"bonusAtkSpeed {bonusAtkSpeed}");
                }
				var atkSpeed = tmpShotInfoList[nowIndex]._AfterDelay - (tmpShotInfoList[nowIndex]._AfterDelay * bonusAtkSpeed);
				if (0f < atkSpeed)
				{
					yield return StartCoroutine(UbhUtil.WaitForSeconds(atkSpeed));
					if (muzzleVfx != null)
					{
						muzzleVfx.Spawn(muzzleSpawnPos, muzzleSpawnPos.position);
					}
				}
				if (_AtRandom)
				{
					tmpShotInfoList.RemoveAt(nowIndex);
					if (tmpShotInfoList.Count <= 0)
					{
						if (!_Loop)
						{
							break;
						}
						tmpShotInfoList = new List<ShotInfo>(_ShotList);
					}
				}
				else
				{
					if (!_Loop && tmpShotInfoList.Count - 1 <= nowIndex)
					{
						allowShot = false;
						break;
					}
					nowIndex = (int)Mathf.Repeat((float)nowIndex + 1f, tmpShotInfoList.Count);
				}
			}
			_Shooting = false;
		}
	}

	public void StopShotRoutine()
	{
		StopAllCoroutines();
		_Shooting = false;
	}

	public bool CheckisShooting()
    {
		return _Shooting;

	}
	
	#if UNITY_EDITOR
	public bool gizmoDirection = false;
	private void OnDrawGizmos()
	{
		if (gizmoDirection)
		{
			Gizmos.color=Color.red;
			Gizmos.DrawLine(transform.position,transform.position+(transform.up*1f));
		}
	}
	#endif
}
