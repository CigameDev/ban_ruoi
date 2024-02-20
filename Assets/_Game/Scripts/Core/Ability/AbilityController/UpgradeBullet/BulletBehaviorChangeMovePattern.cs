using System.Collections;
using System.Collections.Generic;
using Sirenix.Serialization;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class BulletBehaviorChangeMovePattern : BaseBulletBehavior<BulletBehaviorChangeMovePattern>
	{
	    [SerializeReference] public IMoveCtrl moveCtrl;
	    private IMoveCtrl _originMoveCtrl;
	    private ICustomMovePattern _customMovePattern;
	
	    public override void Init(UbhBullet bullet)
	    {
	        base.Init(bullet);
	        if (bullet.TryGetComponent(out _customMovePattern))
	        {
	            _originMoveCtrl = _customMovePattern.GetCurrentMovePattern();
	            _customMovePattern.UpdateMovePattern(moveCtrl.Clone());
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
	        _customMovePattern.UpdateMovePattern(_originMoveCtrl);
	        base.OnDestroy();
	    }
	
	    public override IBulletBehavior Clone()
	    {
	        var clone = (BulletBehaviorChangeMovePattern)base.Clone();
	        clone.moveCtrl = (IMoveCtrl)SerializationUtility.CreateCopy(moveCtrl);
	        return clone;
	    }
	}
	
}