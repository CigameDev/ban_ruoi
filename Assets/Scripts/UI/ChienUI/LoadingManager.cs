using DG.Tweening;
using Game02ToolEditor;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.Data;
using SpaceShip.SO_Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingManager : MonoBehaviour
{
    [SerializeField] Image fillLoadingImage;
    [SerializeField] TextMeshProUGUI loadingText;
    [SerializeField] EnergySO energySO;
    [SerializeField] GameEvent eventShowLoadingScreen;
    public GameEvent eventLoginGame;
    private string[] textString = new string[] {"Loading","Loading.","Loading..","Loading..."};
    private Inventory inventory;
    private BaseItem energyItem;
    private void Awake()
    {
        fillLoadingImage.fillAmount = 0;
        Debug.unityLogger.logEnabled = false;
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
        float timeLoading = 10f;
        bool isSetupMap = false;
        Maps map = null;
        bool loadedTime = false;
        while (true)
        {
            if(!isSetupMap)
            {
                isSetupMap = GameServiceManager.Instance != null && GameServiceManager.Instance.SetupMaps();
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
                    StartCoroutine(IEFirstTimeEnterGame());
                }
                else
                {
                    eventLoginGame?.Raise();
                    SceneManager.LoadScene("HomeScene");
                }
            });
        }    
        else
        {

            if (DataPlayer.alldata.firstTimeEnterGame)
            {
                StartCoroutine(IEFirstTimeEnterGame());
            }
            else
            {
                yield return new WaitForSeconds(1f);
                eventLoginGame?.Raise();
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
    private IEnumerator IEFirstTimeEnterGame()
    {
        eventShowLoadingScreen?.Raise();
        SaveLastTime();

        Maps _maps = MapManager.Instance.GetMaps();
        int curMapId = _maps.maps[0].id;
        MapManager.Instance.SetCurMap(curMapId);
        yield return new WaitForSeconds(0.5f);
        //SceneManager.LoadScene(GameConst.GAMEPLAY);
        StartCoroutine(LoadAsyncGamePlay());
    }
    private void FirstTimeEnterGame()
    {
        SaveLastTime();

        Maps _maps = MapManager.Instance.GetMaps();
        int curMapId = _maps.maps[0].id;
        MapManager.Instance.SetCurMap(curMapId);
        StartCoroutine(LoadAsyncGamePlay());
        //SceneManager.LoadScene(GameConst.GAMEPLAY);
    }

    private IEnumerator LoadAsyncGamePlay()
    {
        AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(GameConst.GAMEPLAY);
        asyncOperation.allowSceneActivation = false;
        GameServiceManager.Instance.isGameplayLoaded = false;
        while (!asyncOperation.isDone)
        {
            if (asyncOperation.progress >= 0.9f)
            {
                asyncOperation.allowSceneActivation = true;
            }
            if(asyncOperation.progress >= 1f)
            {
                GameServiceManager.Instance.isGameplayLoaded = true;
            }
            yield return null;
        }
    }
    private void SaveLastTime()
    {
        Debug.Log("Save last time");
        GameDatabase.Instance.playerDataVariable.Value.SaveInfoEnergy.remainAds = energySO.maxRemainAdsEnergy;
        GameDatabase.Instance.playerDataVariable.Value.SaveInfoEnergy.remainGem = energySO.maxRemainGemEnergy;
        Inventory inventory = GameDatabase.instance.playerDataVariable.Value.inventory;
        BaseItem energyItem = GameDatabase.instance.energyItem;
        GameGlobalManager.ActionLocation = GameConst.RESOURCE_LOCATION.FIRST_TIME;
        inventory.AddItem(energyItem, energySO.maxEnergy);
        GameDatabase.Instance.playerDataVariable.Raise();

        DataPlayer.alldata.firstTimeEnterGame = false;
        DataPlayer.SaveData();

        //DataManager.Instance.currency.remainAdsEnergy = energySO.maxRemainAdsEnergy;
        //DataManager.Instance.currency.remainGemEnergy = energySO.maxRemainGemEnergy;
        //DataManager.Instance.SaveData();
    }
}
