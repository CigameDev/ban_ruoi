using com.ootii.Messages;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CallMinions : UbhBaseShot
{
	[Range(0f, 360f)]
	public float _Angle = 180f;

	public float _BetweenDelay = 0.1f;

	protected override void Awake()
	{
		base.Awake();
	}

	public override void Shot()
	{
		StartCoroutine(ShotCoroutine());
	}

	private IEnumerator ShotCoroutine()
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
			if (bossAtkPartern != null && bossAtkPartern.id > 0)
			{
				var boss = UbhUtil.FindInParents<BossController>(ShotCtrl.gameObject);
				var hp = (bossAtkPartern.hpMul / 100) * boss.GetMaxHP();
				MessageDispatcher.SendMessage(this,EventsMessages.CALL_MINIONS, hp, 0f);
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