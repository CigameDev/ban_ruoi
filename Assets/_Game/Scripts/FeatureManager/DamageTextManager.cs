using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DamageNumbersPro;
using MoreMountains.Tools;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.FeatureManager
{
    public class DamageTextManager : MonoBehaviour, MMEventListener<DamageSpawnEvent>
    {
        public List<PrefabDamageConfig> configs;
        public bool showZeroDmg;

        private void Awake()
        {
            if (configs.Count == 0)
            {
                gameObject.SetActive(false);
            }
        }

        private void OnEnable()
        {
            MMEventManager.AddListener(this);
        }

        private void OnDisable()
        {
            MMEventManager.RemoveListener(this);
        }

        public void SpawnDamage(DamageNumber prefab, float number, Vector3 pos,bool debug=false)
        {
            if (prefab == null) return;
            // if (debug)
            // {
            //     Debug.Log("SpawnDamage: " + number);
            // }
            DamageNumber
                newPopup = prefab.Spawn(pos, number); //Spawn DamageNumber At Target     <-----     [REQUIRED]

            //You can do any change you want on the DamageNumber returned by the Spawn(...) function.
            //The following code is [OPTIONAL] just to show you some examples.


            //Let's make the popup follow the target.
            // newPopup.SetFollowedTarget(target);

            //Let's check if the number is greater than 5.
            /*if (isCrit)
            {
                //Let's increase the popup's scale.
                newPopup.SetScale(1.5f);

                //Let's change the color of the popup.
                // newPopup.SetColor(new Color(1, 0.2f, 0.2f));
            }
            else
            {
                //The following lines reset the changes above.
                //This would only be neccesary for pooled popups.
                newPopup.SetScale(1);
                // newPopup.SetColor(new Color(1, 0.7f, 0.5f));
            }*/
        }

        public List<string> filterSourceDmg = new();
        private bool checkAllow = true;

        public void OnMMEvent(DamageSpawnEvent eventType)
        {
            if (!showZeroDmg && eventType.damageInfo.damageAmount == 0) return;
            if (filterSourceDmg.Count > 0)
            {
                checkAllow = false;
                foreach (var f in filterSourceDmg)
                {
                    if ((eventType.damageInfo?.caster?.GetID()?.ToLower()?.IndexOf(f) ?? 0) >= 0)
                    {
                        checkAllow = true;
                        break;
                    }
                }

                if (!checkAllow)
                {
                    return;
                }
            }

            var selectConfig = configs.FirstOrDefault(x =>
                ReferenceEquals(x.alignment, eventType.damageInfo.target.alignmentProvider) &&
                x.IsShowDmg(eventType.damageInfo));

            if (selectConfig == null && configs.Count > 0)
            {
                selectConfig = configs[0];
                if (!selectConfig.IsShowDmg(eventType.damageInfo)) return;
            }

            SpawnDamage(selectConfig.SelectPrefab(eventType.damageInfo), eventType.damageInfo.damageAmount,
                eventType.pos,selectConfig.debug);
        }
    }

    [System.Serializable]
    public class PrefabDamageConfig
    {
        public SimpleAlignment alignment;
        public DamageNumber normalDamage;
        public DamageNumber criticalDamage;

        public DamageNumber SelectPrefab(DamageCalculator.DamageResult eventTypeDamageInfo)
        {
            if (eventTypeDamageInfo.isCritical) return criticalDamage ? criticalDamage : normalDamage;
            return normalDamage;
        }

        public List<string> filterSourceDmg = new();
        public bool debug;

        public bool IsShowDmg(DamageCalculator.DamageResult damageInfo)
        {
            if (filterSourceDmg.Count > 0)
            {
                foreach (var f in filterSourceDmg)
                {
                    if ((damageInfo?.caster?.GetID()?.ToLower()?.IndexOf(f) ?? 0) >= 0)
                    {
                        return true;
                    }
                }

                return false;
            }

            return true;
        }
    }
}