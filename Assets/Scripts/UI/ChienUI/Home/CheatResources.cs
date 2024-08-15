using SpaceShip.Core;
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
        GameGlobalManager.ActionLocation = GameConst.RESOURCE_LOCATION.CHEAT;
        GameDatabase.instance.playerDataVariable.AddEnergy(100);
        GameDatabase.instance.playerDataVariable.Raise();

    }

    private void OnClickEvoPoint()
    {
        GameGlobalManager.ActionLocation = GameConst.RESOURCE_LOCATION.CHEAT;
        inventory.AddItem(evoPointItem, 100);
        if (evoPointText != null)
        {
            evoPointText.text = inventory.GetQuantity(evoPointItem).ToString();
        }
        GameDatabase.instance.playerDataVariable.Raise();
    }

    private void OnClickSkillPoint()
    {
        GameGlobalManager.ActionLocation = GameConst.RESOURCE_LOCATION.CHEAT;
        inventory.AddItem(skillPointItem, 100);
        if (evoPointText != null)
        {
            skillPointText.text = inventory.GetQuantity(skillPointItem).ToString();
        }
        GameDatabase.instance.playerDataVariable.Raise();

    }

    private void OnclickGem()
    {
        GameGlobalManager.ActionLocation = GameConst.RESOURCE_LOCATION.CHEAT;
        inventory.AddItem(gemItem, 100);
        if (gemText != null)
        {
            gemText.text = inventory.GetQuantity(gemItem).ToString();
        }
        GameDatabase.instance.playerDataVariable.Raise();

    }

    private void OnclickGold()
    {
        GameGlobalManager.ActionLocation = GameConst.RESOURCE_LOCATION.CHEAT;
        inventory.AddItem(goldItem, 100);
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
