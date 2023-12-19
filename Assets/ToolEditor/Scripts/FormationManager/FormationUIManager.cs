using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityGoogleDrive;

namespace Game02ToolEditor
{
    public class FormationUIManager : MonoBehaviour
    {
        [SerializeField] private GridToolEditor gridToolEditor;

        [Header("Buttons")]
        public Button btnNewFormation;

        public Button btnGenerateGrid;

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

        public TMP_InputField inputFormationName;

        public TMP_InputField inputFormationId;

        public TMP_InputField inputGroupName;

        [Header("Grid Input")]
        public TMP_InputField inputRow;
        public TMP_InputField inputCol;
        public TMP_InputField inputSpacingX;
        public TMP_InputField inputSpacingY;

        [Header("Formation List")]
        public FormationListUI formationList;

        public RectTransform screenCapture;

        private FormationData _formation;

        void Start()
        {
            btnGenerateGrid.onClick.AddListener(OnGenerateGrid);
            btnSave.onClick.AddListener(CaptureImage);
            btnFlip.onClick.AddListener(OnFlipClicked);
            btnDuplicate.onClick.AddListener(OnDuplicateClicked);
            btnDelete.onClick.AddListener(OnDeleteClicked);
            btnBrowser.onClick.AddListener(OnBrowserClicked);
            btnNewFormation.onClick.AddListener(OnNewFormationClicked);
            EventDispatcher.AddListener(EventMessages.SET_FORMATION_FROM_UI, OnSetFormationfromUI);

            btnBack.onClick.AddListener(OnBtnBack);

            //btnCapture.onClick.AddListener(CaptureImage);
        }

        private void OnGenerateGrid()
        {
            int row = int.Parse(inputRow.text);
            int col = int.Parse(inputCol.text);
            float spacingX = float.Parse(inputSpacingX.text);
            float spacingY = float.Parse(inputSpacingY.text);
            gridToolEditor.GenerateGrid(row, col);
            gridToolEditor.UpdateUI(col, row, spacingX, spacingY);
        }

        private void OnSaveClicked()
        {
            if (string.IsNullOrEmpty(inputFormationName.text))
            {
                Debug.LogError("Please enter formation name");
                GameServiceManager.Instance.ShowFloatMessage("Please enter formation name");
                return;
            }
            
            var lastId = !string.IsNullOrEmpty(DataManagerLocal.Instance.savedFormations.curId.ToString()) ? DataManagerLocal.Instance.savedFormations.curId : -1;
            var gridData = gridToolEditor.GetGridData();
            
            var formationData = new FormationData();
            formationData.formation = JsonConvert.SerializeObject(gridData, Formatting.Indented);
            formationData.name = inputFormationName.text;
            formationData.imagePath = inputImagePath.text;
            formationData.id = (string.IsNullOrEmpty(inputFormationId.text) || int.Parse(inputFormationId.text) <= 0) ? ++lastId : int.Parse(inputFormationId.text);
            formationData.spacing = new Vector2(float.Parse(inputSpacingX.text), float.Parse(inputSpacingY.text));
            formationData.enemyCount = gridToolEditor.enemyCount;
            inputFormationId.text = formationData.id.ToString();
            formationData.groupName = inputGroupName.text;
            var found = DataManagerLocal.Instance.savedFormations.formations != null ? DataManagerLocal.Instance.savedFormations.formations.Find(p => p.id == formationData.id) : null;
            if (found != null)
            {
                var foundByNameAndID = DataManagerLocal.Instance.savedFormations.formations != null ? DataManagerLocal.Instance.savedFormations.formations.Find(p => p.name == inputFormationName.text && p.id != found.id) : null;
                if (foundByNameAndID != null)
                {
                    Debug.LogError("Trung ten");
                    GameServiceManager.Instance.ShowFloatMessage($"Name is already used for Formation: {foundByNameAndID.id}");
                    return;
                }
                found.name = inputFormationName.text;
                found.formation = JsonConvert.SerializeObject(gridData, Formatting.Indented);
                found.imagePath = inputImagePath.text;
                found.spacing = new Vector2(float.Parse(inputSpacingX.text), float.Parse(inputSpacingY.text));
                found.enemyCount = gridToolEditor.enemyCount;
                found.groupName = inputGroupName.text;
                formationList.UpdateItemUI(found); // List Formation
            }
            else
            {
                var foundByName = DataManagerLocal.Instance.savedFormations.formations != null ? DataManagerLocal.Instance.savedFormations.formations.Find(p => p.name == inputFormationName.text) : null;
                if (foundByName != null)
                {
                    Debug.LogError("Trung ten");
                    GameServiceManager.Instance.ShowFloatMessage("Name is already used");
                    return;
                }
                if (DataManagerLocal.Instance.savedFormations.formations == null) DataManagerLocal.Instance.savedFormations.formations = new List<FormationData>();
                DataManagerLocal.Instance.savedFormations.formations.Insert(0, formationData);
                formationList.UpdateNewItem(formationData); // List Formation
                DataManagerLocal.Instance.savedFormations.curId = lastId + 1;
            }

            DataManagerLocal.Instance.Save();
        }

