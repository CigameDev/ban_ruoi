using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterEvents : MonoBehaviour
{
    public event Action actionSpawned;

    public event Action actionHit;

    public event Action actionDied;

    public event Action actionDestroy;

    public event Action actionMoving;

    public event Action actionStopped;

    public event Action actionAttacking;

    public event Action actionOnCorrosive;

    public event Action actionOnRadiant;

    public event Action actionOnFrozen;

    public event Action actionOnUnFrozen;

    // Start is called before the first frame update
    void Start()
    {

    }

    public void ActionSpawned()
    {
        actionSpawned?.Invoke();
    }

    public void ActionHit()
    {
        actionHit?.Invoke();
    }

    public void ActionDied()
    {
        actionDied?.Invoke();
    }

    public void ActionDestroy()
    {
        actionDestroy?.Invoke();
    }

    public void ActionMoving()
    {
        actionMoving?.Invoke();
    }

    public void ActionStopped()
    {
        actionStopped?.Invoke();
    }

    public void ActionAttacking()
    {
        actionAttacking?.Invoke();
    }

    public void ActionOnCorrosive()
    {
        actionOnCorrosive?.Invoke();
    }

    public void ActionOnRadiant()
    {
        actionOnRadiant?.Invoke();
    }

    public void ActionOnFrozen()
    {
        actionOnFrozen?.Invoke();
    }

    public void ActionOnUnFrozen()
    {
        actionOnUnFrozen?.Invoke();
    }
}
