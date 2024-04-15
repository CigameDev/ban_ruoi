using com.ootii.Messages;
using MoreMountains.Tools;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MotherShipItem : MonoBehaviour
{
    [SerializeField] Image abilityIcon;
    [SerializeField] TMP_Text abilityName;
    [SerializeField] TMP_Text abilityDes;
    [SerializeField] int idCard;


    private ICardData _item;
    private Button btnSelect;
    private MotherShipPanel motherShipPanel;

    private void Awake()
    {
        motherShipPanel = GetComponentInParent<MotherShipPanel>();

        btnSelect = GetComponentInChildren<Button>();

    }

    private void Start()
    {
        btnSelect.onClick.AddListener(OnSelected);

    }

    private void OnSelected()
    {
        motherShipPanel.Hide();
        if(idCard ==1)
        {
            Manager.Instance.RemoveFirstAbiOfMotherShipAbiRepeat();
        }    
        MessageDispatcher.SendMessage(EventsMessages.MOTHERSHIP_MOVEOUT,0.5f);
        
        Manager.Instance.UpdateSelectedAbilities((AbilityItem)_item.GetSourceData());
        MMEventManager.TriggerEvent(new SelectCardEventData()
        {
            selectCard = _item
        });
    }

    public void UpdateUI(ICardData item)
    {
        _item = item;

        string keyNameCode = GameConst.ABILITY_NAME + _item.GetNameCodeI2();
        string nameAbility = I2.Loc.LocalizationManager.GetTranslation(keyNameCode);
        abilityName.text = nameAbility;

        string desAbility = I2.Loc.LocalizationManager.GetTranslation(GameConst.ABILITY_DES + _item.GetNameCodeI2());
        abilityDes.text = desAbility;

        if (_item.GetImageSprite() != null)
        {
            abilityIcon.sprite = _item.GetImageSprite();
        }
    }
}
