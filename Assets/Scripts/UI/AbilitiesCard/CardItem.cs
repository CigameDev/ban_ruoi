using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using com.ootii.Messages;

public class CardItem : MonoBehaviour
{
    [SerializeField] Image abilityIcon;
    [SerializeField] TMP_Text abilityName;
    [SerializeField] TMP_Text abilityDes;
    [SerializeField] Button btnSelect;

    [SerializeField] TextMeshProUGUI detailAbilityName;
    [SerializeField] TextMeshProUGUI detailAbilityDescription;

    private Image imageIcon;

    private AbilityItem _item;

   
    void Start()
    {
        imageIcon = this.transform.GetChild(0).GetComponentInChildren<Image>();

        btnSelect.onClick.AddListener(OnSelected);
    }

    public void UpdateUI(AbilityItem item)
    {
        _item = item;
        abilityName.text = item.name;
        abilityDes.text = item.description;

        if(item.imageSprite != null)
        {
            imageIcon.sprite = item.imageSprite;
        }

        detailAbilityName.text = item.name;
        detailAbilityDescription.text = item.description;
    }

    void OnSelected()
    {
        UIManager.Instance.SetPlayerControll(true);
        Manager.Instance.UpdateSelectedAbilities(_item);
        MessageDispatcher.SendMessage(EventsMessages.PLAY_WAVE_START, 0f);
    }
}
