using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace SpaceShip.SO_Data
{
    [CreateAssetMenu(fileName = "DataRewardConfigMap", menuName = "ScriptableObjects/DataRewardConfigMap")]
    public class DataRewardConfigMap : ScriptableObject
    {
        public List<RewardPerWave> rewardPerMaps;

        public float expWin = 1.5f;
        public float goldWin = 1.5f;
        public float fragmentWin = 1.5f;

        public float expLose = 1f;
        public float goldLose = 1f;
        public float fragmentLose = 1f;

        public int RandomGoldPerWave(int indexMap, bool isWin)
        {
            if (indexMap >= rewardPerMaps.Count)
            {
                indexMap = rewardPerMaps.Count - 1;
            }
            int randomGold = Random.Range(rewardPerMaps[indexMap].goldMin, rewardPerMaps[indexMap].goldMax + 1);
            int result;
            if (isWin)
            {
                result = (int)Mathf.Round(randomGold * goldWin);
            }
            else
            {
                result = (int)Mathf.Round(randomGold * goldLose);
            }
            return result;
        }

        public int RandomFragmentPerWave(int indexMap, bool isWin)
        {
            if (indexMap >= rewardPerMaps.Count)
            {
                indexMap = rewardPerMaps.Count - 1;
            }
            int randomFragment = Random.Range(rewardPerMaps[indexMap].fragmentMin, rewardPerMaps[indexMap].fragmentMax + 1);
            int result;
            if (isWin)
            {
                result = (int)Mathf.Round(randomFragment * fragmentWin);
            }
            else
            {
                result = (int)Mathf.Round(randomFragment * fragmentLose);
            }
            return result;
        }

        public int GetExpRewardPerWave(int indexMap, bool isWin)
        {
            if (indexMap >= rewardPerMaps.Count)
            {
                indexMap = rewardPerMaps.Count - 1;
                Debug.Log("dung tam ,dang bi thieu du lieu");
            }
            int result;
            if (isWin)
            {
                result = (int)Mathf.Round(rewardPerMaps[indexMap].exp * expWin);
            }
            else
            {
                result = (int)Mathf.Round(rewardPerMaps[indexMap].exp * expLose);
            }
            return result;
        }

#if UNITY_EDITOR
        [Button]
        public void LoadData()
        {
            rewardPerMaps.Clear();
            var entities = Bgdb_RewardWinLose.FindEntities(entity => !string.IsNullOrEmpty(entity.Bgdb_name));
            foreach (Bgdb_RewardWinLose entity in entities)
            {
                RewardPerWave rewardPerWave = new RewardPerWave();
                rewardPerWave.exp = entity.Bgdb_Exp;
                rewardPerWave.goldMin = entity.Bgdb_GoldMin;
                rewardPerWave.goldMax = entity.Bgdb_GoldMax;
                rewardPerWave.fragmentMin = entity.Bgdb_FragmentMin;
                rewardPerWave.fragmentMax = entity.Bgdb_FragmentMax;

                rewardPerMaps.Add(rewardPerWave);
            }

            var weightRewardConfig = Bgdb_WeightRewardConfig.FindEntities(entity => !string.IsNullOrEmpty(entity.Bgdb_name));
            if(weightRewardConfig != null && weightRewardConfig.Count >= 0)
            {
                Bgdb_WeightRewardConfig weight = weightRewardConfig[0];
                expWin = weight.Bgdb_ExpWin;
                expLose = weight.Bgdb_ExpLose;
                goldWin = weight.Bgdb_GoldWin;
                goldLose = weight.Bgdb_GoldLose;
                fragmentWin = weight.Bgdb_FragmentWin;
                fragmentLose = weight.Bgdb_FragmentLose;
            }

            EditorUtility.SetDirty(this);
            AssetDatabase.Refresh();
            AssetDatabase.SaveAssets();

        }
#endif

    }

    [System.Serializable]
    public class RewardPerWave
    {
        public int exp;
        public int goldMin;
        public int goldMax;
        public int fragmentMin;
        public int fragmentMax;
    }

}