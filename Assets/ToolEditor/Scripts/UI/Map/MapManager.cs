using SpaceShip.Core;
using SpaceShip.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

namespace Game02ToolEditor
{
    public class MapManager : MonoBehaviour
    {
        private static MapManager instance = null;

        private Maps _maps = null;
        public MapData _mapData { get; private set; }
        public WaveData _waveData { get; private set; }
        private string file = "map.json";
        private string fileB = "mapB.json";
        public IDataManager dataManager;

        public IDataManager dataManagerJson;

        [HideInInspector] public int NumberMap;
        // creating a public accessor that will get the instace
        public static MapManager Instance
        {
            get
            {
                // test if the instance is null
                // if so, try to get it using FindObjectOfType
                if (instance == null)
                    instance = FindObjectOfType<MapManager>();

                // if the instance is null again
                // create a new game object
                // attached the Singleton class on it
                // set the instance to the new attached Singleton
                // call don't destroy on load
                if (instance == null)
                {
                    GameObject gObj = new GameObject();
                    gObj.name = "MapManager";
                    instance = gObj.AddComponent<MapManager>();
                    DontDestroyOnLoad(gObj);
                }
                return instance;
            }
        }

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
            dataManagerJson = new JsonDB(file);
            dataManager = new PantryDB(TableName.Map);

        }

        void Start()
        {
            /*#if UNITY_STANDALONE
                        Load(); // Load data from persistent path
            #else
                        StartCoroutine("LoadAsync"); // Load data from streaming assets
            #endif*/
            Load();
            EventDispatcher.RegisterListener(EventMessages.ON_LOAD_MAP_COMPLETE);
            //EventDispatcher.AddListener(EventMessages.UPDATE_PATH_IN_WAVE, OnUpdatePathFromUI);
            //GameServiceManager.Instance.EventOnGetMapSuccess += OnGetMapDataSuccess;

            StartCoroutine(LoadData());
        }

        IEnumerator LoadAsync()
        {
            var maps = new Maps();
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
                JsonUtility.FromJsonOverwrite(json, maps);
                _maps = maps;
            }
        }

        IEnumerator LoadData()
        {
            yield return new WaitUntil(() => GameDatabase.Instance != null);
            if (GameDatabase.Instance.ABTestEnabled)
            {
                _maps = null;
                dataManagerJson = new JsonDB(fileB);
                Load();
            } else
            {
                Load();
            }
            yield return new WaitUntil(() => { return _maps != null; });
            EventDispatcher.TriggerEvent(EventMessages.ON_LOAD_MAP_COMPLETE, _maps);
            NumberMap = _maps.maps.Count;
        }

        void OnGetMapDataSuccess(string json) {
            JsonUtility.FromJsonOverwrite(json, _maps);
        }

        public void Save()
        {
            dataManagerJson.Save(_maps);
            //dataManager.Save(_maps);
        }

        public void Load()
        {
            var maps = new Maps();
            //_maps = dataManager.Load(maps);
            _maps = dataManagerJson.Load(maps);
        }

        public void AddNewMap(MapData map)
        {
            if (_maps.maps == null) _maps.maps = new();
            _maps.maps.Add(map);
            _maps.curMapId = map.id;
            Save();
        }

        public Maps GetMaps()
        {
            return this._maps;
        }

        public void SetCurMap(MapData map)
        {
            _mapData = map;
        }

        public void SetCurMap(int id)
        {
            _mapData = _maps.maps.Find(m => m.waveIds.Count > 0 && m.id == id);
        }

        public void SetCurWaveData(WaveData wave)
        {
            _waveData = wave;
        }

        public void AddNewWave(bool trapWave = false)
        {
            var lastId = !string.IsNullOrEmpty(_maps.curWaveId.ToString()) ? _maps.curWaveId : -1;
            _waveData = new WaveData();
            _waveData.id = ++lastId;
            if (trapWave)
            {
                SceneManager.LoadScene("WaveTrapScene");
            } else
            {
                SceneManager.LoadScene("WaveScene");
            }
            
        }

        public void SaveWaveToMap(WaveData wave)
        {
            var found = _mapData.waveIds.FindIndex(i => i == wave.id);
            if (found <= -1)
            {
                _maps.curWaveId = wave.id;
                _mapData.waveIds.Add(wave.id);
                Save();
            } else
            {
                Save();
            }
        }

        public void RemoveWaveFromMap(WaveData wave)
        {
            var found = _mapData.waveIds.FindIndex(i => i == wave.id);
            if (found > -1)
            {
                //_mapData = null;
                _mapData.waveIds.RemoveAt(found);
                Save();
            }
        }

        public void RemoveMap(MapData map)
        {
            var found = _maps.maps.FindIndex(m => m.id == map.id);
            _maps.maps.RemoveAt(found);
            Save();
        }

        public int GetCurWaveID()
        {
            return _maps.curWaveId;
        }

        public void UpdateCurWaveId(int newId)
        {
            _maps.curWaveId = newId;
        }

        public int GetCurrentMapIndex()
        {
            var findIndex = _maps.maps.FindIndex(m => m.id == _mapData.id);
            return findIndex;
        }

        public int GetCurrentMapId()
        {
            if (_mapData == null) return 0;
            //_mapData = _maps.maps.Find(m => m.waveIds.Count > 0 && m.id == 0);
            return _mapData.id;
        }

        public void SetDefaultMap(int id = 1)
        {
            _mapData = _maps.maps.Find(m => m.waveIds.Count > 0 && m.id == id);
        }

        public MapData GetMapData(int id)
        {
            return _maps.maps.Find(m => m.waveIds.Count > 0 && m.id == id);
        }

        private void OnApplicationQuit()
        {
            DataPlayer.SaveData();
        }
    }
}
