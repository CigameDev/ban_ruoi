using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;
using UnityEngine.Networking;

namespace Game02ToolEditor
{
    public class DataManagerLocal : MonoBehaviour
    {
        public static DataManagerLocal Instance { get; private set; }

        public SaveData saveData { get; private set; }

        public SavedPaths savePaths { get; private set; }

        public SavedFormations savedFormations { get; private set; }

        public Dictionary<string, List<FormationData>> formationGroups { get; private set; }

        public Dictionary<string, List<PathData>> pathGroups { get; private set; }

        private string file = "path.json";

        public PathData _path;

        public FormationData _formation;

        public IDataManager dataManager;

        public IDataManager dataManagerJson;

        void Awake()
        {
            Instance = this;
            dataManagerJson = new JsonDB(file);
            dataManager = new PantryDB(TableName.Path);
        }

        // Start is called before the first frame update
        void Start()
        {
/*#if UNITY_STANDALONE
            Load(); // Load data from persistent path
#else
            StartCoroutine("LoadAsync"); // Load data from streaming assets
#endif*/
            Load(); // Load data from persistent path
            EventDispatcher.RegisterListener(EventMessages.LOAD_PATH_DATA_COMPLETE);
            EventDispatcher.RegisterListener(EventMessages.LOAD_FORMATION_DATA_COMPLETE);
            StartCoroutine("LoadData");
        }

        IEnumerator LoadAsync()
        {
            var data = new SaveData();
            string filePath = Path.Combine(Application.streamingAssetsPath, file);
            Debug.LogWarning(filePath);
            UnityWebRequest network = UnityWebRequest.Get(filePath);
            yield return network.SendWebRequest();
            if (network.result == UnityWebRequest.Result.ConnectionError || network.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.Log(network.error);
            }
            else
            {
                string json = network.downloadHandler.text;
                JsonUtility.FromJsonOverwrite(json, data);
                saveData = data;
            }
        }

        IEnumerator LoadData()
        {
            yield return new WaitUntil(()=> { return saveData != null; });
            savePaths = saveData.savePaths;
            SetGroupPaths();
            savedFormations = saveData.savedFormations;
            SetGroupFormations();
            EventDispatcher.TriggerEvent(EventMessages.LOAD_PATH_DATA_COMPLETE, savePaths);
            EventDispatcher.TriggerEvent(EventMessages.LOAD_FORMATION_DATA_COMPLETE, savedFormations);
        }
        // Update is called once per frame
        void Update()
        {
        
        }

        public void Save()
        {
            dataManagerJson.Save(saveData);
            //dataManager.Save(saveData);
        }

        public void Load()
        {
            var data = new SaveData();
            //saveData = dataManager.Load(data);
            saveData = dataManagerJson.Load(data);
        }

        public SavedPaths GetPaths()
        {
            return savePaths;
        }

        public PathData GetCurrentPath()
        {
            return _path;
        }

        public void SetCurrentPath(PathData path)
        {
            _path = path;
        }

        private void SetGroupFormations()
        {
            formationGroups = new();
            foreach(FormationData formation in savedFormations.formations)
            {
                var groupName = formation.groupName;
                if (!string.IsNullOrEmpty(groupName))
                {
                    if (!formationGroups.ContainsKey(groupName))
                    {
                        formationGroups[groupName] = new List<FormationData>();
                    }
                    if (formationGroups.ContainsKey(groupName))
                    {
                        formationGroups[groupName].Add(formation);
                    }
                } else
                {
                    if (!formationGroups.ContainsKey("Default"))
                    {
                        formationGroups["Default"] = new List<FormationData>();
                    }
                    formationGroups["Default"].Add(formation);
                }
            }
        }

        private void SetGroupPaths()
        {
            pathGroups = new();
            foreach (PathData path in savePaths.paths)
            {
                var groupName = path.groupName;
                if (!string.IsNullOrEmpty(groupName))
                {
                    if (!pathGroups.ContainsKey(groupName))
                    {
                        pathGroups[groupName] = new List<PathData>();
                    }
                    if (pathGroups.ContainsKey(groupName))
                    {
                        pathGroups[groupName].Add(path);
                    }
                }
                else
                {
                    if (!pathGroups.ContainsKey("Default"))
                    {
                        pathGroups["Default"] = new List<PathData>();
                    }
                    pathGroups["Default"].Add(path);
                }
            }
        }
    }

    [Serializable] 
    public class SaveData
    {
        public SavedPaths savePaths;
        public SavedFormations savedFormations;
    }
}