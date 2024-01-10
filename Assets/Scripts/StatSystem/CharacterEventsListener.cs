using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterEventsListener : MonoBehaviour, ICharacterEventsListener
{
    public CharacterEvents characterEvents;
    public CharacterStatComponent charStats;
    public DamageEffectManager damageEffectManager;

    protected virtual void OnEnable()
    {
        characterEvents.actionSpawned += OnSpawned;
        characterEvents.actionAttacking += OnAttacking;
        characterEvents.actionMoving += OnMoving;
        characterEvents.actionStopped += OnStopped;
        characterEvents.actionHit += OnHit;
        characterEvents.actionDied += OnDied;
        characterEvents.actionDestroy += OnDestroy;
        if(damageEffectManager != null && damageEffectManager.enabled)
        {
            damageEffectManager.actionOnCorrosive += OnCorrosive;
            damageEffectManager.actionOnRadiant += OnRadiant;
        }
    }

    protected virtual void OnDisable()
    {
        characterEvents.actionSpawned -= OnSpawned;
        characterEvents.actionAttacking -= OnAttacking;
        characterEvents.actionMoving -= OnMoving;
        characterEvents.actionStopped -= OnStopped;
        characterEvents.actionHit -= OnHit;
        characterEvents.actionDied -= OnDied;
        characterEvents.actionDestroy -= OnDestroy;
        if(damageEffectManager != null && damageEffectManager.enabled)
        {
            damageEffectManager.actionOnCorrosive -= OnCorrosive;
            damageEffectManager.actionOnRadiant -= OnRadiant;
        }        
    }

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

    public void OnCorrosive(CharacterStatComponent source, Vector3 pos)
    {
        charStats.EventTriggered(ActionCanSub.OnCorrosive);
    }

    public void OnRadiant(CharacterStatComponent source, Vector3 pos)
    {
        charStats.EventTriggered(ActionCanSub.OnRadiant);
    }
}
