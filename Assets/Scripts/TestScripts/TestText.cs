using DamageNumbersPro;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TestText : MonoBehaviour
{
    private Button curButton;
    private Image curImage;
    [SerializeField] Button shop, inven, battle, special, talent;
    [SerializeField] Image shopImage, invenImage, battleImage, specialImage, talentImage;
    [SerializeField] Sprite selelctSprite;
    [SerializeField] Sprite defaultSprite;
    private int id = 2;
    private void Awake()
    {
        curButton = battle;
        curImage = battleImage;
    }
    private void Start()
    {
        shop.onClick.AddListener(ClickShop);
        inven.onClick.AddListener(ClickInven);
        battle.onClick.AddListener(ClickBattle);
        special.onClick.AddListener(ClickSpecial);
        talent.onClick.AddListener(ClickTalent);
    }

    private void ClickSpecial()
    {
        if (curButton == special) return;

        curImage.sprite = defaultSprite;
        curImage.SetNativeSize();
        specialImage.sprite = selelctSprite;
        specialImage.SetNativeSize();

        curButton = special;
        curImage = specialImage;
    }

    private void ClickBattle()
    {
        if (curButton == battle) return;

        curImage.sprite = defaultSprite;
        curImage.SetNativeSize();
        battleImage.sprite = selelctSprite;
        battleImage.SetNativeSize();

        curButton = battle;
        curImage = battleImage;
    }

    private void ClickInven()
    {
        if (curButton == inven) return;
        
        curImage.sprite = defaultSprite;
        curImage.SetNativeSize();
        invenImage.sprite = selelctSprite;
        invenImage.SetNativeSize();

        curButton = inven;
        curImage = invenImage;
    }

    private void ClickShop()
    {
        if (curButton == shop) return;

        curImage.sprite = defaultSprite;
        curImage.SetNativeSize();
        shopImage.sprite = selelctSprite;
        shopImage.SetNativeSize();

        curButton = shop;
        curImage = shopImage;

        
    }

    private void ClickTalent()
    {
        if (curButton == talent) return;

        curImage.sprite = defaultSprite;
        curImage.SetNativeSize();
        talentImage.sprite = selelctSprite;
        talentImage.SetNativeSize();

        curButton = talent;
        curImage = talentImage;
    }
    private void OnDestroy()
    {
        shop.onClick.RemoveListener(ClickShop);
        inven.onClick.RemoveListener(ClickInven);
        battle.onClick.RemoveListener(ClickBattle);
        special.onClick.RemoveListener(ClickSpecial);
        talent.onClick.RemoveListener(ClickTalent);
    }

}
