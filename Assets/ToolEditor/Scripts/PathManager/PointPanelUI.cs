using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Game02ToolEditor
{
    public class PointPanelUI : MonoBehaviour
    {
        [SerializeField] private GameObject pointItemPrefab;

        [SerializeField] private Transform pointItemsContainer;

        private List<PointItem> pointItems = new List<PointItem>();

        // Start is called before the first frame update
        void Start()
        {
            EventDispatcher.AddListener(EventMessages.ON_POINT_MOVED, UpdateUI);
            EventDispatcher.AddListener(EventMessages.ON_DELETE_POINT, OnDeletePoint);
            //EventDispatcher.AddListener(EventMessages.SET_PATH_FROM_UI, OnSetPathfromUI);
        }

        private void OnDisable()
        {
            //eventPointMoved.RemoveListener(UpdateUI);
        }

        // Update is called once per frame
        void Update()
        {

        }

        private void UpdateUI(object pointData)
        {
            var points = (Transform[])pointData;
            List<Transform> list = new List<Transform>(points);
            list.RemoveAt(points.Length - 1);
            list.RemoveAt(0);
            points = list.ToArray();
            for (int i = 0; i < points.Length; i++)
            {
                if (pointItems.Count <= i)
                {
                    var pointItemObj = Instantiate(pointItemPrefab, pointItemsContainer);
                    pointItemObj.gameObject.SetActive(true);
                    if (pointItemObj.TryGetComponent(out PointItem pointItem))
                    {
                        pointItems.Add(pointItem);
                        pointItem.UpdateUI(points[i].position, i);
                    }
                }
                else
                {
                    pointItems[i].UpdateUI(points[i].position, i);
                }
            }

            for (var i = 0; i < pointItems.Count; i++)
            {
                if (i < points.Length)
                {
                    pointItems[i].gameObject.SetActive(true);
                }
                else
                {
                    pointItems[i].gameObject.SetActive(false);
                }
            }
        }

        public void OnSetPathfromUI(PathData path)
        {
            var points = path.points;
            for (int i = 0; i < points.Count; i++)
            {
                if (pointItems.Count <= i)
                {
                    var pointItemObj = Instantiate(pointItemPrefab, pointItemsContainer);
                    pointItemObj.gameObject.SetActive(true);
                    if (pointItemObj.TryGetComponent(out PointItem pointItem))
                    {
                        pointItems.Add(pointItem);
                        pointItem.UpdateUI(points[i].position, i);
                        pointItem.UpdateSpeed(points[i].speed);
                    }
                }
                else
                {
                    pointItems[i].UpdateUI(points[i].position, i);
                    pointItems[i].UpdateSpeed(points[i].speed);
                }
            }
            for(var i = 0; i < pointItems.Count; i++)
            {
                if (i < points.Count)
                {
                    pointItems[i].gameObject.SetActive(true);
                } else
                {
                    pointItems[i].gameObject.SetActive(false);
                }
            }
        }

        private void OnDeletePoint(object data)
        {
            var index = (int)data;
            pointItems.RemoveAt(index);
        }

        public List<PointData> GetPoints() {
            var listPoints = new List<PointData>();
            for(int i = 0; i < pointItems.Count; i++)
            {
                var pointItem = pointItems[i];
                if (!pointItem.gameObject.activeInHierarchy) continue; 
                Vector3 pointPos = new Vector3(float.Parse(pointItem.xInput.text), float.Parse(pointItem.yInput.text), 0);
                var pointData = new PointData();
                pointData.position = pointPos;
                pointData.speed = float.Parse(pointItem.speedInput.text);
                pointData.index = i;
                listPoints.Add(pointData);
            }
            return listPoints;
        }

        public void ClearPanel()
        {
            for(int i = 0; i < pointItems.Count; i++)
            {
                Destroy(pointItems[i].gameObject);
            }
            pointItems.Clear();
        }

        public int GetCountPoints()
        {
            return pointItems.Count;
        }
    }
}