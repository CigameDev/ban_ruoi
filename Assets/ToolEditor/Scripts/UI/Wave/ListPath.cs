using com.ootii.Messages;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game02ToolEditor.Wave
{
    public class ListPath : MonoBehaviour
    {
        [SerializeField] private ListPathItem itemPrefab;
        [SerializeField] private Transform listItemContainer;
        [SerializeField] private Button btnAddPath;
        [SerializeField] private GameObject pathEditPrefab;
        [SerializeField] private GameObject pathToolEditorPrefab;

        private List<PathData> _paths;
        private Dictionary<int, ListPathItem> itemsdict = new Dictionary<int, ListPathItem>();
        private int curIndex;

        private List<PathInWave> _pathsInWave = new();
        private Dictionary<string, List<PathData>> _pathGroups = new();

        private PathUIManager pathUIManager;

        private void Awake()
        {
            EventDispatcher.RegisterListener(EventMessages.UPDATE_PATH_IN_WAVE);
        }

        void Start()
        {
            EventDispatcher.RegisterListener(EventMessages.SET_PATH_FROM_UI_TO_WAVE);
            
            //EventDispatcher.AddListener(EventMessages.LOAD_PATH_DATA_COMPLETE, OnDataLoaded);
            EventDispatcher.AddListener(EventMessages.ON_DELETE_PATH_FROM_WAVE, OnDeletePath);

            btnAddPath.onClick.AddListener(OnAddPathToWave);
            StartCoroutine("LoadData");
        }

        private void OnEnable()
        {
            MessageDispatcher.AddListener(EventsMessages.ON_EDIT_PATH_CLOSE, OnEditPathClose);
            MessageDispatcher.AddListener(EventMessages.ON_EDIT_WAVE_PATH_MOVED, OnMovePath);
        }

        private void OnDestroy()
        {
            MessageDispatcher.RemoveListener(EventsMessages.ON_EDIT_PATH_CLOSE, OnEditPathClose);
            MessageDispatcher.RemoveListener(EventMessages.ON_EDIT_WAVE_PATH_MOVED, OnMovePath);
        }

        IEnumerator LoadData()
        {
            yield return new WaitUntil(() => DataManagerLocal.Instance.savePaths != null);
            var pathData = DataManagerLocal.Instance.savePaths;
            _paths = pathData.paths;
            _pathGroups = DataManagerLocal.Instance.pathGroups;
            if (MapManager.Instance != null && MapManager.Instance._waveData != null)
            {
                UpdateUIWithData(MapManager.Instance._waveData);
            }
        }

        void OnDataLoaded(object data)
        {
            var pathData = (SavedPaths)data;
            _paths = pathData.paths;

            if (MapManager.Instance != null && MapManager.Instance._waveData != null) {
                UpdateUIWithData(MapManager.Instance._waveData);
            }
        }

        void OnAddPathToWave()
        {
            var item = Instantiate(itemPrefab, listItemContainer);
            item.gameObject.SetActive(true);
            var listItem = item.GetComponent<ListPathItem>();
            curIndex++;
            itemsdict[curIndex] = listItem;
            listItem.UpdateUI(_paths, curIndex, _pathGroups);
        }

        public void SetPath(int itemIndex, PathInWave pathInWave)
        {
            EventDispatcher.TriggerEvent(EventMessages.SET_PATH_FROM_UI_TO_WAVE, Tuple.Create<int, PathData>(itemIndex, pathInWave.pathData));
        }

        public void OnDeletePath(object data)
        {
            var index = (int)data;
            Destroy(itemsdict[index].gameObject);
            itemsdict.Remove(index);
            var indexInWave = _pathsInWave.FindIndex(p => p.index == index);
            _pathsInWave.RemoveAt(indexInWave);
            EventDispatcher.TriggerEvent(EventMessages.UPDATE_PATH_IN_WAVE, _pathsInWave);
        }

        public void UpdateData(PathInWave pathIW)
        {
            var index = _pathsInWave.FindIndex(p => p.index == pathIW.index);
            if(index > -1)
            {
                _pathsInWave[index] = pathIW;
            } else
            {
                _pathsInWave.Add(pathIW);
            }
            EventDispatcher.TriggerEvent(EventMessages.UPDATE_PATH_IN_WAVE, _pathsInWave);
        }

        public List<PathInWave> GetPathsInWave()
        {
            return _pathsInWave;
        }

        public void UpdateUIWithData(WaveData waveData)
        {
            if (waveData.paths == null || waveData.paths.Count <= 0) return;
            _pathsInWave = waveData.paths;
            for(var i = 0; i < _pathsInWave.Count; i++)
            {
                var pathInWave = _pathsInWave[i];
                UpdatePathData(pathInWave);
                var item = Instantiate(itemPrefab, listItemContainer);
                item.gameObject.SetActive(true);
                var listItem = item.GetComponent<ListPathItem>();
                itemsdict[pathInWave.index] = listItem;
                listItem.UpdateUI(_paths, pathInWave.index, _pathGroups);
                curIndex = pathInWave.index;
                listItem.UpdateUIWithData(pathInWave);
                SetPath(pathInWave.index, pathInWave);
            }
        }

        private void UpdatePathData(PathInWave pathInWave)
        {
            if (pathInWave.pathData != null) return;
            var path = _paths.Find(p => p.id == pathInWave.pathData.id);
            pathInWave.pathData = path;
        }

        public void OpenPathEdit(int index)
        {
            if(pathUIManager == null)
            {
                var obj = Instantiate(pathEditPrefab);
                pathUIManager = obj.GetComponent<PathUIManager>();
                var toolObj = Instantiate(pathToolEditorPrefab);
                var toolEditor = toolObj.GetComponent<PathToolEdior>();
                pathUIManager.pathToolEditor = toolEditor;
                toolEditor.pathGridUI = pathUIManager.GetComponent<RectTransform>();
                var pathUICanvas = obj.GetComponent<Canvas>();
                pathUICanvas.worldCamera = Camera.main;
            }
            var pathRendererContainer = GameObject.FindGameObjectWithTag("RendererContainer");
            pathRendererContainer.SetActive(false);
            pathUIManager.isEditMode = true;
            pathUIManager.gameObject.SetActive(true);
            pathUIManager.pathToolEditor.gameObject.SetActive(true);
            var path = _pathsInWave.Find(p => p.index == index);
            pathUIManager.OnSetPathfromUI(path.pathData);
        }

        private void OnEditPathClose(IMessage msg)
        {
            var path = (PathData)msg.Data;
            var found = _pathsInWave.Find(p => p.pathData.id == path.id);
            if(found != null)
            {
                found.pathData = path;
                EventDispatcher.TriggerEvent(EventMessages.SET_PATH_FROM_UI_TO_WAVE, Tuple.Create<int, PathData>(found.index, path));
            }
        }

        public List<PathData> GetListPathInGroup(string key)
        {
            var newArr = new PathData[_pathGroups[key].Count];
            _pathGroups[key].CopyTo(newArr);
            List<PathData> newList = new();
            foreach(PathData pathData in newArr)
            {
                newList.Add(pathData);
            }
            return newList;
        }

        private void OnMovePath(IMessage message)
        {
            var data = (Tuple<int, Transform[]>)message.Data;
            var index = data.Item1;
            if (!itemsdict.ContainsKey(index)) return;
            var pathItem = itemsdict[index];
            var pathInWave = pathItem.GetPathInWave();
            List<Transform> list = new List<Transform>(data.Item2);
            list.RemoveAt(data.Item2.Length - 1);
            list.RemoveAt(0);
            var offset = WaveManager.Instance.GetPreviewPanelOffset();
            for (var i = 0; i < list.Count; i++)
            {
                if (i >= pathInWave.pathData.points.Count || i >= list.Count) break;
                pathInWave.pathData.points[i].position = list[i].position - offset;
            }

            UpdateData(pathInWave);
        }
    }
}

