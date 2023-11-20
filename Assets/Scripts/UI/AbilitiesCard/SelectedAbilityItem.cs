using com.ootii.Messages;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectedAbilityItem : MonoBehaviour
{
    [SerializeField] private Button btnSelect;

    private AbilityItem _ability;

    // Start is called before the first frame update
    void Start()
    {
        btnSelect.onClick.AddListener(OnBtnSelect);    
    }

    public void UpdateUI(AbilityItem item)
    {
        _ability = item;
        if(item.imageSprite != null)
        {
            transform.GetComponentInChildren<Image>().sprite = item.imageSprite;
            Debug.Log("Chay vao day 111111111111");
        }
    }

    void OnBtnSelect()
    {
        MessageDispatcher.SendMessage(this, EventsMessages.CHECK_SELECTED_ITEM_INFO, _ability, 0f);
    }
}
