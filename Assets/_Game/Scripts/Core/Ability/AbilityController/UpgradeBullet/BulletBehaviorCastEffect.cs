using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	/// <summary>
	/// bullet cast effect on impact
	/// </summary>
	[System.Serializable]
	public class BulletBehaviorCastEffect : BaseBulletBehavior<BulletBehaviorCastEffect>
	{
	    public WeaponEffect effectApply;
	    public bool isBeforeDmg = false;
	    public float applyRate = 1f;
	
	    public override void Init(UbhBullet bullet)
	    {
	        base.Init(bullet);
	        if (isBeforeDmg)
	        {
	            bullet.OnBulletHitTargetBefore += OnTriggerCastEffect;
	        }
	        else
	        {
	            bullet.OnBulletHitTargetAfter += OnTriggerCastEffect;
	        }
	    }
	
	    private void OnTriggerCastEffect(IBulletTarget target)
	    {
	        if (applyRate < Random.Range(0f, 1f)) return;
	        if (target is EnemyController ec)
	        {
	            // ec.TakeEffect(effectApply);
	        }
	    }
	
	    protected override void OnActive()
	    {
	    }
	
	    protected override void OnDeActive()
	    {
	    }
	
	    public override void OnDestroy()
	    {
	        if (isBeforeDmg)
	        {
	            _bullet.OnBulletHitTargetBefore -= OnTriggerCastEffect;
	        }
	        else
	        {
	            _bullet.OnBulletHitTargetAfter -= OnTriggerCastEffect;
	        }
	
	        base.OnDestroy();
	    }
	
	    public override IBulletBehavior Clone()
	    {
	        var clone = (BulletBehaviorCastEffect)base.Clone();
	        clone.effectApply = effectApply;
	        clone.isBeforeDmg = isBeforeDmg;
	        clone.applyRate = applyRate;
	        return clone;
	    }
	}
}