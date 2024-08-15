using System;
using System.Collections.Generic;
using System.Linq;
#if UNITY_EDITOR
#endif
using UnityEngine;

namespace SpaceShip.Core
{
    [DisallowMultipleComponent]
    public class CharacterStatComponentAgent : CharacterStatComponent
    {
        [SerializeReference] public List<ICustomHandleStat> customHandleStat;
        public CharacterStatComponent parentCharacterStatComponent;
        private UbhBullet _ubhBullet;
        public bool keepParentDefined;

        public override UnitType GetUnityType()
        {
            var parentUnitType = parentCharacterStatComponent != null
                ? parentCharacterStatComponent.GetUnityType()
                : UnitType.Unknown;
            return parentUnitType != UnitType.Unknown ? parentUnitType : unitType;
        }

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
            CheckAndInit();
            RegisterParentEvent();
            // LoadModified();
            RaiseStatChangedEvent(StatType.all); //raise refresh all stats action
            _ubhBullet = GetComponent<UbhBullet>();
        }

        private void OnDestroy()
        {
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
            InjectBulletBehavior();
        }

        
        private void InjectBulletBehavior()
        {
            if (_ubhBullet == null || statSettings == null || statSettings.bulletBehaviors == null || statSettings.bulletBehaviors.Count == 0) return;
            foreach (var b in statSettings.bulletBehaviors)
            {
                _ubhBullet.AddBulletBehavior(b.Clone());
            }
        }

        private void RegisterOwnerAgent()
        {
            var iDamager = GetComponent<IDamager>();
            if (iDamager == null)
            {
                enabled = false;
                return;
            }

            if (parentCharacterStatComponent == null || !keepParentDefined)
            {
                var originOwner = iDamager.GetOwner();

                SetParent(originOwner);
            }
            iDamager.SetOwner(this);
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
            UnRegisterParentEvent();
            parentCharacterStatComponent = parent;
            RegisterParentEvent();
            RaiseStatChangedEvent(StatType.all); //raise refresh all stats action
        }


        private void RegisterParentEvent()
        {
            if (parentCharacterStatComponent != null)
            {
                SetUnitType(parentCharacterStatComponent.GetUnityType());
                parentCharacterStatComponent.RegisterOnEndLife(OnParentEndLife);
                parentCharacterStatComponent.OnStatChanged += OnParentStatChanged;
                parentCharacterStatComponent.OnUnitTypeChanged += OnParentUnitTypeChanged;
            }
        }

        private void OnParentUnitTypeChanged(UnitType oldUnitType)
        {
            unitType = parentCharacterStatComponent.GetUnityType();
        }

        private void UnRegisterParentEvent()
        {
            if (parentCharacterStatComponent != null)
            {
                parentCharacterStatComponent.UnRegisterOnEndLife(OnParentEndLife);
                parentCharacterStatComponent.OnStatChanged -= OnParentStatChanged;
                parentCharacterStatComponent.OnUnitTypeChanged -= OnParentUnitTypeChanged;
                SetUnitType(UnitType.Unknown);
            }
        }

        private void OnParentStatChanged(StatType stat)
        {
            RaiseStatChangedEvent(stat);
        }

        private void OnParentEndLife()
        {
            OnEndLife?.Invoke();
        }


        public override void EventTriggered(ActionCanSub actionTrigger)
        {
            parentCharacterStatComponent.EventTriggered(actionTrigger);
        }

        public bool IsSkipCustomHandle { get; set; }

        public override float GetStatValue(StatType statType)
        {
            CheckAndInit();
            if (!IsSkipCustomHandle)
            {
                var customHandle = customHandleStat?.FirstOrDefault(x => x.IsCustomHandle(statType));
                if (customHandle != null)
                {
                    return customHandle.GetStatValue(statType, this);
                }
            }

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

        public override void SetUnitType(UnitType type)
        {
            unitType = type;
        }
    }

    public interface ICustomHandleStat
    {
        bool IsCustomHandle(StatType statType);
        float GetStatValue(StatType statType, CharacterStatComponentAgent characterStatComponentAgent);
    }

    [System.Serializable]
    public class CustomStatAbilityDamage : ICustomHandleStat
    {
        public bool IsCustomHandle(StatType statType)
        {
            return statType == StatType.damage;
        }

        public float GetStatValue(StatType statType, CharacterStatComponentAgent characterStatComponentAgent)
        {
            characterStatComponentAgent.IsSkipCustomHandle = true;
            var valueDamage = characterStatComponentAgent.GetStatValue(StatType.damage);
            var abilityDamageBonus = characterStatComponentAgent.GetStatValue(StatType.damageSkillBonus);
            var finalValue = valueDamage * (1f + abilityDamageBonus);
            characterStatComponentAgent.IsSkipCustomHandle = false;
            return finalValue;
        }
    }
}