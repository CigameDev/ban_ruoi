using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BaseEnemy : MonoBehaviour
{
    public EnemySettings enemySettings;

    [HideInInspector] public EnemyIdle idleState = new EnemyIdle();

    [HideInInspector] public EnemyAtk atkState = new EnemyAtk();

    [HideInInspector] public EnemyMove moveState = new EnemyMove();

    [HideInInspector] public EnemyFrozen frozenState = new EnemyFrozen();

    [HideInInspector] public EnemyStates checkCurState;

    protected EnemyState currentState;

    // Start is called before the first frame update
    protected virtual void Start()
    {
    }

    void Update()
    {
        if (currentState != null)
        {
            currentState.OnUpdate();
        }
    }

    public void ChangeState(EnemyState newState)
    {
        if (currentState != null)
        {
            currentState.OnExit();
        }
        OnBeforeChangedState?.Invoke(newState.state,newState);
        currentState = newState;
        newState.UpdateState();
        checkCurState = newState.state;
        currentState.OnEnter(this);
    }

    public UnityAction<EnemyStates,EnemyState> OnBeforeChangedState;
    public void ChangeState(EnemyStates state)
    {
        if (currentState != null)
        {
            currentState.OnExit();
        }
        var newState = currentState;
        switch (state)
        {
            case EnemyStates.Idle:
                newState = idleState;
                break;
            case EnemyStates.Atk:
                newState = atkState;
                break;
            case EnemyStates.Move:
                newState = moveState;
                break;
            case EnemyStates.Frozen:
                newState = frozenState;
                break;
        }
        OnBeforeChangedState?.Invoke(state,newState);
        currentState = newState;
        currentState.UpdateState();
        currentState.OnEnter(this);
        checkCurState = state;
    }
}
