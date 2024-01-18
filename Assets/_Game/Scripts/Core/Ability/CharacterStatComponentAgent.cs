using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    public class CharacterStatComponentAgent : CharacterStatComponent
    {
        private CharacterStatComponent _parentCharacterStatComponent;

        public List<StatModifier> statModifiers = new List<StatModifier>();

        private Dictionary<int, CharacterStat> stats = new();

        private void Awake()
        {
            foreach (var mod  in statModifiers)
            {
                if (!stats.ContainsKey((int)mod.statType))
                {
                    stats.Add((int)mod.statType,new CharacterStat());
                }
                stats[(int)mod.statType].AddModifier(mod);
            }
        }

        public void SetParent(CharacterStatComponent parent)
        {
            _parentCharacterStatComponent = parent;
        }

        public new void AddBuff(List<StatModifier> statModifiers)
        {
            _parentCharacterStatComponent.AddBuff(statModifiers);
        }

        public new void RemoveBuff(List<StatModifier> statModifiers)
        {
            _parentCharacterStatComponent.RemoveBuff(statModifiers);
        }

        public new void RemoveAllBuff(StatType statType = StatType.none)
        {
            _parentCharacterStatComponent.RemoveAllBuff(statType);
        }

        public new void AddBuff(StatModifier modifier)
        {
            _parentCharacterStatComponent.AddBuff(modifier);
        }

        public new void RemoveBuff(StatModifier modifier)
        {
            _parentCharacterStatComponent.RemoveBuff(modifier);
        }

        public new void EventTriggered(ActionCanSub actionTrigger)
        {
            _parentCharacterStatComponent.EventTriggered(actionTrigger);
        }

        public new float GetStatValue(StatType statType)
        {
            var value = _parentCharacterStatComponent.GetStatValue(statType);
            if (stats.TryGetValue((int)statType,out var mod))
            {
                mod.baseValue = value;
                return mod.Value;
            }
            return value;
        }
    }
}