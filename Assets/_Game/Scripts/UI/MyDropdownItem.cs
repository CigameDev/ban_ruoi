using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using EazyEngine.UI;
using TMPro;
using UnityEngine.UI;

namespace SpaceShip.UI
{
    public class MyDropdownItem : BaseItem<MyDropdownData>
    {
        public Toggle toggle;
        public TMP_Text text;
        public override void setData(MyDropdownData data)
        {
            base.setData(data);
            text.text = data.text;
            toggle.isOn = data.selected;
        }
    }

    [System.Serializable]
    public class MyDropdownData
    {
        public string text;
        public bool selected;
    }
}