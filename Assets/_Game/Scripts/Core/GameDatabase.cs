using System;
using System.Collections.Generic;
using System.Linq;
using EazyEngine.Core;
using ScriptableObjectArchitecture;
using SdkService.Runtime;
using SpaceShip.SO_Data;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
using UnityEditor;
#endif
using UnityEngine;

namespace SpaceShip.Core
{
    [CreateAssetMenu]
    public class GameDatabase : GlobalConfig<GameDatabase>
    {
        public PlayerDataVariable playerDataVariable;
        public PlayerDataVariable dataPlayer => playerDataVariable;

        [SerializeField] private LevelUpgradeSO levelUpgradeSO;
        public LevelUpgradeSO upgradeLevelConfig => levelUpgradeSO;

        [SerializeField] private DataRewardConfigMap dataRewardConfigMap;
        public DataRewardConfigMap rewardConfigMap => dataRewardConfigMap;

        public GameStateVariable gameStateVariable;
        public CheatSO cheatSO;

        private void OnEnable()
        {

#if UNITY_EDITOR
            ReloadData();
#endif
        }

        public List<BaseAbstractItem> categories;
        public List<BaseAbstractItem> items;
        public List<CategoryAndItems> categoryAndItems;
        public SdkSetting sdkSettings;

#if UNITY_EDITOR
        [Button]
        public void ReloadData()
        {
            items.Clear();
            string[] guids = AssetDatabase.FindAssets("t:" + typeof(BaseAbstractItem).Name);
            if (guids.Length == items.Count)
            {
                Debug.LogWarning("Skip reload because no change about number item");
                return;
            }

            foreach (string guid in guids)
            {
            
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                BaseAbstractItem scriptableObject = AssetDatabase.LoadAssetAtPath<BaseAbstractItem>(assetPath);

                if (scriptableObject != null)
                {
                    // Do something with the found ScriptableObject, or simply log its name/path
                    // Debug.Log("Found MyScriptableObject: " + scriptableObject.name + " at path: " + assetPath);
                    if(!items.Contains(scriptableObject))
                        items.Add(scriptableObject);
                }
            }

            SplitToCategory();
        }
    
#endif
        private void SplitToCategory()
        {
            categories = items.Where(x => x is CategoryItem).ToList();
            categoryAndItems = new List<CategoryAndItems>();
            foreach (var cat in categories)
            {
                categoryAndItems.Add(new CategoryAndItems()
                {
                    categoryItems = cat,
                    items = items.Where(x => x.category == cat).ToList()
                });   
            }
        }
        public T GetItem<T>(string item, string category = "") where T : BaseAbstractItem
        {
            if (!string.IsNullOrWhiteSpace(category))
            {
                for (int i = 0; i < categories.Count; i++)
                {
                    if (categories[i].ID == category)
                    {
                        return (T) categoryAndItems[i].items.FirstOrDefault(x => x is T && x.ID == item);
                    }
                }
            }
            return (T)(items.FirstOrDefault(x => x.ID == item && x is T));
        }
    }

    [Serializable]
    public class CategoryAndItems
    {
        public BaseAbstractItem categoryItems;
        public List<BaseAbstractItem> items;
    }
}