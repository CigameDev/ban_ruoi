using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
        public class ValueModified
        {
            public int priority;
            public float value;
            public ModifiedType modifiedType = ModifiedType.FlatAdd;
            public object owner;
    
            public StatModifier GetValue(StatType statType,object source)
            {
                switch (modifiedType)
                {
                    case ModifiedType.FlatAdd: return new StatModifier(value,StatModType.Flat,statType,source);
                    case ModifiedType.Multi: return new StatModifier(value,StatModType.PercentMult,statType,source);
                    case ModifiedType.Fixed: return new StatModifier(value,StatModType.Fixed,statType,source);
                    default: return new StatModifier(value,StatModType.Flat,statType,source);
                }
            }
            
            
            public float GetValue(float originValue)
            {
                switch (modifiedType)
                {
                    case ModifiedType.FlatAdd: return originValue + value;
                    case ModifiedType.Multi: return originValue * value;
                    case ModifiedType.Fixed: return value;
                    default: return originValue + value;
                }
            }
            
    
            public ValueModified Clone()
            {
                return new ValueModified()
                {
                    priority = this.priority,
                    value = this.value,
                    modifiedType = this.modifiedType,
                };
            }

        }
    
        public enum ModifiedType
        {
            FlatAdd,
            Multi,
            Fixed
        }
}