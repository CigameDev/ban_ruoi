using com.ootii.Messages;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game02ToolEditor
{
    public class PreviewPath : MonoBehaviour
    {
        [SerializeField] private GameObject pathRendererContainer;
        [SerializeField] private GameObject pathRenderer;
        [SerializeField] private Transform previewBg;

        private Tuple<int, PathData> curPathData;
        private List<Color> cacheColors = new List<Color>();
        private Dictionary<int, PathToolEdior> pathRenderers = new Dictionary<int, PathToolEdior>();

        // Start is called before the first frame update
        void Start()
        {
            EventDispatcher.RegisterListener(EventMessages.ON_DELETE_PATH_FROM_WAVE);
            //btnAddPath.onClick.AddListener(AddNewPathRenderer);
            EventDispatcher.AddListener(EventMessages.SET_PATH_FROM_UI_TO_WAVE, OnSetPathfromUI);
            EventDispatcher.AddListener(EventMessages.ON_DELETE_PATH_FROM_WAVE, OnDeletePath);
            pathRendererContainer = GameObject.FindGameObjectWithTag("RendererContainer");
        }

        private void OnEnable()
        {
            MessageDispatcher.AddListener(EventsMessages.ON_EDIT_PATH_CLOSE, OnEditPathClose);
        }

        private void OnDisable()
        {
            MessageDispatcher.RemoveListener(EventsMessages.ON_EDIT_PATH_CLOSE, OnEditPathClose);
        }

        void OnSetPathfromUI (object data) {
            curPathData = (Tuple<int,PathData>)data;

            AddNewPathRenderer(curPathData.Item1);
        }
        void AddNewPathRenderer(int itemIndex) {
            //if (pathRenderers.ContainsKey(itemIndex) && pathRenderers[itemIndex].GetPathData().id == curPathData.Item2.id) return;
            PathToolEdior pathToolEditor;
            if (!pathRenderers.ContainsKey(itemIndex))
            {
                var pRenderer = Instantiate(pathRenderer);
                pathToolEditor = pRenderer.GetComponent<PathToolEdior>();
                pathRenderers[itemIndex] = pathToolEditor;
                pathToolEditor.SetPathData(curPathData.Item2, previewBg.position.x, previewBg.position.y);
                pathToolEditor.pathIndex = itemIndex;
                pathToolEditor.SetPathfromUI(curPathData.Item2.points, curPathData.Item2.isLoop, curPathData.Item2.loopStartIndex);
                var color = RandomColor();
                pathToolEditor.SetLineColor(color);
                
            } else
            {
                pathToolEditor = pathRenderers[itemIndex];
                pathToolEditor.pathIndex = itemIndex;
                pathToolEditor.SetPathData(curPathData.Item2, previewBg.position.x, previewBg.position.y);
                pathToolEditor.SetPathfromUI(curPathData.Item2.points, curPathData.Item2.isLoop, curPathData.Item2.loopStartIndex);
            }
            pathToolEditor.transform.SetParent(pathRendererContainer.transform);

        }

        Color RandomColor()
        {
            var color = UnityEngine.Random.ColorHSV(0f, 1f, 1f, 1f, 0.2f, 1f);
            if (cacheColors.FindIndex(c => c == color) > -1) RandomColor();
            cacheColors.Add(color);
            return color;
        }

        void OnDeletePath(object data)
        {
            var index = (int)data;
            if (pathRenderers.ContainsKey(index)) {
                Destroy(pathRenderers[index].gameObject);
                pathRenderers.Remove(index);
            }
        }

        public Vector3 GetOffset()
        {
            Vector3 offset = new Vector3(previewBg.position.x, previewBg.position.y, 0f);
            return offset;
        }

        public void OnEditPathClose(IMessage msg)
        {
            var path = (PathData)msg.Data;
            pathRendererContainer.SetActive(true);
        }

        public void StartMovePath(bool isOn)
        {
            foreach(KeyValuePair<int, PathToolEdior> pathEditor in pathRenderers)
            {
                pathEditor.Value.SetPathHandle(isOn);
            }

        }
    }
}