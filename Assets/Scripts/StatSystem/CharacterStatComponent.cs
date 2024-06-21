using MEC;
using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

public class CharacterStatComponent : MonoBehaviour
{
    protected UnitType unitType = UnitType.Unknown;

    public virtual void SetUnitType(UnitType type)
    {
        var oldUnitType = unitType;
        unitType = type;
        OnUnitTypeChanged?.Invoke(oldUnitType);
    }

    public virtual UnitType GetUnityType()
    {
        return unitType;
    }

    [InlineEditor]
    public StatSO statSettings;

    public Dictionary<int, CharacterStat> stats = new();

    protected Dictionary<int, ScriptableBuff> listApplyBuffs = new();

    protected Dictionary<int, ScriptableBuff> listRemoveBuffs = new();

    protected Dictionary<string, CoroutineHandle> listBuffRunning = new();

    protected Dictionary<string, CoroutineHandle> listBuffStacking = new();

    public List<StatModifier> statModifiers = new List<StatModifier>();

    public UnityAction<StatType> OnStatChanged; //stat type all mean refresh
    public UnityAction<UnitType> OnUnitTypeChanged; //stat type all mean refresh

    public bool raiseEndLife;

    public Action OnEndLife;

    public string id;

    public virtual void RegisterOnEndLife(Action action)
    {
        OnEndLife -= action;
        OnEndLife += action;
    }

    public virtual void UnRegisterOnEndLife(Action action)
    {
        OnEndLife -= action;
    }


    /// <summary>
    /// The alignment of the damager
    /// </summary>
    public SerializableIAlignmentProvider alignment;

    /// <summary>
    /// Gets the alignment of the damager
    /// </summary>
    public virtual IAlignmentProvider alignmentProvider
    {
        get { return statSettings.alignment != null ? statSettings.alignment.GetInterface() : null; }
    }

    private bool _isInit;

    private void Awake()
    {
        CheckAndInit();
        foreach (var v in GetComponentsInChildren<IDamager>())
        {
            v.SetOwner(this);
        }
    }

    protected virtual void CheckAndInit()
    {
        if (_isInit) return;
        _isInit = true;
        _skipRaiseChanged = true;
        CharacterStatInit();
        LoadModified();
        _skipRaiseChanged = false;
        RaiseStatChangedEvent(StatType.all);
    }

    public void ForceRefresh()
    {
        _isInit = false;
        CheckAndInit();
    }

    protected void LoadModified()
    {
        if (statSettings != null && statSettings.statModifiers != null)
        {
            foreach (var mod in statSettings.statModifiers)
            {
                AddStatModRuntime(mod.Clone());
            }
        }

        foreach (var mod in statModifiers)
        {
            AddStatModRuntime(mod);
        }
    }

    public virtual void CharacterStatInit()
    {
        if (statSettings == null)
        {
            return;
        }

        stats.Clear();
        foreach (SingleStatData stat in statSettings.listStats)
        {
            stats[(int)stat.statType] = new CharacterStat();
            stats[(int)stat.statType].baseValue = stat.baseValue;
            stats[(int)stat.statType]
                .AddModifiers(
                    statSettings.statModifiers.Where(x =>
                        x.statType == stat.statType)); //read mod default from so settings
        }

        listApplyBuffs.Clear();
        listRemoveBuffs.Clear();
        foreach (ScriptableBuff buff in statSettings.listBuffs)
        {
            listApplyBuffs[(int)buff.applyEvent] = buff;
            listRemoveBuffs[(int)buff.endEvent] = buff;
        }

        alignment = statSettings.alignment;
    }

    protected virtual void OnEnable()
    {
    }

    protected virtual void OnDisable()
    {
        if (raiseEndLife)
        {
            OnEndLife?.Invoke();
        }

        OnEndLife = null;
        foreach (var buffCoroutine in listBuffRunning)
        {
            Timing.KillCoroutines(buffCoroutine.Value);
        }
    }

    protected virtual void AddStatModRuntime(StatModifier mod)
    {
        if (!stats.ContainsKey((int)mod.statType))
        {
            stats.Add((int)mod.statType, new CharacterStat());
        }

        stats[(int)mod.statType].AddModifier(mod);
        RaiseStatChangedEvent(mod.statType);
    }

    protected virtual void RemoveStatModRuntime(StatModifier mod)
    {
        if (stats.ContainsKey((int)mod.statType))
        {
            stats[(int)mod.statType].RemoveModifier(mod);
            RaiseStatChangedEvent(mod.statType);
        }
    }

    protected bool _skipRaiseChanged;

    protected void RaiseStatChangedEvent(StatType statType)
    {
        if (_skipRaiseChanged) return;
        OnStatChanged?.Invoke(statType);
    }

    public virtual void AddBuff(List<StatModifier> statModifiers)
    {
        for (int i = 0; i < statModifiers.Count; i++)
        {
            StatModifier mod = statModifiers[i];
            AddStatModRuntime(mod);
        }
    }

    public virtual void RemoveBuff(List<StatModifier> statModifiers)
    {
        for (int i = 0; i < statModifiers.Count; i++)
        {
            StatModifier mod = statModifiers[i];
            RemoveStatModRuntime(mod);
        }
    }

