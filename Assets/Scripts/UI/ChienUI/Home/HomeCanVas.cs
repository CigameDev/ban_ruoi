using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HomeCanVas : MonoBehaviour
{
    public static HomeCanVas Instance { get; private set; }
    [SerializeField] private HomeView homeView;
    public HomeView HomeView => homeView;

    [SerializeField] private MenuMapView menuMapView;

    public SlidePopup shopSlide;
    public SlidePopup inventorySlide;
    public SlidePopup specialModelSlide;
    public SlidePopup talentTreeSlide;

  


    [HideInInspector] public SlidePopup curSlidePopup,preSlidePopup;
    private void Awake()
    {
        Instance = this;
    }


    public void ShowMenuMapView()
    {
        menuMapView.Open();
    }    

    public void SelectPopupBase(SlidePopup slidePopup=null)
    {
        bool moveRight = false;

        preSlidePopup = curSlidePopup;
        curSlidePopup = slidePopup;
        if(preSlidePopup == null || curSlidePopup == null)
        {
            moveRight = true;
        }    
        else
        {
            moveRight = curSlidePopup.id >= preSlidePopup.id;
        }

        if(preSlidePopup != null)
        {
            preSlidePopup.moveRight = moveRight;
            preSlidePopup.Close();
            preSlidePopup = null;
        }    

        if(curSlidePopup != null)
        {
            curSlidePopup.moveRight = moveRight;
            curSlidePopup.Open();
        }
    }    
}
