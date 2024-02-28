using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HomeCanVas : MonoBehaviour
{
    public static HomeCanVas Instance { get; private set; }

    private ShopPanel shopPanel;
    private InventoryPanel inventoryPanel;
    private SpecialModePanel specialModePanel;
    private TalentTreePanel talentTreePanel;

    private ViewBase currentViewbase;
    private ViewBase preViewBase;

    [SerializeField] ViewBase shop, inventory, specialMode, talentTree;
    private void Awake()
    {
        Instance = this;

        //shopPanel = GetComponentInChildren<ShopPanel>();
        //inventoryPanel = GetComponentInChildren<InventoryPanel>();
        //specialModePanel = GetComponentInChildren<SpecialModePanel>();
        //talentTreePanel = GetComponentInChildren<TalentTreePanel>();

        //shopPanel.gameObject.SetActive(false);
        //inventoryPanel.gameObject.SetActive(false);
        //specialModePanel.gameObject.SetActive(false);
        //talentTreePanel.gameObject.SetActive(false);

    }

    public void SetCurViewBase(ViewBase curView =null)
    {
        if(currentViewbase != null)
        {
            currentViewbase.HideNormal();
        }    
        if(curView != null)
        {
            currentViewbase = curView;
            currentViewbase.ShowNormal();
        }    
        
    }

    
}
