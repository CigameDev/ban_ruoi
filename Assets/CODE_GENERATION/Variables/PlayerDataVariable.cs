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
            if(GameServiceManager.Instance != null) GameServiceManager.Instance.isResumeGame = false;
            Value.saveLevelData = null;
            Raise();
        }

        public void SaveBattleData(SaveLevelData saveLevelData)
        {
            Value.saveLevelData = (SaveLevelData)SerializationUtility.CreateCopy(saveLevelData);
            Raise();
        }

        public override void Raise()
        {
            Debug.Log("Call Save Data");
            base.Raise();
        }


        public SaveLevelData LoadBattleData()
        {
            return (SaveLevelData)SerializationUtility.CreateCopy(Value.saveLevelData);
        }
    }
}