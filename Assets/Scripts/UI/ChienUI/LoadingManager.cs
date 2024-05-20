using DG.Tweening;
using Game02ToolEditor;
using ScriptableObjectArchitecture;
using SpaceShip.Data;
using SpaceShip.SO_Data;
using System;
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
    [SerializeField] GameEvent eventShowLoadingScreen;
    private string[]textString = new string[] {"Loading","Loading.","Loading..","Loading..."};

    private void Awake()
    {
        fillLoadingImage.fillAmount = 0;
    }
    private void Start()
    {
        fillLoadingImage.fillAmount = 0;
        StartCoroutine(Loading());
        StartCoroutine(LoadingText());
    }

    private IEnumerator Loading()
    {
        float timeCount = 0f;
        float timeLoading = 20f;
        bool isSetupMap = false;
        Maps map = null;
        bool loadedTime = false;
        while (true)
        {
            if(!isSetupMap)
            {
                isSetupMap = GameServiceManager.Instance != null && GameServiceManager.Instance.SetupMap();
            }
            if(map == null)
            {
                map = MapManager.Instance != null ? MapManager.Instance.GetMaps() : null;
            }
            if(!loadedTime)
            {
                loadedTime = WorldTimeAPI.Instance != null && WorldTimeAPI.Instance.IsTimeLodaed;
            }
            timeCount += Time.deltaTime;
            fillLoadingImage.fillAmount = timeCount / timeLoading;
            yield return null;
            if((isSetupMap && map!= null && loadedTime) || timeCount >= timeLoading)
            {
                break;
            }    
        }

        if (timeCount < timeLoading)
        {
            fillLoadingImage.DOFillAmount(1f, 2f).SetEase(Ease.InExpo).OnComplete(() =>
            {
                if(DataPlayer.alldata.firstTimeEnterGame)
                {
                    FirstTimeEnterGame();
                }
                else
                {
                    SceneManager.LoadScene("HomeScene");
                }
            });
        }    
        else
        {
            if (DataPlayer.alldata.firstTimeEnterGame)
            {
                FirstTimeEnterGame();
            }
            else
            {
                yield return new WaitForSeconds(1f);
                SceneManager.LoadScene("HomeScene");
            }
           
        }
    }


    private IEnumerator LoadingText()
    {
        int count = 0;
        string text = I2.Loc.LocalizationManager.GetTranslation("UI/LOADING");
        string tempText = text;
        while (true)
        {
            loadingText.text = tempText;
            tempText = tempText + ".";
            count++;
            if (count == 4)
            {
                count = 0;
                tempText = text;
            }    
            yield return new WaitForSeconds(0.5f);
        }
    }    

    private void FirstTimeEnterGame()
    {
        DataPlayer.alldata.firstTimeEnterGame = false;
        DataPlayer.SaveData();
        Maps _maps = MapManager.Instance.GetMaps();
        int curMapId = _maps.maps[0].id;
        MapManager.Instance.SetCurMap(curMapId);
        eventShowLoadingScreen?.Raise();
        SceneManager.LoadScene(GameConst.GAMEPLAY);
    }    
}
