using System;
using Sirenix.Serialization;
using SpaceShip.Data;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
    [System.Serializable]
    public class PlayerDataEvent : UnityEvent<PlayerData>
    {
    }

    [CreateAssetMenu(
        fileName = "PlayerDataVariable.asset",
        menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "DataSO/PlayerData",
        order = 120)]
    public class PlayerDataVariable : BaseVariable<PlayerData, PlayerDataEvent>
    {
        public void ClearSaveGame()
        {
            Value.saveLevelData = null;
            Raise();
            Check();
        }

        public void SaveBattleData(SaveLevelData saveLevelData)
        {
            Value.saveLevelData = (SaveLevelData)SerializationUtility.CreateCopy(saveLevelData);
            Raise();
            Check();
        }

        private void Check()
        {
            Debug.Log($"Save Data {(Value.saveLevelData == null ? "Empty" : Value.saveLevelData.mapId.ToString())}" +
                      Environment.StackTrace);
        }

        public SaveLevelData LoadBattleData()
        {
            return (SaveLevelData)SerializationUtility.CreateCopy(Value.saveLevelData);
        }
    }
}