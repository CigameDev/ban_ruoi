using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;
using System.Linq;
using SpaceShip.Core;

namespace Game02ToolEditor.Wave {
    public class WaveManager : MonoBehaviour
    {
        public static WaveManager Instance { get; private set; }
        [SerializeField] private bool isTrap;
        [SerializeField] private PreviewPath previewPathPanel;
        [SerializeField] private ListPath listPath;
        [SerializeField] private ListFormation listFormation;
        [SerializeField] private GameObject formationPanel;
        [SerializeField] private GameObject atkParternPanel;
        [SerializeField] private Button btnSave;
        [SerializeField] private TMP_InputField inputWaveGroupId;

        [SerializeField] private TMP_InputField inputTimeShift;
        [SerializeField] private Toggle toggleSelfDestroy;
        [SerializeField] private Toggle toggleIsPre;
        [SerializeField] private TMP_InputField inputReinforcement;
        [SerializeField] private TMP_InputField inputReinforcementTime;
        [SerializeField] private Toggle toggleMovingHorizontal;
        [SerializeField] private Toggle toggleMovingVertical;


        [SerializeField] private TMP_Dropdown dropdownEasing;

        public GameObject previewPanel;

        [SerializeField] private Button btnBack;

        [SerializeField] private bool isEditScene;

        [SerializeField] private Button btnPreview;
        [SerializeField] private Button btnHideUI;

        [SerializeField] private Button btnNext;
        [SerializeField] private Button btnPrev;


        public Waves _waves { get; private set; }
        private WaveData _waveData;
        private string file = "wave.json";
        private string fileB = "waveB.json";
        public IDataManager dataManager;
        public IDataManager dataManagerJson;
        void Awake()
        {
            Instance = this;
            dataManagerJson = new JsonDB(file);
        }
        void Start()
        {
            /*#if UNITY_STANDALONE
                        Load(); // Load data from persistent path
            #else
                        StartCoroutine("LoadAsync"); // Load data from streaming assets
            #endif*/
            Load();
            _waveData = MapManager.Instance._waveData != null ? MapManager.Instance._waveData : new();
            EventDispatcher.RegisterListener(EventMessages.ON_LOAD_WAVES_COMPLETE);
            EventDispatcher.AddListener(EventMessages.UPDATE_PATH_IN_WAVE, OnUpdatePathFromUI);
            EventDispatcher.AddListener(EventMessages.UPDATE_ATTACK_PARTERN_IN_WAVE, OnUpdateAtkPartern);
            EventDispatcher.AddListener(EventMessages.UPDATE_FORMATION_IN_WAVE, OnUpdateFormation);
            EventDispatcher.AddListener(EventMessages.UPDATE_TRAP_IN_WAVE, OnUpdateTrap);
            StartCoroutine("LoadData");

            if (btnSave != null) btnSave.onClick.AddListener(OnSaveClicked);
            if (btnBack != null) btnBack.onClick.AddListener(OnBackClicked);
            if (btnPreview != null) btnPreview.onClick.AddListener(OnPreviewClicked);
            if (btnHideUI != null) btnHideUI.onClick.AddListener(OnHideUIClicked);
            var easing = Enum.GetNames(typeof(DG.Tweening.Ease));
            if (dropdownEasing != null)
            {
                dropdownEasing.ClearOptions();
                dropdownEasing.AddOptions(new List<string>(easing));
                dropdownEasing.onValueChanged.AddListener(OnEasingChange);
            }
            if (MapManager.Instance != null && MapManager.Instance._waveData != null)
            {
                UpdateUIWithData(MapManager.Instance._waveData);
            }

            if (btnNext != null) btnNext.onClick.AddListener(NextWave);
            if (btnPrev != null) btnPrev.onClick.AddListener(PrevWave);
        }

        IEnumerator LoadAsync()
        {
            var waves = new Waves();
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
                JsonUtility.FromJsonOverwrite(json, waves);
                _waves = waves;
            }
        }

