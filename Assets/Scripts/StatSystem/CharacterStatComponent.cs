using MEC;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStatComponent : MonoBehaviour, ICharacterEventsListener
{
    public StatSO statSettings;

    public CharacterEvents characterEvents;

    public Dictionary<int, CharacterStat> stats = new();

    protected Dictionary<int, ScriptableBuff> listApplyBuffs = new();

    protected Dictionary<int, ScriptableBuff> listRemoveBuffs = new();

    protected Dictionary<string, CoroutineHandle> listBuffRunning = new();

    protected Dictionary<string, CoroutineHandle> listBuffStacking = new();

    private void Awake()
    {
        foreach(SingleStatData stat in statSettings.listStats)
        {
            stats[(int)stat.statType] = new CharacterStat();
            stats[(int)stat.statType].baseValue = stat.baseValue;
        }

        foreach(ScriptableBuff buff in statSettings.listBuffs)
        {
            listApplyBuffs[(int)buff.applyEvent] = buff;
            listRemoveBuffs[(int)buff.endEvent] = buff;
        }
    }

    protected virtual void OnEnable()
    {
        characterEvents.actionSpawned += OnSpawned;
        characterEvents.actionAttacking += OnAttacking;
        characterEvents.actionMoving += OnMoving;
        characterEvents.actionStopped += OnStopped;
        characterEvents.actionHit += OnHit;
        characterEvents.actionDied += OnDied;
        characterEvents.actionDestroy += OnDestroy;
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
        Timing.KillCoroutines();
    }

    public void AddBuff(List<StatModifier> statModifiers)
    {
        for (int i = 0; i < statModifiers.Count; i++)
        {
            StatModifier mod = statModifiers[i];
            if (stats.ContainsKey((int)mod.statType)) stats[(int)mod.statType].AddModifier(mod);
        }
    }

    public void RemoveBuff(List<StatModifier> statModifiers)
    {
        for (int i = 0; i < statModifiers.Count; i++)
        {
            StatModifier mod = statModifiers[i];
            if (stats.ContainsKey((int)mod.statType)) stats[(int)mod.statType].RemoveModifier(mod);
        }
    }

    public void AddBuff(StatModifier modifier)
    {
        if (stats.ContainsKey((int)modifier.statType))
        {
            stats[(int)modifier.statType].AddModifier(modifier);
        }
    }

    public void RemoveBuff(StatModifier modifier)
    {
        if (stats.ContainsKey((int)modifier.statType))
        {
            stats[(int)modifier.statType].RemoveModifier(modifier);
        }
    }

    public void EventTriggered(ActionCanSub actionTrigger)
    {
        if (listApplyBuffs.ContainsKey((int)actionTrigger))
        {
            var buff = listApplyBuffs[(int)actionTrigger];
            AddBuff(buff.statModifiers);
            CheckForRemove(buff);
        }
        if (listRemoveBuffs.ContainsKey((int)actionTrigger))
        {
            RemoveBuff(listRemoveBuffs[(int)actionTrigger].statModifiers);
        }
    }

    private void CheckForRemove(ScriptableBuff buff)
    {
        if(buff.duration > 0)
        {
            if (!listBuffRunning.ContainsKey(buff.name))
            {
                listBuffRunning[buff.name] = Timing.RunCoroutine(_RemoveBuff(buff), buff.name);
            } else
            {
                CheckBuffStack(buff);
            }
        }
    }

    private void CheckBuffStack(ScriptableBuff buff)
    {
        if (buff.canStacked)
        {
            if (listBuffStacking.ContainsKey(buff.name)) Timing.KillCoroutines(listBuffStacking[buff.name]);
            listBuffStacking[buff.name] = Timing.RunCoroutine(_StackRun(buff));
        } else
        {
            Timing.KillCoroutines(buff.name);
            RemoveBuff(buff.statModifiers);
            AddBuff(buff.statModifiers);
            Timing.RunCoroutine(_RemoveBuff(buff), buff.name);
        }
    }

    private IEnumerator<float> _RemoveBuff(ScriptableBuff buff)
    {
        var duration = buff.duration; 
        while(duration > 0)
        {
            duration -= Time.deltaTime;
            yield return Timing.WaitForOneFrame;
        }
        
        RemoveBuff(buff.statModifiers);
        listBuffRunning.Remove(buff.name);
    }

    private IEnumerator<float> _StackRun(ScriptableBuff buff)
    {
        yield return Timing.WaitUntilDone(listBuffRunning[buff.name]);
        CheckForRemove(buff);
    }

    public void OnSpawned()
    {
        EventTriggered(ActionCanSub.Spawned);
    }

    public void OnHit()
    {
        EventTriggered(ActionCanSub.Hit);
    }

    public void OnDied()
    {
        EventTriggered(ActionCanSub.Died);
    }

    public void OnDestroy()
    {
        EventTriggered(ActionCanSub.Destroy);
    }

    public void OnMoving()
    {
        EventTriggered(ActionCanSub.Moving);
    }

    public void OnStopped()
    {
        EventTriggered(ActionCanSub.Stopped);
    }

    public void OnAttacking()
    {
        EventTriggered(ActionCanSub.Attacking);
    }
}
