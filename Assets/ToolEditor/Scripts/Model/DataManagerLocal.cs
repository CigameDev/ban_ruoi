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

        private string file = "path.txt";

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
#if UNITY_STANDALONE
            Load(); // Load data from persistent path
#else
            StartCoroutine("LoadAsync"); // Load data from streaming assets
#endif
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
            savedFormations = saveData.savedFormations;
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
    }

    [Serializable] 
    public class SaveData
    {
        public SavedPaths savePaths;
        public SavedFormations savedFormations;
    }
}