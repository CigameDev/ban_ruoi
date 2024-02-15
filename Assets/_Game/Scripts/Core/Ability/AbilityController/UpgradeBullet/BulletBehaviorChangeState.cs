using System.Collections;
using System.Collections.Generic;
using Ilumisoft.VisualStateMachine;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class BulletBehaviorChangeState : BaseBulletBehavior<BulletBehaviorChangeState>
	{
	    public string state;
	    private string _prevState;
	    private StateMachine _stateMachine;
	
	    public override void Init(UbhBullet bullet)
	    {
	        base.Init(bullet);
	        _stateMachine = bullet.stateMachine;
	        _prevState = _stateMachine.CurrentState;
	    }
	
	    protected override void OnActive()
	    {
	        if (!string.IsNullOrWhiteSpace(state))
	        {
	            _stateMachine.ForceEnterState(state);
	        }
	    }
	
	    protected override void OnDeActive()
	    {
	        if (!string.IsNullOrWhiteSpace(_prevState))
	        {
	            _stateMachine.ForceEnterState(_prevState);
	        }
	    }
	
	    public override void OnDestroy()
	    {
	        base.OnDestroy();
	    }
	
	    public override IBulletBehavior Clone()
	    {
	        var clone = (BulletBehaviorChangeState)base.Clone();
	        clone.state = state;
	        return clone;
	    }
	}
}