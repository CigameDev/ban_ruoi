using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DanielLochner.Assets.SimpleScrollSnap;
using System;
using TMPro;
using UnityEngine.EventSystems;
using I2.Loc;
using Game02ToolEditor;
using SpaceShip.Core;
using SpaceShip.Data;
using Spine.Unity;
using DG.Tweening;

public class MenuMapView : PopupBase
{
    SimpleScrollSnap simpleScrollSnap;

    [SerializeField] Button backBtn;
    [SerializeField] Button selectBtn;
    [SerializeField] HomeView homeView;

    [Header("Transform")]
    [SerializeField] Transform nameMapTf;
    [SerializeField] Transform numberWavePassedTf;
    [SerializeField] Transform desMapTf;
    [SerializeField] Transform rewardReceivedTf;
    [SerializeField] Transform abilityUnlockTf;
    [SerializeField] Transform selectButtonTf;
    [SerializeField] Transform parrentIconMap;
    [SerializeField] ListSkeletonDataMap listSkeDataMap;
    [SerializeField] SkeletonGraphic skeMapPrefab;
    [SerializeField] Button leftBtn, rightBtn;

    [Header("TextMesh")]
    [SerializeField] TextMeshProUGUI nameMap;
    [SerializeField] TextMeshProUGUI desMap;
    //I2 value
    [Header("I2Localize")]
    [SerializeField] Localize localizeDes;

    [SerializeField] TextMeshProUGUI wavePassedText;

    EventTrigger trigger;
    int idPanelCentered;
    bool isCentered;
    List<MapData> listMapData = new List<MapData>();
    Coroutine centeredCoroutine;
    Coroutine selectedCoroutine;
    DataSaveMap dataSaveMap;

    private string idle_Lock = "Idle_Lock";
    protected override void Awake()
    {
        base.Awake();
        simpleScrollSnap = GetComponentInChildren<SimpleScrollSnap>();
        listMapData = MapManager.Instance.GetMaps().maps;
        dataSaveMap = DataManager.Instance.map;

        SpawnIconMap();
    }
    private void OnEnable()
    {
        idPanelCentered = homeView.mapSelected - 1;
        ShowSelectBtn(false);
        ShowLeftRight();
        simpleScrollSnap.StartingPanel = idPanelCentered;
        simpleScrollSnap.GoToPanel(idPanelCentered);
        localizeDes.SetTerm(GameConst.MAP_DES + homeView.mapSelected);
        SetNameMap(homeView.mapSelected);

        SetTextWavePassed(homeView.mapSelected);

        if (homeView.mapSelected < dataSaveMap.mapUnlocked)
        {
            //Map hien tai nho map da unlocked
            rewardReceivedTf.gameObject.SetActive(true);
            abilityUnlockTf.gameObject.SetActive(false);
        }
        else
        {
            //Map hien tai bang voi map da unlocked
            rewardReceivedTf.gameObject.SetActive(false);
            abilityUnlockTf.gameObject.SetActive(true);
        }

    }

    private void SetNameMap(int indexMap)
    {
        string name = I2.Loc.LocalizationManager.GetTranslation(GameConst.MAP_NAME + indexMap);
        nameMap.text = $"{indexMap}.{name}";
    }
        
        
    private void Start()
    {
        backBtn.onClick.AddListener(OnClickBackBtn);
        selectBtn.onClick.AddListener(OnClickSelectBtn);
        leftBtn.onClick.AddListener(OnClickLeftBtn);
        rightBtn.onClick.AddListener(OnClickRightBtn);


        simpleScrollSnap.OnPanelCentered.AddListener(OnPanelCentered);
        simpleScrollSnap.OnPanelSelected.AddListener(OnPanelSelected);

        trigger = simpleScrollSnap.gameObject.AddComponent<EventTrigger>();
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.BeginDrag;
        entry.callback.AddListener((data) => { OnBeginDragDelegate((PointerEventData)data); });
        trigger.triggers.Add(entry);
    }

    private void OnBeginDragDelegate(PointerEventData data)
    {
        if(centeredCoroutine != null)
        {
            StopCoroutine(centeredCoroutine);
            centeredCoroutine = null;
        }    
        if(selectedCoroutine != null)
        {
            StopCoroutine(selectedCoroutine);
            selectedCoroutine = null;
        }
        isCentered = false;
        HideAll();
    }
  
    private void OnPanelSelected(int arg0)
    {
        selectedCoroutine = StartCoroutine(IESelected(arg0));

    }

    private void OnPanelCentered(int arg0, int arg1)
    {
        //so thu tu arg0 => map arg0 +1
        isCentered = true;
        idPanelCentered = arg0;
        Debug.Log(idPanelCentered + "Centered");
        ShowLeftRight();
        SetNameMap(arg0 + 1);
        if(homeView.mapSelected -1 == idPanelCentered)
        {
            //hide
            ShowSelectBtn(false);
        }    
        else
        {
            //Show
            ShowSelectBtn(true);
        }    
        localizeDes.SetTerm(GameConst.MAP_DES + (arg0+1));

        SetTextWavePassed(arg0 + 1);

        centeredCoroutine = StartCoroutine(IECentered(arg0));
    }

   
    private void OnClickSelectBtn()
    {
        homeView.SetCurrentMap(idPanelCentered +1);
        homeView.SetTermNameMap(idPanelCentered +1);
        homeView.SetWaveCompletedText(dataSaveMap.mapCurrent);
        Debug.Log(idPanelCentered + 1);
        
        Debug.Log("map se choi " + dataSaveMap.mapCurrent);

        Close();
    }

