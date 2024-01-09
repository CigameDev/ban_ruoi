using SpaceShip.UI;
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
        [SerializeField] private Button btnPlay;
        [SerializeField] private Button btnResume;
        [SerializeField] private ResumePopup resumePopup;
        private object eventCommandShowBlockInput;

        // Start is called before the first frame update
        void Start()
        {
            btnCreatePath.onClick.AddListener(OnBtnCreatePath);
            btnCreateFormation.onClick.AddListener(OnBtnCreateFormation);
            btnCreateMap.onClick.AddListener(OnBtnCreateMap);
            btnPlay.onClick.AddListener(OnBtnPlay);
            btnResume.onClick.AddListener(OnResumePlay);
            GameServiceManager.Instance.ChangeResolution(GameServiceManager.Instance.EditorWaveResolutionIndex);
            resumePopup.uIElement.close();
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

        void OnBtnPlay()
        {
            SceneManager.LoadScene("SelectMapScene");
        }

        void OnResumePlay()
        {
            /*GameServiceManager.Instance.ChangeResolution(GameServiceManager.Instance.EditorPlayResolutionIndex);
            GameServiceManager.Instance.isResumeGame = true;
            SceneManager.LoadScene("GamePlay");*/
            resumePopup.Show();
        }

        public void PlayGame()
        {
            GameServiceManager.Instance.ChangeResolution(GameServiceManager.Instance.EditorPlayResolutionIndex);
            //chuyen scene
            SceneManager.LoadScene("GamePlay");
        }
    }
}