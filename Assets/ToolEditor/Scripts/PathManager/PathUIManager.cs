using com.ootii.Messages;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityGoogleDrive;

namespace Game02ToolEditor
{
    public class PathUIManager : MonoBehaviour
    {
        [Header ("Buttons")]
        public Button btnNewPath;

        public Button btnAddPoint;

        public Button btnFlip;

        public Button btnSave;

        public Button btnDelete;

        public Button btnDuplicate;

        public Button btnBrowser;

        public FileBrowserTest browserTest;

        public Button btnPreview;

        public Button btnBack;

        public Button btnCapture;

        [Header("InputField")]

        public TMP_InputField inputImagePath;

        public TMP_InputField inputPathName;

        public TMP_InputField inputPathId;

        public TMP_InputField inputLoopPoint;

        public TMP_InputField inputLoopSpeed;

        public TMP_InputField inputTotalTime;

        public TMP_InputField inputTotalLoopTime;

        public TMP_InputField inputGroupName;

        [Header("External Panel")]

        public PathToolEdior pathToolEditor;

        public GameObject previewPanel;

        [Header("Panel")]

        public PointPanelUI pointPanel;

        public PathsPanelUI pathsPanel;

        public RectTransform screenCapture;

        public bool isEditMode;

        private UnityEvent<object> eventDeletePoint;

        private PathData _path;

        // Start is called before the first frame update
        void Start()
        {
            btnAddPoint.onClick.AddListener(OnAddPointClicked);
            btnFlip.onClick.AddListener(OnFlipClicked);
            EventDispatcher.RegisterListener(EventMessages.ON_DELETE_POINT);
            

            btnSave.onClick.AddListener(CaptureImage);
            btnDelete.interactable = false;
            btnDelete.onClick.AddListener(OnDeleteClicked);
            btnDuplicate.onClick.AddListener(OnDuplicateClicked);
            btnBrowser.onClick.AddListener(OnBrowserClicked);
            btnNewPath.onClick.AddListener(OnNewPathClicked);
            btnPreview.onClick.AddListener(OnPreviewClicked);
            

            //Register Listener
            EventDispatcher.RegisterListener(EventMessages.POINT_CHANGE_POSITION);
            

            btnBack.onClick.AddListener(OnBtnBack);

            btnCapture.onClick.AddListener(CaptureImage);
        }

        private void OnEnable()
        {
            EventDispatcher.AddListener(EventMessages.ON_DELETE_POINT, OnDeletePoint);
            MessageDispatcher.AddListener(EventMessages.SET_PATH_FROM_UI, OnSetPathfromUI);
            EventDispatcher.AddListener(EventMessages.POINT_CHANGE_POSITION, OnPointChangePosition);
        }

        private void OnDisable()
        {
            MessageDispatcher.RemoveListener(EventMessages.SET_PATH_FROM_UI, OnSetPathfromUI);
            EventDispatcher.RemoveListener(EventMessages.ON_DELETE_POINT, OnDeletePoint);
            EventDispatcher.RemoveListener(EventMessages.POINT_CHANGE_POSITION, OnPointChangePosition);
        }

        // Update is called once per frame
        void Update()
        {

        }

        void OnAddPointClicked()
        {
            pathToolEditor.AddPoint();
        }

        void OnFlipClicked()
        {
            pathToolEditor.FlipPath();
        }

        void OnDeletePoint(object data)
        {
            var index = (int)data;
            pathToolEditor.RemovePoint(index);
        }

