using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MoreMountains.Tools;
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
    {
        private void OnEnable()
        {
            MMEventManager.AddListener<ResumePopupShowEvent>(this);
            MMEventManager.AddListener<ResumePopupSelectEvent>(this);
            MMEventManager.AddListener<ShowAbilityOptionsEvent>(this);
            MMEventManager.AddListener<StartPlayEvent>(this);
            MMEventManager.AddListener<GameManagerDisabledEvent>(this);
        }

        private void OnDisable()
        {
            MMEventManager.RemoveListener<ResumePopupShowEvent>(this);
            MMEventManager.RemoveListener<ResumePopupSelectEvent>(this);
            MMEventManager.RemoveListener<ShowAbilityOptionsEvent>(this);
            MMEventManager.RemoveListener<StartPlayEvent>(this);
            MMEventManager.RemoveListener<GameManagerDisabledEvent>(this);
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
                    //first roll    
                    LogEvent("ABILITY_SHOW",new Dictionary<string, string>()
                    {
                        {"abilityId",abi.id.ToString()}
                    });
                    abilityShow.Add(abi.id);
                }
            }
        }

        public List<int> abilityShow;

        private bool _isPlaying = false;
        private bool _isFirstLevelUp = false;
        public void OnMMEvent(StartPlayEvent eventType)
        {
            abilityShow = new List<int>();
            _isPlaying = true;
            _isFirstLevelUp = false;
        }

        public void OnMMEvent(GameManagerDisabledEvent eventType)
        {
            _isPlaying = false;
        }
    }
}