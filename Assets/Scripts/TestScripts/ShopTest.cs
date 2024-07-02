using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopTest : MonoBehaviour
{
    [SerializeField] Button adsBtn, keygemBtn;
    [SerializeField] ShopDataVariable shopDataVariable;
    [SerializeField] TextMeshProUGUI packName;
    private IRequirement requirement;
    private Pack pack;

    private RewardAdsRequirement rewardAdsRequirement;
    private AlterRequirement alterRequirement;
    private void Start()
    {
        pack = shopDataVariable.Value.shopDatas[3].packs[0];
        packName.text = pack.packName;
        
        adsBtn.onClick.AddListener(OncliclAdsBtn);
        keygemBtn.onClick.AddListener(OnclickKeygemBtn);
        requirement = pack.requirement;
        if(requirement is RequirementOptions options)
        {
            if (options.requirements[0] is RewardAdsRequirement reward)
            {
                rewardAdsRequirement = reward;
            }

            if (options.requirements[1] is AlterRequirement alter)
            {
                alterRequirement = alter;
            }
        }    
    }

    private void OnclickKeygemBtn()
    {
        if(alterRequirement != null)
        {
            Debug.Log("Click alter");
            Debug.Log(alterRequirement.FillRequirement(null, null, null));
        }    
    }
    private void A()
    {
        Debug.Log("Sucesss");
    }

    private void B()
    {
        Debug.Log("Faillll");
    }

    private void OncliclAdsBtn()
    {
        if(rewardAdsRequirement != null)
        {
            Debug.Log("Click ads");
        }
    }
}
