using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DanielLochner.Assets.SimpleScrollSnap;
using System;
using TMPro;
using UnityEngine.EventSystems;

public class MenuMapView : PopupBase
{
    SimpleScrollSnap simpleScrollSnap;

    [SerializeField] Button backBtn;
    [SerializeField] Button selectBtn;
    [SerializeField] HomeView homeView;
    [SerializeField] TextMeshProUGUI nameMap;
    [SerializeField] TextMeshProUGUI waveCompletedText;//ex 17/30
    [SerializeField] TextMeshProUGUI descriptionMap;
    [SerializeField] TextMeshProUGUI textPassed;
    [SerializeField] TextMeshProUGUI textComplete;

    int idPanelCentered;
    bool isSelect = false;

    protected override void Awake()
    {
        base.Awake();
        simpleScrollSnap = GetComponentInChildren<SimpleScrollSnap>();
    }
    private void OnEnable()
    {
        simpleScrollSnap.StartingPanel = homeView.CurrentMap - 1;
        simpleScrollSnap.GoToPanel(homeView.CurrentMap -1);
    }
    private void Start()
    {
        backBtn.onClick.AddListener(OnClickBackBtn);
        selectBtn.onClick.AddListener(OnClickSelectBtn);

        simpleScrollSnap.OnPanelCentered.AddListener(OnPanelCentered);
        simpleScrollSnap.OnPanelSelected.AddListener(OnPanelSelected);
        simpleScrollSnap.OnPanelSelecting.AddListener(OnPanelSelecting);
        simpleScrollSnap.OnPanelCentering.AddListener(OnPanelCentering);
        
    }

    private void OnPanelCentering(int arg0, int arg1)
    {
        //Debug.Log(arg0 + " centering " + arg1);
    }

    private void OnPanelSelecting(int arg0)
    {
        //if(isSelect == false)
        //{
        //    isSelect = true;
        //    Debug.Log("Hide");
        //}
        Debug.Log("Hide"+arg0);

    }

    private void OnPanelSelected(int arg0)
    {
        //Tha tay ra se thuc hien some Action
        Debug.Log("Arg0 = " + arg0);
        if(arg0 +1 < DataPlayer.alldata.mapUnlocked)
        {
            //Map da hoan thanh
            Debug.Log("Map Da Pass");
        }    
        else if(arg0 +1 == DataPlayer.alldata.mapUnlocked)
        {
            //Map dang choi do
            Debug.Log("Map Chua Pass");

        }
        else
        {
            //Map chua unlock
            Debug.Log("map chua unlock");
        }    
        isSelect = false;

    }

    private void OnPanelCentered(int arg0, int arg1)
    {
        idPanelCentered = arg0;
        ShowSelectButton();
        Debug.Log(arg0 + "OnPanel Centered" + arg1);
    }

    private void ShowSelectButton()
    {
        bool isShow = idPanelCentered <= (DataPlayer.alldata.mapUnlocked -1);
        selectBtn.gameObject.SetActive(isShow);
    }    
   
    private void OnClickSelectBtn()
    {
        homeView.SetCurrentMap(idPanelCentered +1);
        Close();
    }

    private void OnClickBackBtn()
    {
        Close();
    }

    private void OnDestroy()
    {
        backBtn.onClick.RemoveListener(OnClickBackBtn);
        selectBtn.onClick.RemoveListener(OnClickSelectBtn);

        simpleScrollSnap.OnPanelCentered.RemoveListener(OnPanelCentered);
        simpleScrollSnap.OnPanelSelected.RemoveListener(OnPanelSelected);
        simpleScrollSnap.OnPanelSelecting.RemoveListener(OnPanelSelecting);
    }
}
