using System;
using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityExtensions.Tween;

namespace SpaceShip.Core
{
    [DisallowMultipleComponent]
    public class CharacterStatComponentAgent : CharacterStatComponent
    {
        public CharacterStatComponent parentCharacterStatComponent;

        public List<StatModifier> statModifiers = new List<StatModifier>();

        private Dictionary<int, CharacterStat> stats = new();

        public override IAlignmentProvider alignmentProvider
        {
            get { return parentCharacterStatComponent?.alignmentProvider; }
        }

        // public new IAlignmentProvider alignmentProvider
        // {
        //     get
        //     {
        //         return _parentCharacterStatComponent?.alignmentProvider;
        //     }
        // }
        private void Awake()
        {
            // RegisterOwnerAgent();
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


#if UNITY_EDITOR
        private void OnValidate()
        {
            if (GetComponents<IDamager>().Length == 0)
            {
                Debug.LogError(
                    $"GameObject [{LogicUtils.GetGameObjectPath(gameObject)}] Component type [IDamager] Is Required",
                    gameObject);
                // EditorUtility.DisplayDialog("Component Required",$"GameObject [{LogicUtils.GetGameObjectPath(gameObject)}] Component type [IDamager] Is Required","OK");
            }
        }
#endif

        protected override void OnEnable()
        {
            base.OnEnable();
            RegisterOwnerAgent();
        }

        private void RegisterOwnerAgent()
        {
            var iDamager = GetComponent<IDamager>();
            if (iDamager == null)
            {
                enabled = false;
                return;
            }

            var originOwner = iDamager.GetOwner();

            SetParent(originOwner);
            iDamager.SetOwner(this);
        }

        private void AddStatModRuntime(StatModifier mod)
        {
            if (!stats.ContainsKey((int)mod.statType))
            {
                stats.Add((int)mod.statType, new CharacterStat());
            }

            stats[(int)mod.statType].AddModifier(mod);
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
                stats[(int)mod.statType].RemoveModifier(mod);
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
                    stats[(int)mod.statType].RemoveModifier(mod);
                }
            }
        }

        public void SetParent(CharacterStatComponent parent)
        {
            if (parent == this)
            {
                // Debug.LogWarning("Parent CharacterStatComponentAgent should not is self");
                return;
            }

            if (parentCharacterStatComponent != null && parent == parentCharacterStatComponent)
            {
                return;
            }
            // if (parent != null && parent.gameObject == this.gameObject)
            // {
            //     Debug.LogError("Parent CharacterStatComponentAgent should not on same game object");
            //     return;
            // }

            if (parent != null)
            {
                parent.UnRegisterOnEndLife(OnParentEndLife);
                parent.OnStatChanged -= OnParentStatChanged;
            }

            parentCharacterStatComponent = parent;
            if (parent != null)
            {
                parent.RegisterOnEndLife(OnParentEndLife);
                parent.OnStatChanged += OnParentStatChanged;
            }
        }

        private void OnParentStatChanged(StatType stat)
        {
            OnStatChanged?.Invoke(stat);
        }

        private void OnParentEndLife()
        {
            OnEndLife?.Invoke();
        }

        public override void AddBuff(List<StatModifier> statModifiers)
        {
            parentCharacterStatComponent.AddBuff(statModifiers);
        }

        public override void RemoveBuff(List<StatModifier> statModifiers)
        {
            parentCharacterStatComponent.RemoveBuff(statModifiers);
        }

        public override void RemoveAllBuff(StatType statType = StatType.none)
        {
            parentCharacterStatComponent.RemoveAllBuff(statType);
        }

        public override void AddBuff(StatModifier modifier)
        {
            parentCharacterStatComponent.AddBuff(modifier);
        }

        public override void RemoveBuff(StatModifier modifier)
        {
            parentCharacterStatComponent.RemoveBuff(modifier);
        }

        public override void EventTriggered(ActionCanSub actionTrigger)
        {
            parentCharacterStatComponent.EventTriggered(actionTrigger);
        }

        public override float GetStatValue(StatType statType)
        {
            var value = parentCharacterStatComponent?.GetStatValue(statType) ?? 0f;
            if (stats.TryGetValue((int)statType, out var mod))
            {
                mod.baseValue = value;
                // Debug.Log($"CharacterStatComponentAgent Alter Stats from {value} to {mod.Value}");
                return mod.Value;
            }

            return value;
        }


        public void RaiseEndLife()
        {
            OnEndLife?.Invoke();
        }

        public override CharacterStatComponent GetRoot()
        {
            return parentCharacterStatComponent?.GetRoot() ?? this;
        }

        public override string GetID()
        {
            if (string.IsNullOrWhiteSpace(id) && parentCharacterStatComponent != null)
            {
                return parentCharacterStatComponent.GetID();
            }

            return base.GetID();
        }
    }
}