        void OnSaveClicked()
        {
            if (string.IsNullOrEmpty(inputPathName.text))
            {
                Debug.LogError("Please enter path name");
                GameServiceManager.Instance.ShowFloatMessage("Please enter path name");
                return;
            }
            
            var lastId = !string.IsNullOrEmpty(DataManagerLocal.Instance.savePaths.curId.ToString())? DataManagerLocal.Instance.savePaths.curId:-1;
            var listPoints = pointPanel.GetPoints();
            for(int i = 0; i < listPoints.Count; i++)
            {
                var point = listPoints[i];
                List<Vector3> s = pathToolEditor.GetLinePointsByIndex(i);
                point.UpdateSegments(s);
            }
            var pathData = new PathData();
            pathData.points = listPoints;
            pathData.name = inputPathName.text;
            pathData.imagePath = inputImagePath.text;
            pathData.id = (string.IsNullOrEmpty(inputPathId.text) || int.Parse(inputPathId.text) <= 0)? ++lastId:int.Parse(inputPathId.text);
            inputPathId.text = pathData.id.ToString();
            pathData.loopStartIndex = int.Parse(inputLoopPoint.text);
            pathData.loopSpeed = float.Parse(inputLoopSpeed.text);
            pathData.isLoop = pathData.loopStartIndex > 0 ? true : false;
            pathData.totalTime = float.Parse(inputTotalTime.text);
            pathData.totalLoopTime = float.Parse(inputTotalLoopTime.text);
            pathData.groupName = inputGroupName.text;
            var found = DataManagerLocal.Instance.savePaths.paths != null?DataManagerLocal.Instance.savePaths.paths.Find(p => p.id == pathData.id):null;
            if (found != null)
            {
                var foundByNameAndID = DataManagerLocal.Instance.savePaths.paths != null ? DataManagerLocal.Instance.savePaths.paths.Find(p => p.name == inputPathName.text && p.id != found.id) : null;
                if (foundByNameAndID != null)
                {
                    Debug.LogError("Trung ten");
                    GameServiceManager.Instance.ShowFloatMessage($"Name is already used for Path: {foundByNameAndID.id}");
                    return;
                }
                found.name = inputPathName.text;
                found.points = listPoints;
                found.imagePath = inputImagePath.text;
                found.loopStartIndex = int.Parse(inputLoopPoint.text);
                found.loopSpeed = float.Parse(inputLoopSpeed.text);
                found.isLoop = found.loopStartIndex > 0 ? true : false;
                found.totalTime = float.Parse(inputTotalTime.text);
                found.totalLoopTime = float.Parse(inputTotalLoopTime.text);
                found.groupName = inputGroupName.text;
                pathsPanel.UpdateItemUI(found);
            } else
            {
                var foundByName = DataManagerLocal.Instance.savePaths.paths != null ? DataManagerLocal.Instance.savePaths.paths.Find(p => p.name == inputPathName.text) : null;
                if (foundByName != null)
                {
                    Debug.LogError("Trung ten");
                    GameServiceManager.Instance.ShowFloatMessage("Name is already used");
                    return;
                }
                if (DataManagerLocal.Instance.savePaths.paths == null) DataManagerLocal.Instance.savePaths.paths = new List<PathData>();
                DataManagerLocal.Instance.savePaths.paths.Insert(0,pathData);
                pathsPanel.UpdateNewItem(pathData);
                DataManagerLocal.Instance.savePaths.curId = lastId + 1;
                Debug.Log(++lastId);
            }
            
            DataManagerLocal.Instance.Save();
        }

        void OnSetPathfromUI(IMessage data) {
            /*if(pointPanel.GetCountPoints() > 0)
            {
                OnSaveClicked();
                if (string.IsNullOrEmpty(inputPathName.text))
                {
                    return;
                }
            }*/
            _path = (PathData)data.Data;
            DataManagerLocal.Instance.SetCurrentPath(_path);
            btnDelete.interactable = true;
            pathToolEditor.SetPathfromUI(_path.points, _path.isLoop, _path.loopStartIndex);
            inputPathName.text = _path.name;
            inputImagePath.text = _path.imagePath;
            inputLoopPoint.text = _path.loopStartIndex.ToString();
            inputLoopSpeed.text = _path.loopSpeed.ToString();
            inputPathId.text = _path.id.ToString();
            inputTotalTime.text = _path.totalTime.ToString();
            inputTotalLoopTime.text = _path.totalLoopTime.ToString();
            inputGroupName.text = _path.groupName;
            pointPanel.OnSetPathfromUI(_path);
        }

        public void OnSetPathfromUI(PathData path)
        {
            _path = path;
            //DataManagerLocal.Instance.SetCurrentPath(_path);
            btnDelete.interactable = true;
            pathToolEditor.SetPathfromUI(path.points, path.isLoop, path.loopStartIndex);
            inputPathName.text = path.name;
            inputImagePath.text = path.imagePath;
            inputLoopPoint.text = path.loopStartIndex.ToString();
            inputLoopSpeed.text = path.loopSpeed.ToString();
            inputPathId.text = path.id.ToString();
            inputTotalTime.text = path.totalTime.ToString();
            inputTotalLoopTime.text = path.totalLoopTime.ToString();
            inputGroupName.text = path.groupName;
            pointPanel.OnSetPathfromUI(path);
        }

        public void OnLoopStartIndexChange()
        {
            var index = int.Parse(inputLoopPoint.text);
            pathToolEditor.EnableLoop(index > 0, index);
        }

        void OnDeleteClicked()
        {
            if (_path == null) return;
            ClearUI();
            pathsPanel.RemovePath(_path);
            var found = DataManagerLocal.Instance.savePaths.paths != null ? DataManagerLocal.Instance.savePaths.paths.FindIndex(p => p.id == _path.id) : 0;
            DataManagerLocal.Instance.savePaths.paths.RemoveAt(found);
            DataManagerLocal.Instance.Save();
            _path = null;
        }

