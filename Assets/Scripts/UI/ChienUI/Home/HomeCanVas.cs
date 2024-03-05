using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HomeCanVas : MonoBehaviour
{
    public static HomeCanVas Instance { get; private set; }
    [SerializeField] private HomeView homeView;
    public HomeView HomeView => homeView;

    [SerializeField] private MenuMapView menuMapView;

    [SerializeField] private ShopPanel shopPanel;
    public ShopPanel ShopPanel => shopPanel;

    [SerializeField]private InventoryPanel inventoryPanel;
    public InventoryPanel InventoryPanel => inventoryPanel;

    [SerializeField]private SpecialModePanel specialModePanel;
    public SpecialModePanel SpecialModePanel => specialModePanel;

    [SerializeField] private TalentTreePanel talentTreePanel;
    public TalentTreePanel TalentTreePanel => talentTreePanel;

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
