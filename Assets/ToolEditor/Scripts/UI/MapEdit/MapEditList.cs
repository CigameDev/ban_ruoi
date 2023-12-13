using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Game02ToolEditor.Wave;
using UnityEngine.SceneManagement;
using TMPro;
using System.Linq;

namespace Game02ToolEditor
{
    public class MapEditList : MonoBehaviour
    {
        [SerializeField] private GameObject mapEditItemPrefab;
        [SerializeField] private Transform mapEditContainer;
        [SerializeField] private Button btnAddWave;
        [SerializeField] private Button btnSave;
        [SerializeField] private Button btnAddWaveTrap;
        [SerializeField] private TMP_Dropdown sortDropdown;

        private List<MapEditItem> mapItems = new();
        private MapData _map;
        private List<int> _waveIds;
        private List<WaveData> _listWaves;
        private Waves _waves;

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
            sortDropdown.onValueChanged.AddListener(OnSortChanged);
        }

        IEnumerator WaitWaveLoaded()
        {
            yield return new WaitUntil(() => { return WaveManager.Instance._waves != null; });
            var waves = WaveManager.Instance._waves;
            _waves = waves;
            UpdateUI(waves);
        }

        void OnWavesLoaded(object datas)
        {
            Waves waves = (Waves)datas;
            _waves = waves;
            UpdateUI(waves);
        }

        // Update is called once per frame
        void UpdateUI(Waves waves, bool sortByGroup = true)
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
            if (sortByGroup)
            {
                mapItems = mapItems.OrderBy(m => m.GetWaveData().waveGroup).ToList();
                var i = 0;
                foreach(MapEditItem mapItem in mapItems)
                {
                    mapItem.transform.SetSiblingIndex(i);
                    i++;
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

        private void OnSortChanged(int index)
        {
            var selected = sortDropdown.options[index].text;
            switch (selected)
            {
                case "Group":
                    SortByGroupIndex();
                    break;
                case "ID Wave":
                    SortByWaveId();
                    break;
            }
        }

        private void SortByGroupIndex()
        {
            UpdateUI(_waves, true);
        }

        private void SortByWaveId()
        {
            UpdateUI(_waves, false);
        }
    }
}