        void OnDuplicateClicked()
        {
            if (_path == null) return;
            var maxIndex = -1;
            var isDup = Regex.IsMatch(_path.name, @"-Dup");
            string[] pathNameParts = _path.name.Split("-Dup");
            if (isDup)
            {
                var found = DataManagerLocal.Instance.savePaths.paths.FindAll(p => Regex.IsMatch(p.name, pathNameParts[0]+@"-Dup"));
                if (found.Count >= 1) maxIndex = found.Count;
            }
            
            if (maxIndex == -1)
            {
                inputPathName.text = $"{_path.name}-Dup";
            } else
            {
                inputPathName.text = $"{pathNameParts[0]}-Dup ({ maxIndex})"; 
            }
            Debug.Log(DataManagerLocal.Instance.savePaths.curId.ToString());
            var lastId = !string.IsNullOrEmpty(DataManagerLocal.Instance.savePaths.curId.ToString()) ? DataManagerLocal.Instance.savePaths.curId : -1;
            inputPathId.text = $"{++lastId}";
            OnSaveClicked();
        }

        private void OnBrowserClicked()
        {
            browserTest.OpenBrowser();
        }

        private void OnNewPathClicked()
        {
            ClearUI();
            pathsPanel.UnSelectPaths();
            _path = null;
        }

        private void ClearUI()
        {
            pointPanel.ClearPanel();
            pathToolEditor.ClearPath();
            inputImagePath.text = "";
            inputPathName.text = "";
            inputLoopPoint.text = "0";
            inputLoopSpeed.text = "0";
            inputPathId.text = "0";
            btnDelete.interactable = false;
        }

        private void OnPointChangePosition(object data)
        {
            var pointData = (PointData)data;
            pathToolEditor.PointPositionChanged(pointData);
        }

        private void OnPreviewClicked()
        {
            previewPanel.gameObject.SetActive(!previewPanel.activeInHierarchy);
        }

        private void OnBtnBack()
        {
            if (!isEditMode)
            {
                SceneManager.LoadScene("TitleScene");
            } else
            {
                gameObject.SetActive(false);
                pathToolEditor.gameObject.SetActive(false);
                MessageDispatcher.SendMessage(this,EventsMessages.ON_EDIT_PATH_CLOSE, _path, 0f);
            }
        }

        public void CaptureImage()
        {
            
            StartCoroutine("TakeSnapShotAndSave");
        }

        public IEnumerator TakeSnapShotAndSave()
        {
            //Code will throw error at runtime if this is removed
            yield return new WaitForEndOfFrame();

            //Get the corners of RectTransform rect and store it in a array vector
            Vector3[] corners = new Vector3[4];
            Vector3[] cornersUI = new Vector3[4];
            screenCapture.GetWorldCorners(corners);
            for(var i = 0; i < corners.Length; i++)
            {
                var corner = corners[i];
                corner = Camera.main.WorldToScreenPoint(corner);
                cornersUI[i] = corner;
            }
            int width = ((int)cornersUI[3].x - (int)cornersUI[0].x);
            int height = (int)cornersUI[1].y - (int)cornersUI[0].y;
            var startX = cornersUI[0].x;
            var startY = cornersUI[0].y;

            //Make a temporary texture and read pixels from it
            Texture2D ss = new Texture2D(width, height, TextureFormat.RGB24, false);
            ss.ReadPixels(new Rect(startX, startY, width, height), 0, 0);
            ss.Apply();

            //Debug.Log("Start X : " + startX + " Start Y : " + startY);
            //Debug.Log("Screen Width : " + Screen.width + " Screen Height : " + Screen.height);
            //Debug.Log("Texture Width : " + width + " Texture Height : " + height);

            //Save the screenshot to disk
            byte[] byteArray = ss.EncodeToPNG();
            string savePath = Application.persistentDataPath + "/ScreenshotSave.png";
            //System.IO.File.WriteAllBytes(savePath, byteArray);
            Debug.Log("Screenshot Path : " + savePath);
            var parents = new string[] { "1Ox6BjFwCgL4uTAXsIKs6Qr2XpCCSXEAl" };
            var lastId = !string.IsNullOrEmpty(DataManagerLocal.Instance.savePaths.curId.ToString()) ? DataManagerLocal.Instance.savePaths.curId : -1;
            var id = (string.IsNullOrEmpty(inputPathId.text) || int.Parse(inputPathId.text) <= 0) ? ++lastId : int.Parse(inputPathId.text);
            var file = new UnityGoogleDrive.Data.File { Name = $"Image_{id}.png", Content = byteArray, Parents = parents.ToList() };
            var request = GoogleDriveFiles.Create(file);
            request.Fields = new List<string> { "id" };
            GameServiceManager.Instance.ShowLoading();
            yield return request.Send();
            Debug.Log(request.ResponseData.Id);
            GameServiceManager.Instance.ShowLoading(false);
            inputImagePath.text = request.ResponseData.Id;
            // Destroy texture to avoid memory leaks
            Destroy(ss);
            OnSaveClicked();
        }
    }
}