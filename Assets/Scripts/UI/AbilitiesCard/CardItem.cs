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

    private AbilityItem _item;
    // Start is called before the first frame update
    void Start()
    {
        btnSelect.onClick.AddListener(OnSelected);
    }

    public void UpdateUI(AbilityItem item)
    {
        _item = item;
        abilityName.text = item.name;
        abilityDes.text = item.description;
    }

    void OnSelected()
    {
        UIManager.Instance.SetPlayerControll(true);
        Manager.Instance.UpdateSelectedAbilities(_item);
        MessageDispatcher.SendMessage(EventsMessages.PLAY_WAVE_START, 0f);
    }
}
