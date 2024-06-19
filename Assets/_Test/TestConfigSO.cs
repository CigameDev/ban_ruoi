#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using MEC;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.SO_Data;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using SerializationUtility = Sirenix.Serialization.SerializationUtility;

namespace _Test
{
    [CreateAssetMenu]
    public class TestConfigSO : ScriptableObject
    {
        public List<AbilitySetupStarter> abilitySetupStarters;
        public bool startNotHit;
        public bool startDisableBasicShoot = false;
        public bool startDisableAbilityClaim = false;

        [FoldoutGroup("Abilities")] [ValueDropdown(nameof(GetDropDownAbilities))]
        public string abilityToAdd;


        private ValueDropdownList<string> GetDropDownAbilities()
        {
            var lst = new ValueDropdownList<string>();
            foreach (var e in abilityShooterConfig.abilityShooterInitConfigs)
            {
                lst.Add(e.abilityShooterController.prefabAbility.name, e.abilityShooterController.prefabAbility.name);
            }

            return lst;
        }

        [FoldoutGroup("Abilities")] public string upgradeString;

        [FoldoutGroup("Abilities")]
        [Button]
        public void ApplyAbility()
        {
            var abiConfig = abilityShooterConfig.abilityShooterInitConfigs.FirstOrDefault(x =>
                x.abilityShooterController.prefabAbility.name == abilityToAdd);
            if (abiConfig == null)
            {
                ShowInfo("Not Found Ability");
                return;
            }

            Plane.RemoveAbility(abiConfig);
            Plane.ApplyAbility(abiConfig, null);
            foreach (var u in upgradeString.Split(","))
            {
                var upgrade = abiConfig.abilityShooterController.FindUpgrade(u);
                if (upgrade != null)
                {
                    Plane.ApplyAbility(abiConfig, upgrade);
                }
            }

            var abiCtrl = Plane.abilityShooterControllers.FirstOrDefault(x => x.idAbility == abiConfig.idAbility);

            if (startDisableAbilityClaim)
            {
                var abiAdd = Plane.abilityShooterControllers.Find(x => x.idAbility == abiConfig.idAbility);
                if (abiAdd != null)
                {
                    abiAdd.RuntimeController.transform.SetParent(Plane.transform);
                }
            }

            if (Manager.IsPlaying)
            {
                // abiCtrl.RuntimeController.Active = true;
            }

            RefreshPlaneAbility();
        }

        [FoldoutGroup("Abilities")]
        [Button]
        public void AddAbilityToStarter()
        {
            abilitySetupStarters.RemoveAll(x => x.abilityToAdd == abilityToAdd);
            abilitySetupStarters.Add(new AbilitySetupStarter()
            {
                abilityToAdd = abilityToAdd,
                upgradeString = upgradeString,
                use = true
            });
            var addAbi = abilitySetupStarters[^1];
            var data = abilityShooterConfig.abilityShooterInitConfigs.FirstOrDefault(x =>
                x.abilityShooterController.prefabAbility.name == abilityToAdd);
            if (data != null)
            {
                var upgrades = upgradeString.Split(",").Where(x => !string.IsNullOrWhiteSpace(x.Trim())).ToList();
                addAbi.abilityUpgrades = data.abilityShooterController.abilityUpgradeConfigs
                    .SelectMany(x => x.abilityUpgradeOptions).GroupBy(x => x.id)
                    .Select(g => g.First())
                    .Where(x => upgrades.Contains(x.id))
                    .OrderBy(x => upgrades.IndexOf(x.id))
                    .ToList();
            }
        }

        [FoldoutGroup("Abilities")]
        [Button]
        public void RemoveAbility()
        {
            var abiConfig = abilityShooterConfig.abilityShooterInitConfigs.FirstOrDefault(x =>
                x.abilityShooterController.prefabAbility.name == abilityToAdd);
            if (abiConfig == null)
            {
                ShowInfo("Not Found Ability");
                return;
            }

            Plane.RemoveAbility(abiConfig);

            RefreshPlaneAbility();
        }

        [FoldoutGroup("Abilities")] [ReadOnly] public List<string> abilityAdded;

        [Button]
        [FoldoutGroup("Abilities")]
        private void RefreshPlaneAbility()
        {
            if (Plane == null)
            {
                abilityAdded.Clear();
                return;
            }

            abilityAdded = Plane.abilityShooterControllers.Select(x =>
                    x.prefabAbility.name + "Upgrade : " +
                    String.Join(',', x.AbilityUpgrades.Select(x => x.name).ToList()))
                .ToList();
        }


        [FoldoutGroup("Dev")] public bool devConfig;

        [FoldoutGroup("Dev")] [ShowIf("@devConfig")]
        public GameObjectVariable planeAddress;

        [FoldoutGroup("Dev")] [ShowIf("@devConfig")]
        public AbilityShooterConfig abilityShooterConfig;
        private PlaneController Plane
        {
            get
            {
                if (planeAddress != null && planeAddress.Value != null)
                {
                    return planeAddress.Value.GetComponent<PlaneController>();
                }

                return null;
            }
        }

        private CharacterStatComponent planeStats
        {
            get
            {
                if (Plane != null)
                {
                    return Plane.GetComponent<CharacterStatComponent>();
                }

                return null;
            }
        }

        private StatModifier speedModifier;


