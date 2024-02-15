using System.Collections;
using System.Collections.Generic;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.Core
{
	
	
	[System.Serializable]
	public class BulletBehaviorDamageChangedImpact : BaseBulletBehavior<BulletBehaviorDamageChangedImpact>
	{
	    public ValueModified valueModified;
	    public int timeApply = 1;
	    private int _countApply = 0;
	    private CharacterStatComponentAgent statHolder;
	    public override void Init(UbhBullet bullet)
	    {
	        base.Init(bullet);
	        _countApply = 0;
	        bullet.OnBulletHitTargetBefore += OnBeforeHit;
	        bullet.OnBulletHitTargetAfter += OnAfterHit;
	    }
	
	    private void OnBeforeHit(IBulletTarget arg0)
	    {
	        _countApply++;
	        if (_countApply > timeApply)
	        {
	            statHolder = LogicUtils.AddBuffStat(_bullet.gameObject, valueModified, StatType.damage, this);
	        }
	    }
	
	    private void OnAfterHit(IBulletTarget target)
	    {
	        // _bullet.power = valueModified.GetValue(_bullet.power);
	        if (_countApply > timeApply)
	        {
	            statHolder.RemoveStatModified(this);;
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
	        _bullet.OnBulletHitTargetBefore -= OnBeforeHit;
	        _bullet.OnBulletHitTargetAfter -= OnAfterHit;
	        if (statHolder != null)
	        {
	            statHolder.RemoveStatModified(this);;
	            statHolder = null;
	        }
	
	        base.OnDestroy();
	    }
	
	    public override IBulletBehavior Clone()
	    {
	        var clone = (BulletBehaviorDamageChangedImpact)base.Clone();
	        clone.valueModified = valueModified.Clone();
	        clone.timeApply = timeApply;
	        return clone;
	    }
	}
}