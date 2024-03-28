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
    [SerializeField] int idCardItem;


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
    }
}
