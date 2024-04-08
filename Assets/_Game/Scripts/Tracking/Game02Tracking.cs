using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MoreMountains.Tools;
using Sirenix.Utilities.Editor;
using SpaceShip.UI;
using UnityEngine;

namespace SpaceShip.Tracking
{
    public class Game02Tracking : MonoBehaviour
        , MMEventListener<ResumePopupShowEvent>
        , MMEventListener<ResumePopupSelectEvent>
        , MMEventListener<ShowAbilityOptionsEvent>
        , MMEventListener<StartPlayEvent>
        , MMEventListener<GameManagerDisabledEvent>
        , MMEventListener<SelectedAbilitiesEvent>
        , MMEventListener<SelectAbilityEvoEvent>
        , MMEventListener<AbilitySupremeShowEvent>
        , MMEventListener<StartWave>
        , MMEventListener<PlayerDamagedEvent>
        , MMEventListener<ResultWinEvent>
        , MMEventListener<ResultLoseEvent>
        , MMEventListener<WaveClearEvent>
    {
        private void OnEnable()
        {
            MMEventManager.AddListener<ResumePopupShowEvent>(this);
            MMEventManager.AddListener<ResumePopupSelectEvent>(this);
            MMEventManager.AddListener<ShowAbilityOptionsEvent>(this);
            MMEventManager.AddListener<StartPlayEvent>(this);
            MMEventManager.AddListener<GameManagerDisabledEvent>(this);
            MMEventManager.AddListener<SelectedAbilitiesEvent>(this);
            MMEventManager.AddListener<SelectAbilityEvoEvent>(this);
            MMEventManager.AddListener<AbilitySupremeShowEvent>(this);
            MMEventManager.AddListener<StartWave>(this);
            MMEventManager.AddListener<PlayerDamagedEvent>(this);
            MMEventManager.AddListener<ResultWinEvent>(this);
            MMEventManager.AddListener<ResultLoseEvent>(this);
            MMEventManager.AddListener<WaveClearEvent>(this);
        }

        private void OnDisable()
        {
            MMEventManager.RemoveListener<ResumePopupShowEvent>(this);
            MMEventManager.RemoveListener<ResumePopupSelectEvent>(this);
            MMEventManager.RemoveListener<ShowAbilityOptionsEvent>(this);
            MMEventManager.RemoveListener<StartPlayEvent>(this);
            MMEventManager.RemoveListener<GameManagerDisabledEvent>(this);
            MMEventManager.RemoveListener<SelectedAbilitiesEvent>(this);
            MMEventManager.RemoveListener<SelectAbilityEvoEvent>(this);
            MMEventManager.RemoveListener<AbilitySupremeShowEvent>(this);
            MMEventManager.RemoveListener<StartWave>(this);
            MMEventManager.RemoveListener<PlayerDamagedEvent>(this);
            MMEventManager.RemoveListener<ResultWinEvent>(this);
            MMEventManager.RemoveListener<ResultLoseEvent>(this);
            MMEventManager.RemoveListener<WaveClearEvent>(this);
        }

        private void LogEvent(string eventName, Dictionary<string, string> dictParam = null)
        {
            if (dictParam == null)
            {
                Debug.Log($"Event name: {eventName}, Parameters: none");
            }
            else
            {
                string parameters = string.Join(", ", dictParam.Select(x => x.Key + ": " + x.Value));
                Debug.Log($"Event name: {eventName}, Parameters: {parameters}");
            }
        }

        public void OnMMEvent(ResumePopupShowEvent eventType)
        {
            LogEvent("RESUME_SHOW");
        }

        public void OnMMEvent(ResumePopupSelectEvent eventType)
        {
            LogEvent("RESUME_SELECT", new Dictionary<string, string>()
            {
                { "continue", eventType.isContinue ? "True" : "False" }
            });
        }

        public void OnMMEvent(ShowAbilityOptionsEvent eventType)
        {
            foreach (var abi in eventType.selectedAbilities)
            {
                if (abilityShow.IndexOf(abi.id) < 0)
                {
                    //first show    
                    LogEvent("ABILITY_SHOW", new Dictionary<string, string>()
                    {
                        { "abilityId", abi.id.ToString() }
                    });
                    abilityShow.Add(abi.id);
                }
            }
        }

        public List<int> abilityShow;
        public List<int> abilitySelect;

        private bool _isPlaying = false;
        private bool _isFirstLevelUp = false;

        public void OnMMEvent(StartPlayEvent eventType)
        {
            abilityShow = new List<int>();
            abilitySelect = new List<int>();
            _isPlaying = true;
            _isFirstLevelUp = false;
        }

        public void OnMMEvent(GameManagerDisabledEvent eventType)
        {
            _isPlaying = false;
        }

        public void OnMMEvent(SelectedAbilitiesEvent eventType)
        {
            if (!abilitySelect.Contains(eventType.abilityId))
            {
                abilitySelect.Add(eventType.abilityId);
                //first time select
                LogEvent("ABILITY_SELECT", new Dictionary<string, string>()
                {
                    { "abilityId", eventType.abilityId.ToString() }
                });
            }
        }

        public void OnMMEvent(SelectAbilityEvoEvent eventType)
        {
            if (eventType.IsSupreme)
            {
                LogEvent("ABILITY_SUPREME_SELECT", new Dictionary<string, string>()
                {
                    { "abilityId", eventType.abilityId.ToString() }
                });
            }
            else if (eventType.IsEvoOption)
            {
                LogEvent("ABILITY_EVO_SELECT", new Dictionary<string, string>()
                {
                    { "abilityId", eventType.abilityId.ToString() },
                    { "upgradeId", eventType.upgradeId },
                    { "abiLevel", eventType.level.ToString() },
                });
            }
            else
            {
            }
        }

        public void OnMMEvent(AbilitySupremeShowEvent eventType)
        {
            LogEvent("ABILITY_SUPREME_SHOW", new Dictionary<string, string>()
            {
                { "abilityId", eventType.abilityId.ToString() }
            });
        }

        public void OnMMEvent(StartWave eventType)
        {
            LogEvent("START_WAVE", new Dictionary<string, string>()
            {
                { "stage", eventType.stage.ToString() },
                { "wave", eventType.wave.ToString() },
                { "hpRate", GetCurrentHpRate().ToString() },
            });
        }

        private int GetCurrentHpRate()
        {
            var healthPlane = PlaneController.Instance.GetComponent<HealthManager>();
            var rate = healthPlane.configuration.currentHealth * 1f / healthPlane.configuration.maxHealth;
            if (rate <= 0.1f)
            {
                return 1;
            }
            else if (rate <= 0.3f)
            {
                return 2;
            }
            else if (rate <= 0.5f)
            {
                return 3;
            }
            else if (rate <= 0.8f)
            {
                return 4;
            }
            else
            {
                return 5;
            }
        }

        public void OnMMEvent(PlayerDamagedEvent eventType)
        {
            LogEvent("LOST_HP", new Dictionary<string, string>()
            {
                { "stage", GetCurrentStage() },
                { "wave", GetCurrentWave() },
                { "enemy", eventType.enemy },
            });
        }

        private string GetCurrentWave()
        {
            return Manager.Instance?.saveData?.mapId.ToString() ?? "";
        }

        private string GetCurrentStage()
        {
            return Manager.Instance?.saveData?.waveId.ToString() ?? "";
        }

        public void OnMMEvent(ResultWinEvent eventType)
        {
            LogEvent("GAME_WIN", new Dictionary<string, string>()
            {
                { "stage", eventType.stage.ToString() },
                { "skillSet", GetCurrentSkillSet() },
                { "hpRate", GetCurrentHpRate().ToString() },
            });
        }

        public void OnMMEvent(ResultLoseEvent eventType)
        {
            LogEvent("GAME_LOSE", new Dictionary<string, string>()
            {
                { "stage", GetCurrentStage() },
                { "wave", GetCurrentWave() },
                { "skillSet", GetCurrentSkillSet() },
            });
        }

        private string GetCurrentSkillSet()
        {
            var selectedAbilities = Manager.Instance.GetSelectedAbilities();
            StringBuilder stringBuilder = new StringBuilder();
            Dictionary<int, string> abilityCount = new Dictionary<int, string>();
            foreach (var abi in selectedAbilities)
            {
                if (abi.abilityTag == AbilityTags.Shooter)
                {
                    abilityCount.Add(abi.id, abi.GetUpgradeLevel().ToString());
                }
                else
                {
                    if (abilityCount.ContainsKey(abi.id))
                    {
                        int curCount = Convert.ToInt32(abilityCount[abi.id]);
                        abilityCount[abi.id] = (++curCount).ToString();
                    }
                    else
                    {
                        abilityCount.Add(abi.id, "0");
                    }
                }
            }

            foreach (var abiId in abilityCount)
            {
                stringBuilder.Append(abiId.Key);
                stringBuilder.Append(":");
                stringBuilder.Append(abiId.Value);
                stringBuilder.Append(";");
            }

            return stringBuilder.ToString();
        }

        public void OnMMEvent(WaveClearEvent eventType)
        {
            LogEvent("WAVE_COMPLETED", new Dictionary<string, string>()
            {
                { "stage", eventType.stage.ToString() },
                { "wave", eventType.wave.ToString() },
                { "hpRate", GetCurrentHpRate().ToString() },
                { "seconds", GetTimeForLog(eventType.time) },
            });
        }

        private string GetTimeForLog(float time)
        {
            if (time < 0)
            {
                Debug.LogError("Log Time negative");
                return string.Empty;
            }
            else if (time <= 20f)
            {
                return "1";
            }
            else if (time <= 40f)
            {
                return "2";
            }
            else if (time <= 60f)
            {
                return "3";
            }
            else
            {
                return "4";
            }

            return string.Empty;
        }
    }
}