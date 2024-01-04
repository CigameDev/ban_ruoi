using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseEnemy : MonoBehaviour
{
    public EnemySettings enemySettings;

    [HideInInspector] public EnemyIdle idleState = new EnemyIdle();

    [HideInInspector] public EnemyAtk atkState = new EnemyAtk();

    [HideInInspector] public EnemyMove moveState = new EnemyMove();

    [HideInInspector] public EnemyStates checkCurState;

    public SpriteRenderer _spriteRenderer;

    private EnemyState currentState;

    // Start is called before the first frame update
    protected virtual void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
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
        currentState = newState;
        newState.UpdateState();
        checkCurState = newState.state;
        currentState.OnEnter(this);
    }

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
        }
        currentState = newState;
        currentState.UpdateState();
        currentState.OnEnter(this);
        checkCurState = state;
    }
}
