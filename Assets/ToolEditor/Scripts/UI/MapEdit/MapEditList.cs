using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Game02ToolEditor.Wave;
using UnityEngine.SceneManagement;

namespace Game02ToolEditor
{
    public class MapEditList : MonoBehaviour
    {
        [SerializeField] private GameObject mapEditItemPrefab;
        [SerializeField] private Transform mapEditContainer;
        [SerializeField] private Button btnAddWave;
        [SerializeField] private Button btnSave;
        [SerializeField] private Button btnAddWaveTrap;

        private List<MapEditItem> mapItems = new();
        private MapData _map;
        private List<int> _waveIds;
        private List<WaveData> _listWaves;

        // Start is called before the first frame update
        void Start()
        {
            if (MapManager.Instance != null)
            {
                _map = MapManager.Instance._mapData;
                EventDispatcher.AddListener(EventMessages.ON_LOAD_WAVES_COMPLETE, OnWavesLoaded);
                StartCoroutine("WaitWaveLoaded");
            }
            btnAddWave.onClick.AddListener(OnAddNewWaveClicked);
            btnSave.onClick.AddListener(OnSaveClicked);
            btnAddWaveTrap.onClick.AddListener(OnWaveTrapClicked);
        }

        IEnumerator WaitWaveLoaded()
        {
            yield return new WaitUntil(() => { return WaveManager.Instance._waves != null; });
            var waves = WaveManager.Instance._waves;
            UpdateUI(waves);
        }

        void OnWavesLoaded(object datas)
        {
            Waves waves = (Waves)datas;
            UpdateUI(waves);
        }

        // Update is called once per frame
        void UpdateUI(Waves waves)
        {
            
            _listWaves = waves.waveDatas;
            if (_map == null || _map.waveIds == null) return;
            _waveIds = _map.waveIds;
            for (int i = 0; i < _waveIds.Count; i++)
            {
                var wave = _listWaves.Find(w => w.id == _waveIds[i]);
                if (wave == null) continue;
                if (mapItems.Count <= i)
                {
                    var mapItemObj = Instantiate(mapEditItemPrefab, mapEditContainer);
                    mapItemObj.gameObject.SetActive(true);
                    //mapItemObj.transform.SetSiblingIndex(0);
                    if (mapItemObj.TryGetComponent(out MapEditItem mapItem))
                    {
                        
                        mapItems.Add(mapItem);
                        
                        mapItem.UpdateUI(wave);
                    }
                }
                else
                {
                    mapItems[i].UpdateUI(wave);
                }
            }
        }

        void OnAddNewWaveClicked()
        {
            MapManager.Instance.AddNewWave();
        }

        public void UpdateWaveData(WaveData wave)
        {
            var found = _listWaves.FindIndex(w => w.id == wave.id);
            if (found > -1)
            {
                _listWaves[found] = wave;
            }
        }

        public void OnSaveClicked()
        {
            WaveManager.Instance.SetWavesData(_listWaves);
            WaveManager.Instance.Save();
            SceneManager.LoadScene("MapScene");
        }

        public void OnWaveTrapClicked()
        {
            MapManager.Instance.AddNewWave(true);
        }
    }
}