using Game02ToolEditor.Wave;
using Sirenix.Serialization;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game02ToolEditor
{
    public class MapList : MonoBehaviour
    {
        [SerializeField] private GameObject mapItemPrefab;
        [SerializeField] private Transform mapContainer;
        [SerializeField] private Button btnAddMap;
        [SerializeField] private Button btnBack;

        private List<MapItem> mapItems = new();
        private Maps _maps;
        // Start is called before the first frame update
        void Start()
        {
            EventDispatcher.AddListener(EventMessages.ON_LOAD_MAP_COMPLETE, OnDataLoaded);
            btnAddMap.onClick.AddListener(OnAddMapClicked);
            StartCoroutine("WaitMapLoaded");

            btnBack.onClick.AddListener(OnBtnBack);
        }

        IEnumerator WaitMapLoaded()
        {
            yield return new WaitUntil(() => { return MapManager.Instance.GetMaps() != null; });
            if(WaveManager.Instance != null)
            {
                yield return new WaitUntil(() => { return WaveManager.Instance._waves != null; });
            }
            _maps = MapManager.Instance.GetMaps();
            UpdateUI(_maps);
        }

        // Update is called once per frame
        void UpdateUI(Maps listMaps)
        {
            _maps = listMaps;
            if (listMaps == null || listMaps.maps == null) return;
            for (int i = 0; i < listMaps.maps.Count; i++)
            {
                if (mapItems.Count <= i)
                {
                    var mapItemObj = Instantiate(mapItemPrefab, mapContainer);
                    mapItemObj.gameObject.SetActive(true);
                    mapItemObj.transform.SetSiblingIndex(0);
                    if (mapItemObj.TryGetComponent(out MapItem mapItem))
                    {
                        mapItems.Add(mapItem);
                        mapItem.UpdateUI(listMaps.maps[i]);
                    }
                }
                else
                {
                    mapItems[i].UpdateUI(listMaps.maps[i]);
                }
            }
            
            
        }

        void OnDataLoaded(object data)
        {
            var listMaps = (Maps)data;
            UpdateUI(listMaps);
        }

        void OnAddMapClicked() {
            var lastId = !string.IsNullOrEmpty(_maps.curMapId.ToString()) ? _maps.curMapId : -1;
            var map = new MapData(++lastId, null);
            var mapItemObj = Instantiate(mapItemPrefab, mapContainer);
            mapItemObj.gameObject.SetActive(true);
            mapItemObj.transform.SetSiblingIndex(0);
            if (mapItemObj.TryGetComponent(out MapItem mapItem))
            {
                mapItems.Add(mapItem);
                mapItem.UpdateUI(map);
            }

            MapManager.Instance.AddNewMap(map);
        }

        public void DuplicateMap(MapData sampleMapData)
        {
            var lastId = !string.IsNullOrEmpty(_maps.curMapId.ToString()) ? _maps.curMapId : -1;
            var newListIds = WaveManager.Instance.DuplicateAllWaves((List<int>)SerializationUtility.CreateCopy(sampleMapData.waveIds));
            var map = new MapData(++lastId, newListIds);
            var mapItemObj = Instantiate(mapItemPrefab, mapContainer);
            mapItemObj.gameObject.SetActive(true);
            mapItemObj.transform.SetSiblingIndex(0);
            if (mapItemObj.TryGetComponent(out MapItem mapItem))
            {
                mapItems.Add(mapItem);
                mapItem.UpdateUI(map);
            }

            MapManager.Instance.AddNewMap(map);
        }

        private void OnBtnBack()
        {
            SceneManager.LoadScene("TitleScene");
        }
    }
}