        IEnumerator LoadData()
        {
            yield return new WaitUntil(() => GameDatabase.Instance != null);
            if (GameDatabase.Instance.ABTestEnabled)
            {
                _waves = null;
                dataManagerJson = new JsonDB(fileB);
                Debug.Log("Load wave B");
                Load();
            } else
            {
                Debug.Log("Load wave A");
                Load();
            }
            yield return new WaitUntil(() => { return _waves != null; });
            EventDispatcher.TriggerEvent(EventMessages.ON_LOAD_WAVES_COMPLETE, _waves);
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void Save()
        {
            dataManagerJson.Save(_waves);
            //dataManager.Save(_waves);
        }

        public void Load()
        {
            var waves = new Waves();
            //_waves = dataManager.Load(waves);
            _waves = dataManagerJson.Load(waves);
        }

        public WaveData GetWaveData()
        {
            return _waveData;
        }

        public void SetWavesData(List<WaveData> waveDatas)
        {
            _waves.waveDatas = waveDatas;
        }

        private void OnUpdatePathFromUI(object data)
        {
            var listPathInWave = (List<PathInWave>)data;
            _waveData.paths = listPathInWave;
        }

        public void OnUpdateFormationFromUI(List<FormationInWave> formationInWave)
        {
            _waveData.formations = formationInWave;
        }

        public void OnUpdateAtkPartern(object data)
        {
            List<AttackPartern> atkParterns = (List<AttackPartern>)data;
            _waveData.attackParterns = atkParterns;
        }

        private void SaveWaveData()
        {
            if (isTrap)
            {
                _waveData.isTrap = true;
                return;
            }
            _waveData.reinforcement = int.Parse(inputReinforcement.text);
            _waveData.reinfocementTime = float.Parse(inputReinforcementTime.text);
            _waveData.isPre = toggleIsPre.isOn;
            _waveData.isSelfDestroy = toggleSelfDestroy.isOn;
            _waveData.timeShift = float.Parse(inputTimeShift.text);
            _waveData.waveGroup = int.Parse(inputWaveGroupId.text);
            _waveData.moveHorizontal = toggleMovingHorizontal.isOn;
            _waveData.moveVertical = toggleMovingVertical.isOn;
            //_waveData.isBossWave = toggleIsBossWave.isOn;
            _waveData.easing = (DG.Tweening.Ease)dropdownEasing.value;
        }

        private void OnSaveClicked()
        {
            SaveWaveData();
            SaveToMap();
            Invoke(nameof(LoadMapEditScene), 0.5f);
        }

        private void SaveToMap()
        {
            var found = _waves.waveDatas != null ? _waves.waveDatas.FindIndex(w => w.id == _waveData.id) : -1;
            if (found > -1)
            {
                _waves.waveDatas[found] = _waveData;
            }
            else
            {
                var newId = MapManager.Instance.GetCurWaveID();
                newId = !string.IsNullOrEmpty(newId.ToString()) ? newId : -1;
                _waveData.id = ++newId;
                if (_waves.waveDatas == null) _waves.waveDatas = new List<WaveData>();
                _waves.waveDatas.Add(_waveData);
            }
            Save();
            MapManager.Instance.SaveWaveToMap(_waveData);
        }

        private void LoadMapEditScene()
        {
            SceneManager.LoadScene("MapEditScene");
        }

        private void OnUpdateFormation(object data)
        {
            List<FormationInWave> formations = (List<FormationInWave>)data;
            _waveData.formations = formations;
        }

        private void OnUpdateTrap(object data)
        {
            List<TrapInWave> traps = (List<TrapInWave>)data;
            _waveData.listTraps = traps;
        }

        private void UpdateUIWithData(WaveData wave)
        {
            if (!isEditScene) return;
            _waveData = wave;
            inputReinforcement.text = $"{_waveData.reinforcement}";
            inputReinforcementTime.text = $"{_waveData.reinfocementTime}";
            toggleIsPre.isOn = _waveData.isPre;
            toggleSelfDestroy.isOn = _waveData.isSelfDestroy;
            inputTimeShift.text = $"{_waveData.timeShift}";
            inputWaveGroupId.text = $"{_waveData.waveGroup}";
            toggleMovingHorizontal.isOn = _waveData.moveHorizontal;
            toggleMovingVertical.isOn = _waveData.moveVertical;
            //toggleIsBossWave.isOn = _waveData.isBossWave;
            var easingValue = (int)_waveData.easing;
            dropdownEasing.SetValueWithoutNotify(easingValue);
        }

        private void OnBackClicked()
        {
            LoadMapEditScene();
        }

        public void DuplicateWave(WaveData wave)
        {
            var newWaveData = new WaveData();
            wave.CopyTo(newWaveData);
            var newId = MapManager.Instance.GetCurWaveID();
            newId = !string.IsNullOrEmpty(newId.ToString()) ? newId : -1;
            newWaveData.id = ++newId;
            _waves.waveDatas.Add(newWaveData);
            Save();
            MapManager.Instance.SaveWaveToMap(newWaveData);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void DeleteWave(WaveData wave)
        {
            var foundIndex = _waves.waveDatas.FindIndex(w => w.id == wave.id);
            if (foundIndex > -1) {
                _waves.waveDatas.RemoveAt(foundIndex);
                Save();
                MapManager.Instance.RemoveWaveFromMap(wave);
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }

        public Vector3 GetPreviewPanelOffset()
        {
            if (previewPathPanel == null) return Vector3.zero;
            var offset = previewPathPanel.GetOffset();
            return offset;
        }

        private void OnPreviewClicked()
        {
            previewPanel.gameObject.SetActive(!previewPanel.activeInHierarchy);
        }

        private void OnEasingChange(int value)
        {
            SaveWaveData();
        }

        private void OnHideUIClicked()
        {
            previewPathPanel.StartMovePath(formationPanel.activeSelf);
            listPath.gameObject.SetActive(!formationPanel.activeSelf);
            atkParternPanel.SetActive(!formationPanel.activeSelf);
            if (!formationPanel.activeSelf)
            {
                formationPanel.SetActive(true);
                
            } else
            {
                formationPanel.SetActive(false);
            }
            
        }

        private void NextWave()
        {
            SaveWaveData();
            SaveToMap();
            var _map = MapManager.Instance._mapData; 
            var listWaveDatas = new List<WaveData>();
            foreach (int id in _map.waveIds)
            {
                var waveData = _waves.waveDatas.Find(w => w.id == id);
                listWaveDatas.Add(waveData);
            }
            listWaveDatas = listWaveDatas.OrderBy(w => w != null ? w.waveGroup : 0 ).ToList();
            var curWaveIndex = listWaveDatas.FindIndex(w => w != null && w.id == _waveData.id);
            
            if (curWaveIndex + 1 < listWaveDatas.Count)
            {
                var nextWave = listWaveDatas[curWaveIndex + 1];
                Debug.Log($"curWaveIndex {curWaveIndex}");
                MapManager.Instance.SetCurWaveData(nextWave);
                if (nextWave.isTrap)
                {
                    SceneManager.LoadScene("WaveTrapScene");
                    return;
                }
                SceneManager.LoadScene("WaveScene");
            } else
            {
                GameServiceManager.Instance.ShowFloatMessage($"This is the last wave");
            }
        }

        private void PrevWave()
        {
            SaveWaveData();
            SaveToMap();
            var _map = MapManager.Instance._mapData;
            var listWaveDatas = new List<WaveData>();
            foreach (int id in _map.waveIds)
            {
                var waveData = _waves.waveDatas.Find(w => w.id == id);
                listWaveDatas.Add(waveData);
            }
            listWaveDatas = listWaveDatas.OrderBy(w => w != null ? w.waveGroup : 0).ToList();
            var curWaveIndex = listWaveDatas.FindIndex(w => w != null && w.id == _waveData.id);
            if (curWaveIndex - 1 > -1)
            {
                var prevWave = listWaveDatas[curWaveIndex - 1];
                MapManager.Instance.SetCurWaveData(prevWave);
                if (prevWave.isTrap)
                {
                    SceneManager.LoadScene("WaveTrapScene");
                    return;
                }
                SceneManager.LoadScene("WaveScene");
            }
            else
            {
                GameServiceManager.Instance.ShowFloatMessage($"This is the first wave");
            }
        }

        public List<int> DuplicateAllWaves(List<int> wavesInMap) 
        {
            var newList = new List<int>();
            foreach (int waveId in wavesInMap)
            {
                var waveData = _waves.waveDatas.Find(w => w.id == waveId);
                var newWaveData = new WaveData();
                waveData.CopyTo(newWaveData);
                var curId = MapManager.Instance.GetCurWaveID();
                curId = !string.IsNullOrEmpty(curId.ToString()) ? curId : -1;
                newWaveData.id = ++curId;
                Debug.Log($"{waveId} {newWaveData.id}");
                _waves.waveDatas.Add(newWaveData);
                Save();
                MapManager.Instance.UpdateCurWaveId(newWaveData.id);
                newList.Add(newWaveData.id);
            }
            return newList;
        }
    }
}