using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEditor;

namespace Game02ToolEditor
{
    public class MapItem : MonoBehaviour
    {
        [SerializeField] private MapList panelUI;
        [SerializeField] private TMP_Text txtMapId;
        [SerializeField] private TMP_Text txtWaveCount;
        [SerializeField] private Button btnEditMap;
        [SerializeField] private Button btnDeleteMap;
        [SerializeField] private Button btnDuplicate;
        [SerializeField] private Button btnPreview;
        [SerializeField] private bool isPlayMode;

        private MapData _map;

        private void Start()
        {
            btnEditMap.onClick.AddListener(OnEditMapClicked);
            btnDeleteMap.onClick.AddListener(OnDeleteMapClicked);
            if(btnDuplicate != null) btnDuplicate.onClick.AddListener(OnDuplicate);
            if (btnPreview != null) btnPreview.onClick.AddListener(OnPreview);
        }

        public void UpdateUI(MapData map)
        {
            _map = map;
            txtMapId.text = $"{map.id}";
            txtWaveCount.text = $"{map.waveIds.Count}";

        }

        void OnEditMapClicked()
        {
            MapManager.Instance.SetCurMap(_map);
            SceneManager.LoadScene("MapEditScene");
        }

        void OnDeleteMapClicked()
        {
            MapManager.Instance.RemoveMap(_map);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        void OnPreview()
        {
            MapManager.Instance.SetCurMap(_map);
            GameServiceManager.Instance.isResumeGame = false;
            
            if (!isPlayMode)
            {
                SceneManager.LoadScene("PreviewScene");
            } else
            {

                SceneManager.LoadScene("GamePlay");
                
            }
            GameServiceManager.Instance.ChangeResolution(GameServiceManager.Instance.EditorPlayResolutionIndex);
        }

        void OnDuplicate()
        {
            panelUI.DuplicateMap(_map);
        }
       
    }
}