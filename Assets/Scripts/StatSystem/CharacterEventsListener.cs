using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterEventsListener : MonoBehaviour, ICharacterEventsListener
{

    public CharacterStatComponent charStats;

    public void OnSpawned()
    {
        charStats.EventTriggered(ActionCanSub.Spawned);
    }

    public void OnHit()
    {
        charStats.EventTriggered(ActionCanSub.Hit);
    }

    public void OnDied()
    {
        charStats.EventTriggered(ActionCanSub.Died);
    }

    public void OnDestroy()
    {
        charStats.EventTriggered(ActionCanSub.Destroy);
    }

    public void OnMoving()
    {
        charStats.EventTriggered(ActionCanSub.Moving);
    }

    public void OnStopped()
    {
        charStats.EventTriggered(ActionCanSub.Stopped);
    }

    public void OnAttacking()
    {
        charStats.EventTriggered(ActionCanSub.Attacking);
    }

    public void OnCorrosive()
    {
        charStats.EventTriggered(ActionCanSub.OnCorrosive);
    }

    public void OnRadiant()
    {
        charStats.EventTriggered(ActionCanSub.OnRadiant);
    }
}