        private void OnEnable()
        {
            abilityAdded.Clear();
            planeAddress.AddListener(OnPlaneReady);
        }

        private void OnPlaneReady()
        {
            if (planeAddress.Value != null)
            {
                Plane.delayInitData = true;
                Timing.CallDelayed(0.1f, Segment.EndOfFrame, () =>
                {
                    UpdateStats();
                    UpdateConfig();
                    Plane.delayInitData = false;
                });
            }
            else
            {
                abilityAdded.Clear();
            }
        }


        private void OnDisable()
        {
            planeAddress.RemoveListener(OnPlaneReady);
        }

        private void StartCoroutine(IEnumerator enumeratorAction)
        {
            if (Manager.Instance == null)
            {
                ShowInfo("Not Found Manager Instance to exec coroutine");
                return;
            }

            Manager.Instance.StartCoroutine(enumeratorAction);
        }

        private void ShowInfo(string message, string title = "Hello", string btn = "OK")
        {
            EditorUtility.DisplayDialog(title, message, "OK");
        }


        private void OnValidate()
        {
            if (Plane == null) return;

            Timing.CallDelayed(1f, Segment.LateUpdate,
                () =>
                {
                    Plane.GetComponent<ImmortalManager>()?.SetImmortal(startNotHit);
                    Plane.allowBasicShoot = !startDisableBasicShoot;
                    Plane.SetShootMainOrAttackPattern();
                    Plane.AbilitiesHolder.gameObject.SetActive(!startDisableAbilityClaim);
                });
        }

        [Button]
        private void SetEnemyHealth(float health)
        {
            var lst = GenEnemy.Instance.GetListEnemies();
            for (int i = lst.Count - 1; i >= 0; i--)
            {
                var e = lst[i];
                if (health > 0)
                {
                    e.GetComponent<HealthManager>().SetMaxHp(health);
                    e.GetComponent<HealthManager>().configuration.currentHealth = health;
                }
                else
                {
                    e.GetComponent<HealthManager>().configuration.TakeDamage(99999f, null, out _);
                }
            }
        }

        [Button]
        private void UpdateConfig()
        {
            OnValidate();
            if (abilitySetupStarters.Count > 0)
            {
                var memoryAbiField = abilityToAdd;
                var memoryUpgradeField = upgradeString;
                foreach (var a in abilitySetupStarters)
                {
                    if (!a.use) continue;
                    abilityToAdd = a.abilityToAdd;
                    upgradeString = a.upgradeString;
                    ApplyAbility();
                }

                abilityToAdd = memoryAbiField;
                upgradeString = memoryUpgradeField;
            }
        }

        #region Test stats

        /*[FoldoutGroup("Stats")]
        [BoxGroup("Stats/At Start")]
        public List<SingleStatData> characterStats;*/
        [FoldoutGroup("Stats")]
        [BoxGroup("Stats/At Start")]
        public List<StatModifier> statModifiers;
        
        private void UpdateStats()
        {
            lstModAdded.Clear();
            if(statModifiers == null || statModifiers.Count==0) return;
            var planeDataVar = Plane.planeDataVariable.Value;
            planeDataVar.statModifiers.Clear();
            
            /*var charStats = Plane.CharacterStatsRaw;
            foreach (var s in characterStats)
            {
                var updateStat = new CharacterStat()
                {
                    baseValue = s.baseValue,
                    maxValue = s.maxValue
                };
                if (charStats.stats.ContainsKey((int)s.statType))
                {
                    charStats.stats[(int)s.statType] = updateStat;
                }
                else
                {
                    charStats.stats.Add((int)s.statType, updateStat);
                }
                Debug.Log($"Start add Stat {s.statType}");
            }*/

            foreach (var m in statModifiers)
            {
                planeDataVar.statModifiers.Add(m.Clone());
                Debug.Log($"Start add Mod {m.statType}");
            }
        }

        [FoldoutGroup("Stats")]
        [BoxGroup("Stats/Runtime")]
        public List<StatModifier> lstModShow = new();
        [ReadOnly]
        [FoldoutGroup("Stats")]
        [BoxGroup("Stats/Runtime")]
        public List<StatModifier> lstModAdded = new();

        [FoldoutGroup("Stats")]
        [BoxGroup("Stats/Runtime")]
        [Button]
        private void UpdateRuntimeModifiedStats()
        {
            if (Plane == null) return;
            for (int i = lstModAdded.Count - 1; i >= 0; i--)
            {
                var modAdded = lstModAdded[i];
                if (!lstModShow.Contains(modAdded))
                {
                    Plane.characterStats.RemoveStatModified(modAdded);
                    Debug.Log("Remove Modified");
                    lstModAdded.Remove(modAdded);
                }
            }

            foreach (var m in lstModShow)
            {
                if (!lstModAdded.Contains(m))
                {
                    lstModAdded.Add(m);
                    Plane.characterStats.AddStatModified(m);
                    Debug.Log("Add Modified");
                }
            }
        }

        #endregion
    }

    [System.Serializable]
    public class AbilitySetupStarter
    {
        public string abilityToAdd;

        public string upgradeString;
        public bool use;

        [InlineEditor] [ListDrawerSettings(ShowFoldout = true)]
        public List<AbilityUpgrade> abilityUpgrades;
    }
}
#endif