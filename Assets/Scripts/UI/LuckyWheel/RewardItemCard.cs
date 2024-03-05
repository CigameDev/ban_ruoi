using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardItemCard : MonoBehaviour
{
    public TMP_Text txtName;
    public TMP_Text txtDes;
    public Image iconItem;

    // Update is called once per frame
    public void UpdateUI(RewardItem item)
    {
        txtName.text = item.name;
        txtDes.text = item.description;
        iconItem.sprite = item.icon;
    }
}
