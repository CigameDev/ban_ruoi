using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game02ToolEditor
{
    public class GridItem : MonoBehaviour
    {
        [SerializeField] public int col;
        [SerializeField] public int row;

        public Toggle toggle;
        // Start is called before the first frame update
        void Start()
        {
            toggle = GetComponent<Toggle>();
            toggle.onValueChanged.AddListener(OnToggle);
        }

        // Update is called once per frame
        public void UpdateData(int r, int c)
        {
            row = r;
            col = c;
            if (toggle == null)
            {
                toggle = GetComponent<Toggle>();
            }
            toggle.isOn = false;
        }

        public bool CheckIsOn()
        {
            return toggle.isOn;
        }

        private void OnToggle(bool isOn)
        {
            EventDispatcher.TriggerEvent(EventMessages.ON_GRID_CHANGED, null);
        }

        public void ToggleOn(bool isOn)
        {
            toggle.isOn = isOn;
        }
    }
}