        void OnSetFormationfromUI(object data)
        {
            /*if(gridToolEditor.GetEnemyCount() > 0)
            {
                if (string.IsNullOrEmpty(inputFormationName.text))
                {
                    GameServiceManager.Instance.ShowFloatMessage("Please enter formation name");
                    return;
                }
                OnSaveClicked();
            }*/
            _formation = (FormationData)data;
            //DataManagerLocal.Instance.SetCurrentPath(_path);
            btnDelete.interactable = true;
            var gridData = JsonConvert.DeserializeObject<string[,]>(_formation.formation); 
            gridToolEditor.GenerateGrid(gridData.GetLength(0), gridData.GetLength(1));
            gridToolEditor.UpdateGrid(gridData);
            var sx = _formation.spacing != null && _formation.spacing.x > 0 ? _formation.spacing.x : 10f;
            var sy = _formation.spacing != null && _formation.spacing.y > 0 ? _formation.spacing.y : 10f;
            gridToolEditor.UpdateUI(gridData.GetLength(0), gridData.GetLength(1), sx, sy);
            inputFormationName.text = _formation.name;
            inputImagePath.text = _formation.imagePath;
            inputFormationId.text = _formation.id.ToString();
            inputGroupName.text = _formation.groupName;

            inputCol.text = $"{gridData.GetLength(0)}";
            inputRow.text = $"{gridData.GetLength(1)}";
            inputSpacingX.text = $"{sx}";
            inputSpacingY.text = $"{sy}";
        }

        void OnFlipClicked()
        {
            gridToolEditor.FlipGrid();
        }

        void OnDeleteClicked()
        {
            if (_formation == null) return;
            ClearUI();
            formationList.RemoveAt(_formation.id);
            var found = DataManagerLocal.Instance.savedFormations.formations != null ? DataManagerLocal.Instance.savedFormations.formations.FindIndex(p => p.id == _formation.id) : 0;
            DataManagerLocal.Instance.savedFormations.formations.RemoveAt(found);
            DataManagerLocal.Instance.Save();
            _formation = null;
        }

        void ClearUI()
        {
            gridToolEditor.ClearGrid();
            inputImagePath.text = "";
            inputFormationName.text = "";
            inputGroupName.text = "";
            inputRow.text = "7";
            inputCol.text = "7";
            inputSpacingX.text = "10";
            inputSpacingY.text = "10";
            inputFormationId.text = "0";
            btnDelete.interactable = false;
        }

        void OnDuplicateClicked()
        {
            if (_formation == null) return;
            var maxIndex = -1;
            var isDup = Regex.IsMatch(_formation.name, @"-Dup");
            string[] pathNameParts = _formation.name.Split("-Dup");
            if (isDup)
            {
                var found = DataManagerLocal.Instance.savedFormations.formations.FindAll(p => Regex.IsMatch(p.name, pathNameParts[0] + @"-Dup"));
                if (found.Count >= 1) maxIndex = found.Count;
            }

            if (maxIndex == -1)
            {
                inputFormationName.text = $"{_formation.name}-Dup";
            }
            else
            {
                inputFormationName.text = $"{pathNameParts[0]}-Dup ({ maxIndex})";
            }
            var lastId = !string.IsNullOrEmpty(DataManagerLocal.Instance.savedFormations.curId.ToString()) ? DataManagerLocal.Instance.savedFormations.curId : -1;
            inputFormationId.text = $"{++lastId}";
            OnSaveClicked();
        }

        private void OnBrowserClicked()
        {
            browserTest.OpenBrowser();
        }

        private void OnNewFormationClicked()
        {
            ClearUI();
            formationList.UnSelect();
            _formation = null;
        }

        private void OnBtnBack()
        {
            SceneManager.LoadScene("TitleScene");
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
            for (var i = 0; i < corners.Length; i++)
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
            var lastId = !string.IsNullOrEmpty(DataManagerLocal.Instance.savedFormations.curId.ToString()) ? DataManagerLocal.Instance.savedFormations.curId : -1;
            var id = (string.IsNullOrEmpty(inputFormationId.text) || int.Parse(inputFormationId.text) <= 0) ? ++lastId : int.Parse(inputFormationId.text);
            var file = new UnityGoogleDrive.Data.File { Name = $"Formation_{id}.png", Content = byteArray, Parents = parents.ToList() };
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