using Game02ToolEditor;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingManager : MonoBehaviour
{
    [SerializeField] Image fillLoadingImage;
    [SerializeField] TextMeshProUGUI loadingText;
    private string[]textString = new string[] {"Loading","Loading.","Loading..","Loading..."};

    private void Awake()
    {
        fillLoadingImage.fillAmount = 0;
        
    }
    private void Start()
    {
        fillLoadingImage.fillAmount = 0;
        StartCoroutine(LoadMap());
        StartCoroutine(Loading());
        StartCoroutine(LoadingText());
    }

    private IEnumerator Loading()
    {
        float timeCount = 0f;
        float timeLoading = 10f;
        while (timeCount < timeLoading)
        {
            timeCount += Time.deltaTime;
            yield return null;
            fillLoadingImage.fillAmount = timeCount /timeLoading;
        }
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene("HomeScene");
    }

    private IEnumerator LoadMap()
    {
        yield return new WaitUntil(() => { return MapManager.Instance.GetMaps() != null; });
        var _maps = MapManager.Instance.GetMaps();
    }    

    private IEnumerator LoadingText()
    {
        int count = 0;
        while (true)
        {
            loadingText.text = textString[count++];
            if (count == 4) count = 0;
            yield return new WaitForSeconds(0.5f);
        }
    }    
}
