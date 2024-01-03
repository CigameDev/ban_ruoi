using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using com.ootii.Messages;
using DG.Tweening;
using I2.Loc;
using MoreMountains.Tools;
using System;

[RequireComponent(typeof(CanvasGroup))]
public class CardItem : MonoBehaviour
{
    [SerializeField] Image abilityIcon;
    [SerializeField] TMP_Text abilityName;
    [SerializeField] TMP_Text abilityDes;
    [SerializeField] CardItemFadeAway cardItemFadeAway;

    private Button btnSelect;
    private RectTransform rectTransform;

    private IconMoveToPlane iconMoveToPlane;

    private AbilityItem _item;

    private Transform canvasTransform;

    private CardPanel cardPanel;

    private Localize localizeName;
    private Localize localizeDes;
    private LocalizationParamsManager paramsI2Des;
    private void Awake()
    {
        cardPanel = GetComponentInParent<CardPanel>();
        btnSelect = GetComponent<Button>();
        rectTransform = GetComponent<RectTransform>();

        iconMoveToPlane = UIManager.Instance.iconMoveToPlane;

        localizeName = abilityName.transform.GetComponent<Localize>();
        localizeDes = abilityDes.transform.GetComponent<Localize>();
        paramsI2Des = GetComponentInChildren<LocalizationParamsManager>();
       
    }
    private void Start()
    {

        btnSelect.onClick.AddListener(OnSelected);

        canvasTransform = transform.GetComponentInParent<Canvas>().transform;
    }

    public void UpdateUI(AbilityItem item)
    {
        _item = item;
        if(localizeName == null)
        {
            abilityName.text = item.name;
            //lay theo ScripableObject
        }
        else
        {
            //lay theo I2
            localizeName.SetTerm(item.nameCodeI2 + "_NAME");
        }
        if (localizeDes == null)
        {
            abilityDes.text = item.description;
        }
        else
        {
            localizeDes.SetTerm(item.nameCodeI2 + "_DES");

            if (paramsI2Des == null) Debug.LogError("ParamI2Des = null");

            foreach(AbilitiParams abilitiParam in item.abilitiParams)
            {
                paramsI2Des.SetParameterValue(abilitiParam.key.ToString(),abilitiParam.valueAbilitiParams.ToString());
            }
        }

        if (item.imageSprite != null)
        {
            abilityIcon.sprite = item.imageSprite;
        }

    }

    private void OnSelected()
    {
        UIManager.Instance.SetPlayerControll(true);
        Manager.Instance.UpdateSelectedAbilities(_item);

        UIManager.Instance.ShowIconMoveToPlane(true);
        iconMoveToPlane.SetPosition(abilityIcon.gameObject.GetComponent<RectTransform>().position);
        iconMoveToPlane.SetSpriteIcon(_item.imageSprite);

        cardItemFadeAway.gameObject.SetActive(true);
        cardItemFadeAway.SetData(_item);
        cardItemFadeAway.SetPosition(rectTransform.position);
        MMEventManager.TriggerEvent(new SelectCardEventData(){
            selectCard = _item
        });

        MessageDispatcher.SendMessage(EventsMessages.HIDE_CARD_PANEL, 0.5f);


        //cardItemFadeAway.gameObject.SetActive(true);
        //cardItemFadeAway.SetData(_item);
        //cardItemFadeAway.SetPosition(rectTransform.position);

    }


}

[Serializable]
public struct SelectCardEventData
{
    public AbilityItem selectCard;
}