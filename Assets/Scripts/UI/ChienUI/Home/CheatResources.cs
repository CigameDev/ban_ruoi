using SpaceShip.Core;
using SpaceShip.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CheatResources : MonoBehaviour
{
    public Button goldBtn, gemBtn, skillPointBtn, evoPointBtn, energyBtn;
    public Button closeBtn;

    public TextMeshProUGUI goldText, gemText, skillPointText, evoPointText;

    public BaseItem goldItem, gemItem, skillPointItem, evoPointItem, energyItem;
    private Inventory inventory;
    
    private void Start()
    {
        goldBtn.onClick.AddListener(OnclickGold);
        gemBtn.onClick.AddListener(OnclickGem);
        skillPointBtn.onClick.AddListener(OnClickSkillPoint);
        evoPointBtn.onClick.AddListener(OnClickEvoPoint);
        energyBtn.onClick.AddListener(OnClickEnergy);
        closeBtn.onClick.AddListener(OnclickCloseBtn);

        inventory = GameDatabase.Instance.playerDataVariable.Value.inventory;
    }

    private void OnClickEnergy()
    {
        HomeView.Instance.AddEnergy(100);
        //inventory.AddItem(gemItem, 100);
        GameDatabase.instance.playerDataVariable.Raise();

    }

    private void OnClickEvoPoint()
    {
        //DataManager.Instance.currency.evolutionPointNumber += 100;
        //DataManager.Instance.SaveData();
        //if(evoPointText != null)
        //{
        //    evoPointText.text = DataManager.Instance.currency.evolutionPointNumber.ToString();
        //}    

        inventory.AddItem(evoPointItem, 100);
        if (evoPointText != null)
        {
            evoPointText.text = inventory.GetQuantity(evoPointItem).ToString();
        }
        GameDatabase.instance.playerDataVariable.Raise();
    }

    private void OnClickSkillPoint()
    {
        //DataManager.Instance.currency.skillPointNumber += 100;
        //DataManager.Instance.SaveData();
        //if(skillPointText != null)
        //{
        //    skillPointText.text = DataManager.Instance.currency.skillPointNumber.ToString();
        //}

        inventory.AddItem(skillPointItem, 100);
        if (evoPointText != null)
        {
            skillPointText.text = inventory.GetQuantity(skillPointItem).ToString();
        }
        GameDatabase.instance.playerDataVariable.Raise();

    }

    private void OnclickGem()
    {
        //DataManager.Instance.currency.gem += 100;
        //DataManager.Instance.SaveData();
        //if(gemText != null)
        //{
        //    gemText.text = DataManager.Instance.currency.gem.ToString();
        //}

        inventory.AddItem(gemItem, 100);
        if (gemText != null)
        {
            gemText.text = inventory.GetQuantity(gemItem).ToString();
        }
        GameDatabase.instance.playerDataVariable.Raise();

    }

    private void OnclickGold()
    {
        //DataManager.Instance.currency.goldNumber += 100;
        //DataManager.Instance.SaveData();
        //if (goldText != null)
        //{
        //    goldText.text = DataManager.Instance.currency.goldNumber.ToString();
        //}

        inventory.AddItem(goldItem, 100);
        //if (goldText != null)
        //{
        //    goldText.text = inventory.GetQuantity(goldItem).ToString();
        //}
        GameDatabase.instance.playerDataVariable.Raise();


    }
    private void OnclickCloseBtn()
    {
        this.gameObject.SetActive(false);
    }    


    private void OnDestroy()
    {
        goldBtn.onClick.RemoveListener(OnclickGold);
        gemBtn.onClick.RemoveListener(OnclickGem);
        skillPointBtn.onClick.RemoveListener(OnClickSkillPoint);
        evoPointBtn.onClick.RemoveListener(OnClickEvoPoint);
        energyBtn.onClick.RemoveListener(OnClickEnergy);
        closeBtn.onClick.RemoveListener(OnclickCloseBtn);
    }
}
