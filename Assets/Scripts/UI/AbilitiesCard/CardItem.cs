using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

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

    void UpdateUI(AbilityItem item)
    {
        _item = item;
        abilityName.text = item.name;
        abilityDes.text = item.description;
    }

    void OnSelected()
    {

    }
}