    private void OnClickBackBtn()
    {
        //Debug.Log("map se choi " + dataSaveMap.mapCurrent);
        Debug.Log("map se choi " + dataSaveMap.mapCurrent);
        Close();
    }
    private void OnClickLeftBtn()
    {
        HideAll();
        simpleScrollSnap.GoToPreviousPanel();
    }    

    private void OnClickRightBtn()
    {
        HideAll();
        simpleScrollSnap.GoToNextPanel();
    }    
    private IEnumerator IECentered(int mapTarget)
    {
        yield return new WaitForSeconds(0.5f);
        if (mapTarget + 1 < dataSaveMap.mapUnlocked )
        {
            ShowPassed();
        }
        else if (mapTarget + 1 == dataSaveMap.mapUnlocked)
        {
            ShowUnlocked();
        }
        else
        {
            //de phong truong hop vuot qua nhanh,khong kip an nen bi sai logic
            HideNormal(numberWavePassedTf);
            HideNormal(selectButtonTf);

            ShowNotPassYet();
        }
        centeredCoroutine = null;
    }

    private IEnumerator IESelected(int mapTarget)
    {
        yield return new WaitForSeconds(0.6f);
        if(!isCentered)
        {
            if( mapTarget +1 < dataSaveMap.mapUnlocked)
            {
                ShowPassed();

            }
            else if(mapTarget +1 == dataSaveMap.mapUnlocked)
            {
                ShowUnlocked();

            }
            else
            {
                //de phong truong hop vuot qua nhanh,khong kip an nen bi sai logic
                HideNormal(numberWavePassedTf);
                HideNormal(selectButtonTf);

                ShowNotPassYet();

            }
        }

        isCentered= false;
        selectedCoroutine = null;
    }

    private void ShowPassed()
    {
        Show(nameMapTf);
        Show(numberWavePassedTf);
        Show(desMapTf);
        //Show(selectButtonTf);
        selectButtonTf.gameObject.SetActive(true);
        Show(rewardReceivedTf);
    }  
    private void ShowUnlocked()
    {
        Show(nameMapTf);
        Show(numberWavePassedTf);
        Show(desMapTf);
        //Show(selectButtonTf);
        selectButtonTf.gameObject.SetActive(true);
        Show(abilityUnlockTf);
    }  
    private void ShowNotPassYet()
    {
        Show(nameMapTf);
        Show(desMapTf);
        Show(abilityUnlockTf);
    }    
    private void OnDestroy()
    {
        backBtn.onClick.RemoveListener(OnClickBackBtn);
        selectBtn.onClick.RemoveListener(OnClickSelectBtn);
        leftBtn.onClick.RemoveListener(OnClickLeftBtn);
        rightBtn.onClick.RemoveListener(OnClickRightBtn);

        simpleScrollSnap.OnPanelCentered.RemoveListener(OnPanelCentered);
        simpleScrollSnap.OnPanelSelected.RemoveListener(OnPanelSelected);
    }

    private void Show(Transform tf)
    {
        if (tf.gameObject.activeInHierarchy == true) return;

        PopupBase popupBase = tf.GetComponent<PopupBase>();
        if(popupBase != null)
        {
            popupBase.Open();
        } 
        else
        {
            tf.gameObject.SetActive(true);
        }    
    }    
    private void HideNormal(Transform tf)
    {
        if (tf.gameObject.activeInHierarchy == false) return;
        tf.gameObject.SetActive(false);
    }
    private void Hide(Transform tf)
    {
        if (tf.gameObject.activeInHierarchy == false) return;
        PopupBase popupBase = tf.GetComponent<PopupBase>();
        if(popupBase != null)
        {
            popupBase.Close();
        }    
        else
        {
            tf.gameObject.SetActive(false);
        }    
    }
    private void HideAll()
    {
        Hide(nameMapTf);
        Hide(numberWavePassedTf);
        Hide(desMapTf);
        Hide(rewardReceivedTf);
        Hide(abilityUnlockTf);
        //Hide(selectButtonTf);
        selectButtonTf.gameObject.SetActive(false);
    }    

    private void SpawnIconMap()
    {

        for (int i = 0; i < MapManager.Instance.NumberMap; i++)
        {
            SkeletonGraphic skeMap = Instantiate(skeMapPrefab, parrentIconMap);
            skeMap.skeletonDataAsset = listSkeDataMap.GetSkeDataIndex(i);
            skeMap.Initialize(true);
            if(i >= dataSaveMap.mapUnlocked)
            {
                skeMap.AnimationState.SetAnimation(0, idle_Lock, true);
            }
        }
    }    

    private void ShowLeft(bool isShow)
    {
        leftBtn.gameObject.SetActive(isShow);
    }

    private void ShowRight(bool isShow)
    {
        //right.SetActive(isShow);
        rightBtn.gameObject.SetActive(isShow);
    }

    private void ShowLeftRight()
    {
        if(idPanelCentered == 0)
        {
            ShowLeft(false);
            ShowRight(true);
        }
        else if(idPanelCentered == MapManager.Instance.NumberMap -1)
        {
            ShowLeft(true);
            ShowRight(false);
        }
        else
        {
            ShowLeft(true);
            ShowRight(true);
        }
    }

    private void ShowSelectBtn(bool isShow)
    {
        selectBtn.interactable = isShow;
    }    

    private void SetTextWavePassed(int map)
    {
        int wavesCount = listMapData[map - 1].waveIds.Count;
        string content = I2.Loc.LocalizationManager.GetTranslation("HomeUI/Home_Wave_Completed");
        if (map < dataSaveMap.mapUnlocked)
        {
            wavePassedText.text = $"{content} {wavesCount}/{wavesCount}";
        }
        else if (map == dataSaveMap.mapUnlocked)
        {
            wavePassedText.text = $"{content} {dataSaveMap.wavePassed}/{wavesCount}";
        }
    }    
}
