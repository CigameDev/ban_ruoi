using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

namespace Game02ToolEditor
{
    public class AtkParternItem : MonoBehaviour
    {
        [SerializeField] private AtkParternList panelUI;
        [SerializeField] private TMP_Dropdown dropdownAtkPartern;
        [SerializeField] private TMP_InputField inputCDMin;
        [SerializeField] private TMP_InputField inputCDMax;
        [SerializeField] private TMP_InputField inputNumAtkMin;
        [SerializeField] private TMP_InputField inputNumAtkMax;

        [SerializeField] private TMP_InputField inputChargeTime;
        [SerializeField] private TMP_InputField inputReturnTime;
        [SerializeField] private Button btnRemove;

        private int itemIndex;
        private AttackPartern atkPartern = new();
        private AttackParternName enumAtkParternName;

        // Start is called before the first frame update
        void Start()
        {
            btnRemove.onClick.AddListener(OnDeleteAtkPartern);
            dropdownAtkPartern.onValueChanged.AddListener(OnDropdownChanged);
            inputCDMin.onEndEdit.AddListener(OnEndEdit);
            inputCDMax.onEndEdit.AddListener(OnEndEdit);
            inputNumAtkMin.onEndEdit.AddListener(OnEndEdit);
            inputNumAtkMax.onEndEdit.AddListener(OnEndEdit);

            inputChargeTime.onEndEdit.AddListener(OnEndEdit);
            inputReturnTime.onEndEdit.AddListener(OnEndEdit);
        }

        // Update is called once per frame
        public void UpdateUI(int index)
        {
            itemIndex = index;
            dropdownAtkPartern.ClearOptions();
            dropdownAtkPartern.options.Add(new TMP_Dropdown.OptionData() { text = "" });
            Type enumType = enumAtkParternName.GetType();
            for (int i = 0; i < Enum.GetNames(enumType).Length; i++)
            {
                dropdownAtkPartern.options.Add(new TMP_Dropdown.OptionData() { text = $"{Enum.GetName(enumType, i)}_ID:{i}" });
            }
        }

        public void UpdateUIWithData(AttackPartern attackPartern, int index)
        {
            atkPartern = attackPartern;
            itemIndex = index;
            dropdownAtkPartern.SetValueWithoutNotify((int)atkPartern.name + 1);
            inputCDMax.text = $"{atkPartern.cdMax}";
            inputCDMin.text = $"{atkPartern.cdMin}";
            inputNumAtkMin.text = $"{atkPartern.numAttackMin}";
            inputNumAtkMax.text = $"{atkPartern.numAttackMax}";

            inputChargeTime.text = $"{atkPartern.chargeTime}";
            inputReturnTime.text = $"{atkPartern.returnTime}";
        }

        private void OnDropdownChanged(int i)
        {
            UpdateData();
        }

        private void OnEndEdit(string txt)
        {
            UpdateData();
        }

        public void UpdateData()
        {
            atkPartern.index = itemIndex;
            atkPartern.name = (AttackParternName)(dropdownAtkPartern.value - 1);
            atkPartern.id = dropdownAtkPartern.value - 1;
            atkPartern.cdMin = float.Parse(inputCDMin.text);
            atkPartern.cdMax = float.Parse(inputCDMax.text);
            atkPartern.numAttackMin = int.Parse(inputNumAtkMin.text);
            atkPartern.numAttackMax = int.Parse(inputNumAtkMax.text);
            atkPartern.chargeTime = float.Parse(inputChargeTime.text);
            atkPartern.returnTime = float.Parse(inputReturnTime.text);
            panelUI.UpdateData(atkPartern);
        }

        private void OnDeleteAtkPartern()
        {
            panelUI.OnDeleteAtkPartern(itemIndex, atkPartern);
        }
    }
}