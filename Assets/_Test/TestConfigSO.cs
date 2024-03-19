#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BehaviorDesigner.Runtime;
using Game02ToolEditor;
using Game02ToolEditor.Wave;
using MEC;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.SO_Data;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;

namespace _Test
{
    [CreateAssetMenu]
    public class TestConfigSO : ScriptableObject
    {

        [BoxGroup("Abilities")] [ValueDropdown(nameof(GetDropDownAbilities))]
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

        [BoxGroup("Abilities")] public string upgradeString;

        [BoxGroup("Abilities")] [ReadOnly] public List<string> abilityAdded;

        [BoxGroup("Abilities")]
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
            abiCtrl.RuntimeController.Active = true;

            RefreshPlaneAbility();
        }

        [Button]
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

        [BoxGroup("Abilities")]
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
                UpdateConfig();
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
        }

        private void UpdateConfig()
        {
            OnValidate();
        }

    }

}
#endif