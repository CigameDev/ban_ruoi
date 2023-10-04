using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


namespace Game02ToolEditor
{
    public class TitleSceneUI : MonoBehaviour
    {
        [SerializeField] private Button btnCreatePath;
        [SerializeField] private Button btnCreateFormation;
        [SerializeField] private Button btnCreateMap;

        // Start is called before the first frame update
        void Start()
        {
            btnCreatePath.onClick.AddListener(OnBtnCreatePath);
            btnCreateFormation.onClick.AddListener(OnBtnCreateFormation);
            btnCreateMap.onClick.AddListener(OnBtnCreateMap);
        }

        // Update is called once per frame
        void Update()
        {

        }

        void OnBtnCreatePath() {
            SceneManager.LoadScene("PathScene");
        }

        void OnBtnCreateFormation() {
            SceneManager.LoadScene("FormationScene");
        }

        void OnBtnCreateMap() {
            SceneManager.LoadScene("MapScene");
        }
    }
}