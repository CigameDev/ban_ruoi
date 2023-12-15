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

        private List<PathItem> pathItems = new List<PathItem>();
        private List<PathData> _paths;
        // Start is called before the first frame update
        void Start()
        {
            EventDispatcher.RegisterListener(EventMessages.SET_PATH_FROM_UI);
            EventDispatcher.AddListener(EventMessages.LOAD_PATH_DATA_COMPLETE, OnDataLoaded);
            toggleSortByName.onValueChanged.AddListener(OnSortByName);
            StartCoroutine("LoadData");
        }

        IEnumerator LoadData()
        {
            yield return new WaitUntil(()=> DataManagerLocal.Instance.savePaths != null);
            var pathData = DataManagerLocal.Instance.savePaths;
            UpdateUI(pathData.paths);
        }
        /*private void OnEnable()
        {
            UpdateUI(DataManagerLocal.Instance.savePaths.paths);
        }*/

        // Update is called once per frame
        internal void UpdateUI(List<PathData> paths, bool sortByName = false)
        {
            _paths = paths;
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

            if (sortByName)
            {
                pathItems = pathItems.OrderBy(m => m.GetPathData().name).ToList();
                var i = 0;
                foreach (PathItem item in pathItems)
                {
                    item.transform.SetSiblingIndex(i);
                    i++;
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
            UpdateUI(_paths, isCheck);
        }
    }
}