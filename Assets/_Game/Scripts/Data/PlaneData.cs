using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.Equipment;
using SpaceShip.SO_Data;
using Unity.VisualScripting;
using UnityEngine;

namespace SpaceShip.Data
{
    [System.Serializable]
    public class PlaneData
    {
        public bool canShoot = false;
        public bool canController = false;
        public float currentHealth;
        public bool showHealth = false;
        public AbilityShooterItem startShooter;
        public List<AbilityShooterItem> _abilityShooterItems = new List<AbilityShooterItem>();

        public List<AbilityShooterItem> AbilityShooterItems
        {
            get
            {
                if (_abilityShooterItems == null)
                {
                    _abilityShooterItems = new List<AbilityShooterItem>();
                }

                return _abilityShooterItems;
            }
        }

        public void SetStartGame()
        {
            showHealth = true;
            canShoot = true;
            canController = true;
        }

        public StatSO statSo;
        public List<StatModifier> statModifiers = new List<StatModifier>();
        private List<SlotInventory> _equipments;

        public List<SlotInventory> Equipments
        {
            get
            {
                if (_equipments == null)
                {
                    _equipments = new List<SlotInventory>();
                }

                return _equipments;
            }
        }

        public double GetFinalValueStat(StatType statType)
        {
            var originStats = statSo.listStats.FirstOrDefault(x => x.statType == statType);
            CharacterStat charStats = new CharacterStat();
            if (originStats != null)
            {
                charStats.baseValue = originStats.baseValue;
                charStats.maxValue = originStats.maxValue;
            }
            charStats
                .AddModifiers(
                    statSo.statModifiers.Where(x =>
                        x.statType == statType)); //read mod default from so settings
            
            charStats
                .AddModifiers(
                    statModifiers.Where(x =>
                        x.statType == statType));
            return charStats.Value;
        }
    }
}