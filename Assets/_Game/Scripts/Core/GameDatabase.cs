using System;
using System.Collections.Generic;
using System.Linq;
using EazyEngine.Core;
using ScriptableObjectArchitecture;
using SdkService.Runtime;
using SpaceShip.SO_Data;
using Sirenix.OdinInspector;
using SpaceShip.UI;
#if UNITY_EDITOR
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

        [SerializeField] private DataRewardConfigMap dataRewardConfigMap;
        public DataRewardConfigMap rewardConfigMap => dataRewardConfigMap;
        public LevelRewardConfigVariable levelRewardConfigVariable;
        public EnergySO energySO;
        public GameStateVariable gameStateVariable;
        public IdleRewardsDataVariable idleRewardsDataVariable;
        public GameSettingSO gameSettingSO;

        public PopupInfoRewardsGameEvent popupInfoRewardsGameEvent;

        #region inventory equipment

        public EquipmentUpgradeConfigVariable upgradeByRarityInfo;

        #endregion

        public BaseItem goldItem;
        public BaseItem gemItem;
        public BaseItem energyItem;
        public BaseItem expItem;
        public BaseItem[] equipmentMaterials;
        public CombineCacheData combineCacheData;
        public BaseAbstractItem blueprintCategory;
        public BaseItem missionPoint;
        public bool ABTestEnabled;
        public float ABTestHpMul = 2f;
        private void OnEnable()
        {
#if UNITY_EDITOR
            CheckAndReloadData();
#endif
        }

        public List<BaseAbstractItem> categories;
        public List<BaseAbstractItem> items;
        public List<CategoryAndItems> categoryAndItems;
        public SdkSetting sdkSettings;

#if UNITY_EDITOR

        private void CheckAndReloadData()
        {
            string[] guids = AssetDatabase.FindAssets("t:" + typeof(BaseAbstractItem).Name);
            items.RemoveAll(x => x == null);
            var existsGuids = items.Select(GetGuid).ToList();
            foreach (var g in guids)
            {
                var so = AssetDatabase.LoadAssetAtPath<BaseAbstractItem>(AssetDatabase.GUIDToAssetPath(g));
                if(so.ignore) continue;
                if ( existsGuids.FirstOrDefault(x => Equals(x, g)) == null)
                {
                    bool userClickOk = EditorUtility.DisplayDialog(
                        "GameDatabase Changed",
                        "Thực hiện reload lại scriptable database?",
                        "Yes",
                        "No"
                    );

                    if (userClickOk)
                    {
                        // Code to execute if user clicked "Yes"
                        Debug.Log("User clicked Yes");
                        ReloadData();
                        EditorUtility.SetDirty(this);
                        AssetDatabase.SaveAssetIfDirty(this);
                    }
                    else
                    {
                        // Code to execute if user clicked "No"
                        Debug.Log("User clicked No");
                    }

                    return;
                }
            }

            Debug.Log("User clicked CheckAndReloadData");
        }

        private string GetGuid(BaseAbstractItem obj)
        {
            string assetPath = AssetDatabase.GetAssetPath(obj);
            string guid = AssetDatabase.AssetPathToGUID(assetPath);
            return guid;
        }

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

                if (scriptableObject != null && scriptableObject.ignore == false)
                {
                    // Do something with the found ScriptableObject, or simply log its name/path
                    // Debug.Log("Found MyScriptableObject: " + scriptableObject.name + " at path: " + assetPath);
                    if (!items.Contains(scriptableObject))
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
                        return (T)categoryAndItems[i].items.FirstOrDefault(x => x is T && x.ID == item);
                    }
                }
            }

            return (T)(items.FirstOrDefault(x => x.ID == item && x is T));
        }

        public T[] GetItems<T>(string category = "") where T : BaseAbstractItem
        {
            if (!string.IsNullOrWhiteSpace(category))
            {
                for (int i = 0; i < categories.Count; i++)
                {
                    if (categories[i].ID == category)
                    {
                        var result = categoryAndItems[i].items.Where(x => x is T)?.Cast<T>().ToArray();
                        return result as T[];
                    }
                }
            }

            return (items.Where(x => x is T)?.Cast<T>().ToArray());
        }

        #region sub es 3

        [BoxGroup("App Config")] public ES3Defaults subSettings;


        private Dictionary<string, object> cacheData;

        public Dictionary<String, object> CacheData
        {
            get
            {
                if (cacheData == null)
                {
                    cacheData = new Dictionary<string, object>();
                }

                return cacheData;
            }
        }

        public bool IsStoreDataExistsKey(string key)
        {
            return CacheData.ContainsKey(key) || ES3.KeyExists(key, subSettings.settings);
        }

        public T LoadData<T>(string key, T data)
        {
            if (!CacheData.ContainsKey(key))
            {
                var value = ES3.Load(key, data, subSettings.settings);

                CacheData.Add(key, value);
                return value;
            }

            return (T)CacheData[key];
        }

        public void SaveData<T>(string key, T data)
        {
            if (!CacheData.ContainsKey(key))
            {
                CacheData.Add(key, data);
            }
            else
            {
                CacheData[key] = data;
            }

            ES3.Save(key, data, subSettings.settings);
        }

        public string LoadString(string key, string data)
        {
            if (!CacheData.ContainsKey(key))
            {
                var value = ES3.LoadString(key, data, subSettings.settings.path);

                CacheData.Add(key, value);
                return value;
            }

            return (string)CacheData[key];
        }

        #endregion


        public void ClaimGold(int quantity)
        {
            playerDataVariable.Value.inventory.AddItem(goldItem, quantity);
        }

        public void ClaimGem(int quantity)
        {
            playerDataVariable.Value.inventory.AddItem(gemItem, quantity);
        }

        public void ClaimFragment(int quantity, int index)
        {
            if (index >= 0 && index < equipmentMaterials.Length)
            {
                playerDataVariable.Value.inventory.AddItem(equipmentMaterials[index], quantity);
            }
        }


        #region bansheed database load

