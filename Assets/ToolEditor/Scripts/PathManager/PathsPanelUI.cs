using com.ootii.Messages;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game02ToolEditor
{
    public class PathsPanelUI : MonoBehaviour
    {
        public TMP_InputField inputSearch;

        [SerializeField] private PathItem pathItemPrefab;
        [SerializeField] private Transform pathItemContainer;
        [SerializeField] private Toggle toggleSortByName;
        [SerializeField] private TMP_Dropdown groupDropdown;

        private List<PathItem> pathItems = new List<PathItem>();
        private List<PathData> _paths;
        private Dictionary<string, List<PathData>> _pathGroups = new();
        // Start is called before the first frame update
        void Start()
        {
            EventDispatcher.RegisterListener(EventMessages.SET_PATH_FROM_UI);
            EventDispatcher.AddListener(EventMessages.LOAD_PATH_DATA_COMPLETE, OnDataLoaded);
            toggleSortByName.onValueChanged.AddListener(OnSortByName);
            groupDropdown.onValueChanged.AddListener(OnSelectGroup);
            StartCoroutine("LoadData");
        }

        IEnumerator LoadData()
        {
            yield return new WaitUntil(()=> DataManagerLocal.Instance.savePaths != null);
            var pathData = DataManagerLocal.Instance.savePaths;
            SetGroupPaths(pathData.paths);
            _paths = pathData.paths;
            UpdateUI(pathData.paths);
        }
        /*private void OnEnable()
        {
            UpdateUI(DataManagerLocal.Instance.savePaths.paths);
        }*/

        // Update is called once per frame
        internal void UpdateUI(List<PathData> paths, bool sortByName = false)
        {
           
            if (paths == null) return;
            for (int i = 0; i < paths.Count; i++)
            {
                if (pathItems.Count <= i)
                {
                    var pathItemObj = Instantiate(pathItemPrefab, pathItemContainer);
                    pathItemObj.gameObject.SetActive(true);
                    if (pathItemObj.TryGetComponent(out PathItem pathItem))
                    {
                        pathItems.Add(pathItem);
                        pathItem.UpdateUI(paths[i]);
                    }
                }
                else
                {
                    pathItems[i].UpdateUI(paths[i]);
                }
            }

           

            for (var i = 0; i < pathItems.Count; i++)
            {
                if (i < paths.Count)
                {
                    pathItems[i].gameObject.SetActive(true);
                }
                else
                {
                    pathItems[i].gameObject.SetActive(false);
                }
            }

            if (sortByName)
            {
                pathItems = pathItems.OrderBy(m => m.GetPathData().name).ToList();
                var i = 0;
                foreach (PathItem item in pathItems)
                {
                    if (item.gameObject.activeSelf)
                    {
                        item.transform.SetSiblingIndex(i);
                        i++;
                    } else
                    {
                        item.transform.SetSiblingIndex(99);
                    }
                }
            }
        }

        public void UpdateNewItem(PathData path)
        {
            var pathItemObj = Instantiate(pathItemPrefab, pathItemContainer);
            pathItemObj.gameObject.SetActive(true);
            pathItemObj.transform.SetSiblingIndex(0);
            if (pathItemObj.TryGetComponent(out PathItem pathItem))
            {
                pathItems.Insert(0,pathItem);
                pathItem.UpdateUI(path);
                pathItem.SetItemActive();
            }
        }

        public void UpdateItemUI(PathData path)
        {
            var item = pathItems.Find(p => p.GetPathData().id == path.id);
            item.UpdateUI(path);
        }

        public void RemovePath(PathData path)
        {
            var found = pathItems.FindIndex(p => p.GetPathData().id == path.id);
            Destroy(pathItems[found].gameObject);
            pathItems.RemoveAt(found);
        }

        void OnDataLoaded(object data)
        {
            var pathData = (SavedPaths)data;
            UpdateUI(pathData.paths);
        }

        public void SetPath(PathData path)
        {
            MessageDispatcher.SendMessage(this,EventMessages.SET_PATH_FROM_UI, path,0f);
        }

        public void Search()
        {
            string searchText = inputSearch.text;
            int textLength = searchText.Length;
            foreach (PathItem ele in pathItems) 
            {
                var name = ele.GetPathData().name;
                if (textLength <= name.Length && searchText.ToLower() == name.Substring(0, textLength).ToLower() || name.Contains(searchText))
                {
                    ele.gameObject.SetActive(true);
                } else
                {
                    ele.gameObject.SetActive(false);
                }
            }
        }

        public void UnSelectPaths()
        {
            for(var i = 0; i < pathItems.Count; i++)
            {
                pathItems[i].SetItemActive(false);
            }
        }

        public void OnSortByName(bool isCheck)
        {
            var valueText = groupDropdown.options[groupDropdown.value].text;
            var paths = _paths;
            if (_pathGroups.ContainsKey(valueText))
            {
                paths = _pathGroups[valueText];
            }
            UpdateUI(paths, isCheck);
        }

        public void OnSelectGroup(int value)
        {
            var valueText = groupDropdown.options[value].text;
            var paths = _paths;
            if (_pathGroups.ContainsKey(valueText))
            {
                paths = _pathGroups[valueText];
            }
            var sortByName = toggleSortByName.isOn;
            UpdateUI(paths, sortByName);
        }

        private void SetGroupPaths(List<PathData> paths)
        {
            _pathGroups = new();
            foreach (PathData path in paths)
            {
                var groupName = path.groupName;
                if (!string.IsNullOrEmpty(groupName))
                {
                    if (!_pathGroups.ContainsKey(groupName))
                    {
                        _pathGroups[groupName] = new List<PathData>();
                    }
                    if (_pathGroups.ContainsKey(groupName))
                    {
                        _pathGroups[groupName].Add(path);
                    }
                }
                else
                {
                    if (!_pathGroups.ContainsKey("Default"))
                    {
                        _pathGroups["Default"] = new List<PathData>();
                    }
                    _pathGroups["Default"].Add(path);
                }
            }
            UpdateGroupDropdown();
        }

        private void UpdateGroupDropdown()
        {
            groupDropdown.ClearOptions();
            groupDropdown.options.Add(new TMP_Dropdown.OptionData() { text = "All" });
            foreach (KeyValuePair<string, List<PathData>> group in _pathGroups)
            {
                groupDropdown.options.Add(new TMP_Dropdown.OptionData() { text = $"{group.Key}" });
            }
            groupDropdown.value = 1;
        }
    }
}