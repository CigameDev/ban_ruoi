using com.ootii.Messages;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectedAbilityItem : MonoBehaviour
{
    [SerializeField] private Button btnSelect;
    [SerializeField] private Image iconImage;
    private AbilityItem _ability;

    void Start()
    {
        btnSelect.onClick.AddListener(OnBtnSelect);    
    }

    public void UpdateUI(AbilityItem item)
    {
        _ability = item;
        if(item.imageSprite != null)
        {
            iconImage.sprite = item. imageSprite;
        }
    }

    void OnBtnSelect()
    {
        MessageDispatcher.SendMessage(this, EventsMessages.CHECK_SELECTED_ITEM_INFO, _ability, 0f);
    }
}