#if UNITY_EDITOR
        [BoxGroup("Import Database")] string folderPath = "Assets/_Game";
        [BoxGroup("Import Database")] public List<DatabaseImportOption> databaseImportOption;

        [BoxGroup("Import Database")]
        public List<DatabaseImportFeature> findFeatureImports;

        [BoxGroup("Import Database")]
        [Button]
        private void FindFeatureImport(string filter)
        {
            findFeatureImports = new List<DatabaseImportFeature>();
            foreach (var o in databaseImportOption)
            {
                foreach (var f in o.features)
                {
                    if (f.feature.IndexOf(filter, StringComparison.CurrentCultureIgnoreCase) >= 0 || f.description.IndexOf(filter, StringComparison.CurrentCultureIgnoreCase) >= 0)
                    {
                        findFeatureImports.Add(f);
                    }
                }
            }
        }
        [BoxGroup("Import Database")]
        [Button]
        private void TickAll()
        {
            foreach (var o in databaseImportOption)
            {
                foreach (var f in o.features)
                {
                    f.isImport = true;
                }
            }
        }
        
        [BoxGroup("Import Database")]
        [Button]
        private void UnTickAll()
        {
            foreach (var o in databaseImportOption)
            {
                foreach (var f in o.features)
                {
                    f.isImport = false;
                }
            }
        }
        [BoxGroup("Import Database")]
        [Button]
        private void ScanDatabaseImport()
        {
            var oldOptions = databaseImportOption;
            string[] guids = AssetDatabase.FindAssets("t:" + typeof(ScriptableObject).Name, new[] { folderPath });
            databaseImportOption = new List<DatabaseImportOption>();
            foreach (string guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                ScriptableObject scriptableObject = AssetDatabase.LoadAssetAtPath<ScriptableObject>(assetPath);

                if (scriptableObject is not IDatabaseLoad databaseLoad) continue;
                var newOption = new DatabaseImportOption();
                newOption.owner = databaseLoad;
                var prevConfig = oldOptions.FirstOrDefault(x => x.owner == newOption.owner);
                var allFeatures = databaseLoad.GetFeatures();
                var allFeatureDes = databaseLoad.GetDesFeatures();
                int count = 0;
                foreach (var f in databaseLoad.GetFeatures())
                {
                    var prev = prevConfig?.features.FirstOrDefault(x => x.feature == f);
                    newOption.features.Add(new DatabaseImportFeature()
                    {
                        feature = f,
                        description = (allFeatureDes?.Count ?? 0) >  count ? allFeatureDes[count] : "",
                        isImport = prev?.isImport ?? false
                    });
                    count++;
                }

                databaseImportOption.Add(newOption);
            }
        }

        [BoxGroup("Import Database")]
        [Button]
        private void PerformDatabaseImport()
        {
            foreach (var option in databaseImportOption)
            {
                foreach (var feature in option.features)
                {
                    if (feature.isImport)
                    {
                        option.owner.LoadDatabase(feature.feature);
                    }
                }
            }
        }

#endif

        #endregion
    }

    [Serializable]
    public class CategoryAndItems
    {
        public BaseAbstractItem categoryItems;
        public List<BaseAbstractItem> items;
    }

    [System.Serializable]
    public class DatabaseImportOption
    {
        public IDatabaseLoad owner;

        [ListDrawerSettings(Expanded = true, ShowIndexLabels = true, ListElementLabelName = "Label")]
        public List<DatabaseImportFeature> features = new();
    }

    [System.Serializable]
    public class DatabaseImportFeature
    {
        public string Label => feature + (isImport ? " (Import)" : " (Skip)");
        
        [InfoBox("@GetInfoText()",InfoMessageType = InfoMessageType.Info,VisibleIf = "@IsShowTooltip")]
        [ReadOnly] public string feature;
        public bool isImport = true;
        [HideInInspector]
        public string description;

        public bool IsShowTooltip => !string.IsNullOrWhiteSpace(description);
        public string GetInfoText()
        {
            return description;
        }
    }

    public interface IDatabaseLoad
    {
        public List<string> GetFeatures();
        public List<string> GetDesFeatures();
        public void LoadDatabase(string feature);
    }
}