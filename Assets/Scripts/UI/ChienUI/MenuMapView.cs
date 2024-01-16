using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DanielLochner.Assets.SimpleScrollSnap;
using System;

public class MenuMapView : PopupBase
{
    SimpleScrollSnap simpleScrollSnap;

    [SerializeField] Button backBtn;
    [SerializeField] Button selectBtn;
    [SerializeField] HomeView homeView;

    int idPanelCentered;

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
    }


    private void OnPanelCentered(int arg0, int arg1)
    {
        idPanelCentered = arg0;
        ShowSelectButton();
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
    }
}
