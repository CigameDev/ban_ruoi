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
	    private bool CanActive => _stateMachine != null;
	
	    public override void Init(UbhBullet bullet)
	    {
	        base.Init(bullet);
	        _stateMachine = bullet.stateMachine;
	        if (_stateMachine != null)
	        {
		        _prevState = _stateMachine.CurrentState;
	        }
	        else
	        {
		        #if UNITY_EDITOR
		        Debug.LogWarning("BulletBehaviorChangeState Required Bullet has state machine");
		        #endif
	        }
	    }
	
	    protected override void OnActive()
	    {
		    if(!CanActive) return;
		    if (useTrigger) _stateMachine.TriggerByLabel(state);
		    else
		    {
			    // Debug.Log($"bullet {_bullet.GetInstanceID()} change state {state}");
			    _stateMachine.ForceEnterState(state);
		    }
	    }
	
	    protected override void OnDeActive()
	    {
		    if(!CanActive) return;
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