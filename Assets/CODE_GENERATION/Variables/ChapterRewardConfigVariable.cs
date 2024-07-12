using SpaceShip.BG_Database;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
    [System.Serializable]
    public class ChapterRewardConfigEvent : UnityEvent<ChapterRewardConfig> { }

    [CreateAssetMenu(
        fileName = "ChapterRewardConfigVariable.asset",
        menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "SO/ChapterRewardConfig",
        order = 120)]
    public class ChapterRewardConfigVariable : BaseVariable<ChapterRewardConfig, ChapterRewardConfigEvent>
    {
        public PlayerDataVariable playerDataVariable;
        public ChapterRewardSave saveDataProcess;
        public void LoadData()
        {
            int mapUnlocked = playerDataVariable.Value.dataMap.mapUnlocked;
            int wavePassed = playerDataVariable.Value.dataMap.wavePassed;
            Debug.Log("Wave passed +" + wavePassed);
            Debug.Log("MapUnlock " + mapUnlocked);
            Debug.Log(Value.chapterRewardSlots.Count + " Value");
            for(int i = Value.chapterRewardSlots.Count -1;i >=0;i--)
            {
                if (Value.chapterRewardSlots[i].chapter == mapUnlocked && Value.chapterRewardSlots[i].wave <= wavePassed)
                {
                    if(Value.chapterRewardSlots[i].wave <= wavePassed)
                    {
                        playerDataVariable.Value.ChapterRewardSave.lastClaimableIndex = i;
                        playerDataVariable.Raise();
                        break;
                    }    
                }    
                else if(Value.chapterRewardSlots[i].chapter < mapUnlocked)
                {
                    playerDataVariable.Value.ChapterRewardSave.lastClaimableIndex = i;
                    playerDataVariable.Raise();
                    break;
                }    
            }    
            saveDataProcess = playerDataVariable.Value.ChapterRewardSave;
        }

    }
}