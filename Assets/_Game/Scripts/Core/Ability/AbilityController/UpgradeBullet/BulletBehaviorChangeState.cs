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
	    public string stateExit;
	    public bool useTrigger = false;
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
		    if (useTrigger) _stateMachine.TriggerByLabel(state);
		    else
		    {
			    // Debug.Log($"bullet {_bullet.GetInstanceID()} change state {state}");
			    _stateMachine.ForceEnterState(state);
		    }
	    }
	
	    protected override void OnDeActive()
	    {
		    var stateUse = string.IsNullOrWhiteSpace(stateExit)
			    ? (useTrigger ? state : _prevState)
			    : stateExit;
		    if (useTrigger) _stateMachine.TriggerByLabel(stateUse);
		    else
		    {
			    // Debug.Log($"bullet {_bullet.GetInstanceID()} change state {stateUse}");
			    _stateMachine.ForceEnterState(stateUse);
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
	        clone.stateExit = stateExit;
	        clone.useTrigger = useTrigger;
	        return clone;
	    }
	}
}