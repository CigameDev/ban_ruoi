using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using EazyEngine.UI;
using Game02ToolEditor;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Data;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace SpaceShip.UI
{
    public class ResumePopup : MonoBehaviour
    {
        public GameEvent eventCommandPlayGame;
        public PlayerDataVariable playerDataVariable;
        public ListAbilities listAbilities;
        public TextMeshProUGUI infoText;

        public UIElement uIElement;


        private DataSaveMap dataMap;
        private HomeView homeView;
        // Start is called before the first frame update
        void Start()
        {
            dataMap = DataManager.Instance.map;
            homeView = GetComponentInParent<HomeView>();
            if (playerDataVariable.Value.IsHasLastSaved())
            {
                Show();
            }
        }

        [Button]
        public void Show()
        {
            MMEventManager.TriggerEvent(new ResumePopupShowEvent());
            uIElement.show();
            infoText.text = $"Chapter {dataMap.mapCurrent} wave {playerDataVariable.Value.saveLevelData.waveId +1}";
        }

        public void OnSelectContinue()
        {
            MMEventManager.TriggerEvent(new ResumePopupSelectEvent()
            {
                isContinue = true
            });
            //restore sprite reference
            foreach (var ability in playerDataVariable.Value.saveLevelData.listAbilities)
            {
                var templateAbi = listAbilities.listAbilities.FirstOrDefault(x => x.id == ability.id);
                if (templateAbi != null)
                {
                    ability.imageSprite = templateAbi.imageSprite;
                    ability.abilityEffect = templateAbi.abilityEffect;
                }
            }
            homeView?.SetMapPlay(dataMap.mapCurrent);
            GameServiceManager.Instance.isResumeGame = true;
            HomeView.Instance?.RefreshPlaneData();
            eventCommandPlayGame?.Raise();
        }

        public void OnCancelContinue()
        {
            MMEventManager.TriggerEvent(new ResumePopupSelectEvent());
            int mapUnlocked = dataMap.mapUnlocked;
            int allMap = MapManager.Instance.NumberMap;
            dataMap.mapCurrent = mapUnlocked > allMap ? allMap : mapUnlocked;//mapunlocked co the lon hon allmap
            playerDataVariable.ClearSaveGame();
            DataManager.Instance.SaveData();
            uIElement.close();
        }

        private void OnEnable()
        {
        }

        private void OnDisable()
        {
        }
    }

    [System.Serializable]
    public class ResumePopupShowEvent
    {
    }

    [System.Serializable]
    public class ResumePopupSelectEvent
    {
        public bool isContinue;
    }
}