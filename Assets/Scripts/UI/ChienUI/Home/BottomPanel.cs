using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BottomPanel : MonoBehaviour
{
    [SerializeField] Transform shopTf, inventoryTf, battleTf, specialModeTf, talentTreeTf, selectedImageTf;
    [SerializeField] Sprite selectedShopSprite, selectedInventorySprite, selectedBattleSprite, selectedSpecialModeSprite, selectedTalentTreeSprite;
    [SerializeField] Image iconSelectedImage;

    private Button shopBtn, inventoryBtn, battleBtn, specialModeBtn, talentTreeBtn;

    private void Awake()
    {
        shopBtn = shopTf.GetComponent<Button>();
        inventoryBtn = inventoryTf.GetComponent<Button>();
        battleBtn = battleTf.GetComponent<Button>();
        specialModeBtn = specialModeTf.GetComponent<Button>();
        talentTreeBtn = talentTreeTf.GetComponent<Button>();
    }
    private void Start()
    {
        shopBtn.onClick.AddListener(ClickShopBtn);
        inventoryBtn.onClick.AddListener(ClickInventoryBtn);
        battleBtn.onClick.AddListener(ClickBattleBtn);
        specialModeBtn.onClick.AddListener(ClickSpecialModeBtn);
        talentTreeBtn.onClick.AddListener(ClickTalentTreeBtn);
    }


    private void ClickTalentTreeBtn()
    {
        iconSelectedImage.sprite = selectedTalentTreeSprite;
        selectedImageTf.DOMoveX(talentTreeTf.position.x, 0.2f);
    }

    private void ClickSpecialModeBtn()
    {
        iconSelectedImage.sprite = selectedSpecialModeSprite;
        selectedImageTf.DOMoveX(specialModeTf.position.x, 0.2f);
    }

    private void ClickBattleBtn()
    {
        iconSelectedImage.sprite = selectedBattleSprite;
        selectedImageTf.DOMoveX(battleTf.position.x, 0.2f);
    }

    private void ClickInventoryBtn()
    {
        iconSelectedImage.sprite = selectedInventorySprite;
        selectedImageTf.DOMoveX(inventoryTf.position.x, 0.2f);

    }

    private void ClickShopBtn()
    {
        iconSelectedImage.sprite = selectedShopSprite;
        selectedImageTf.DOMoveX(shopTf.position.x, 0.2f);

    }
}
