using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using EazyEngine.UI;
using EazyEngine.UI;
using Game02ToolEditor;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Data;
using UnityEngine;
using UnityEngine.Serialization;

namespace SpaceShip.UI
{
    public class ResumePopup : MonoBehaviour
    {
        public GameEvent eventCommandPlayGame;
        public PlayerDataVariable playerDataVariable;
        public ListAbilities listAbilities;

        public UIElement uIElement;

        // Start is called before the first frame update
        void Start()
        {
            if (playerDataVariable.Value.IsHasLastSaved())
            {
                Show();
            }
        }

        [Button]
        public void Show()
        {
            uIElement.show();
        }

        public void OnSelectContinue()
        {
            //restore sprite reference
            foreach (var ability in playerDataVariable.Value.saveLevelData.listAbilities)
            {
                ability.imageSprite = listAbilities.listAbilities.FirstOrDefault(x => x.id == ability.id)?.imageSprite;
            }
            MapManager.Instance.SetCurMap(playerDataVariable.Value.saveLevelData.mapId);
            GameServiceManager.Instance.isResumeGame = true;
            
            eventCommandPlayGame?.Raise();
        }

        public void OnCancelContinue()
        {
            playerDataVariable.ClearSaveGame();
            uIElement.close();
        }

        private void OnEnable()
        {
            playerDataVariable.AddListener(OnChaged);
        }

        private void OnChaged(PlayerData arg0)
        {
            playerDataVariable.Value = new PlayerData();
        }

        private void OnDisable()
        {
            
        }
    }
}