    public virtual void RemoveAllBuff(StatType statType = StatType.none)
    {
        if (statType != StatType.none)
        {
            if (stats.ContainsKey((int)statType))
            {
                stats[(int)statType].ClearAllModifiers();
                RaiseStatChangedEvent(statType);
            }
        }
        else
        {
            foreach (KeyValuePair<int, CharacterStat> stat in stats)
            {
                stat.Value.ClearAllModifiers();
                RaiseStatChangedEvent(statType);
            }
        }
    }

    public virtual void AddBuff(StatModifier modifier)
    {
        if (stats.ContainsKey((int)modifier.statType))
        {
            AddStatModRuntime(modifier);
            // stats[(int)modifier.statType].AddModifier(modifier);
        }
    }

    public virtual void RemoveBuff(StatModifier modifier)
    {
        RemoveStatModRuntime(modifier);
    }

    public virtual void EventTriggered(ActionCanSub actionTrigger)
    {
        /*if (listApplyBuffs.ContainsKey((int)actionTrigger))
        {
            var buff = listApplyBuffs[(int)actionTrigger];
            if (!buff.canStacked)
            {
                RemoveBuff(buff.statModifiers);
            }
            AddBuff(buff.statModifiers);

            CheckForRemove(buff);
        }
        if (listRemoveBuffs.ContainsKey((int)actionTrigger))
        {
            RemoveBuff(listRemoveBuffs[(int)actionTrigger].statModifiers);
        }*/
    }

    private void CheckForRemove(ScriptableBuff buff)
    {
        if (buff.duration > 0)
        {
            if (!listBuffRunning.ContainsKey(buff.name))
            {
                listBuffRunning[buff.name] = Timing.RunCoroutine(_RemoveBuff(buff), Segment.Update, buff.name);
            }
            else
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
        }
        else
        {
            Timing.KillCoroutines(buff.name);
            RemoveBuff(buff.statModifiers);
            AddBuff(buff.statModifiers);
            Timing.RunCoroutine(_RemoveBuff(buff), Segment.Update, buff.name);
        }
    }

    private IEnumerator<float> _RemoveBuff(ScriptableBuff buff)
    {
        var duration = buff.duration;
        while (duration > 0)
        {
            yield return Timing.WaitForSeconds(0.2f);
            duration--;
        }

        RemoveBuff(buff.statModifiers);
        listBuffRunning.Remove(buff.name);
    }

    private IEnumerator<float> _StackRun(ScriptableBuff buff)
    {
        yield return Timing.WaitUntilDone(listBuffRunning[buff.name]);
        CheckForRemove(buff);
    }

    public void AddStatModified(StatModifier mod)
    {
        statModifiers.Add(mod);
        AddStatModRuntime(mod);
    }

    public void RemoveStatModified(StatModifier mod)
    {
        statModifiers.Remove(mod);
        if (stats.ContainsKey((int)mod.statType))
        {
            RemoveStatModRuntime(mod);
        }
    }

    public void RemoveStatModified(object source)
    {
        for (int i = statModifiers.Count - 1; i >= 0; i--)
        {
            var mod = statModifiers[i];
            if (mod.Source == source)
            {
                statModifiers.RemoveAt(i);
                RemoveStatModified(mod);
            }
        }
    }

    public virtual float GetStatValue(StatType statType)
    {
        CheckAndInit();
        if (stats.ContainsKey((int)statType))
        {
            return stats[(int)statType].Value;
        }
        else
        {
            return 0f;
        }
    }

    [Button]
    [FoldoutGroup("Dev")]
    private void DebugStatValue(StatType statType)
    {
        Debug.Log($"Value {statType} is {GetStatValue(statType)}");
    }

    [Button]
    [FoldoutGroup("Dev")]
    public void ForceRaiseEndLife()
    {
        OnEndLife?.Invoke();
    }

    public virtual CharacterStatComponent GetRoot()
    {
        return this;
    }

    public virtual string GetID()
    {
        return id;
    }

    [Button]
    [FoldoutGroup("Dev")]
    private void RemoveModAtIndex(int index)
    {
        if (statModifiers.Count > index)
        {
            RemoveStatModRuntime(statModifiers[index]);
        }
    }

    [Button]
    [FoldoutGroup("Dev")]
    private void AddModAtIndex(int index)
    {
        if (statModifiers.Count > index)
        {
            RemoveStatModRuntime(statModifiers[index]);
            AddStatModRuntime(statModifiers[index]);
        }
    }

    [Button]
    [FoldoutGroup("Dev")]
    private void LogAllCurrentStats()
    {
        foreach (var s in stats)
        {
            Debug.Log($"Stat {((StatType)s.Key).ToString()} {s.Value.baseValue}");
            foreach (var mod in s.Value.StatModifiers)
            {
                Debug.Log($"Stat Mod {mod.statType} {mod.Type} {mod.Value}");
            }
        }
    }

    [Button]
    [FoldoutGroup("Dev")]
    private void TestTriggerCalculateStats(StatType statType)
    {
        Debug.Log($"Value {statType.ToString()} is {GetStatValue(statType)}");
    }
}

public enum UnitType
{
    Unknown,
    Player,
    EnemyNormal,
    EnemyElite,
    EnemyChampion,
    EnemyBoss,
    EnemyTrap
}