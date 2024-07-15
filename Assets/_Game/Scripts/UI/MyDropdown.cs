using System.Collections;
using System.Collections.Generic;
using System.Linq;
using EazyEngine.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SpaceShip.UI
{
    public class MyDropdown : BaseBox<MyDropdownItem, MyDropdownData>
    {
        public UnityEvent<int> OnValueChanged;
        public UIElement dropdownContent;
        public TMP_Text textSelected;
        public void SetData(List<MyDropdownData> options)
        {
            DataSource = options;
            textSelected.text = options.FirstOrDefault(x => x.selected).text;
        }

        public void SelectItem(object selectItemUI)
        {
            MyDropdownItem selectUi = (MyDropdownItem)selectItemUI;
            foreach (var item in Items)
            {
                var isSelected = item == selectUi;
                item.Data.selected = isSelected;
                item.toggle.SetIsOnWithoutNotify(isSelected);
            }
            textSelected.text = selectUi.Data.text;
            dropdownContent.close();
            OnValueChanged?.Invoke(selectUi.Index);
        }
    }
}