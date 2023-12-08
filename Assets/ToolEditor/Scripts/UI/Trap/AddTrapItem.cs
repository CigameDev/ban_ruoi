using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game02ToolEditor.Wave
{
    public class AddTrapItem : MonoBehaviour
    {
        [SerializeField] private AddTrapPanel panelUI;
        [SerializeField] private TMP_Dropdown trapDropdown;
        [SerializeField] private TMP_InputField inputDelayTime;
        [SerializeField] private TMP_InputField inputGridPos;
        [SerializeField] private TMP_InputField inputMoveSpeed;
        [SerializeField] private TMP_InputField inputTotalEnemy;
        [SerializeField] private TMP_InputField inputSpawnInterval;

        [SerializeField] private Button btnDelete;

        private int itemIndex;
        private TrapInWave trapInWave = new();
        private List<EnemyData> _trapDatas;

        // Start is called before the first frame update
        void Start()
        {
            trapDropdown.onValueChanged.AddListener(OnSetTrap);
            inputDelayTime.onEndEdit.AddListener(text => UpdateData());
            inputSpawnInterval.onEndEdit.AddListener(text => UpdateData());
            inputGridPos.onEndEdit.AddListener(text => UpdateData());
            inputTotalEnemy.onEndEdit.AddListener(text => UpdateData());
            inputMoveSpeed.onEndEdit.AddListener(text => UpdateData());
            btnDelete.onClick.AddListener(OnDeleteClicked);
        }

        private void OnEnable()
        {
            trapDropdown.ClearOptions();
            trapDropdown.options.Add(new TMP_Dropdown.OptionData() { text = "" });
            _trapDatas = GameServiceManager.Instance.s_ListTraps.enemies;
            foreach (EnemyData trap in _trapDatas)
            {
                trapDropdown.options.Add(new TMP_Dropdown.OptionData() { text = $"{trap.name}&ID:{trap.id}" });
            }
        }

        public void UpdateUI(int index)
        {
            itemIndex = index;
        }

        public void UpdateUIWithData(TrapInWave tInWave)
        {
            trapInWave = tInWave;

            var trapSelected = !string.IsNullOrEmpty(tInWave.trap.name) ? tInWave.trap.name : "";
            var trapDropdownValue = trapDropdown.options.FindIndex(o => o.text.Contains(trapSelected));
            trapDropdown.SetValueWithoutNotify(trapDropdownValue);

            itemIndex = trapInWave.index;
            inputDelayTime.text = trapInWave.delay.ToString();
            inputGridPos.text = trapInWave.position.ToString();
            inputMoveSpeed.text = trapInWave.moveSpeed.ToString();
            inputSpawnInterval.text = trapInWave.spawnInterval.ToString();
            inputTotalEnemy.text = trapInWave.numberOfTraps.ToString();
        }

        void OnDeleteClicked()
        {
            EventDispatcher.TriggerEvent(EventMessages.ON_DELETE_TRAP_FROM_WAVE, itemIndex);
        }

        public int GetTotalEnemy()
        {
            return int.Parse(inputTotalEnemy.text);
        }

        public void UpdateData()
        {
            if (trapInWave.trap == null)
            {
                var newTrapData = new EnemyData();
                trapInWave.trap = _trapDatas[trapDropdown.value - 1].Clone(newTrapData);
            }
            trapInWave.index = itemIndex;
            trapInWave.delay = float.Parse(inputDelayTime.text);
            trapInWave.spawnInterval = float.Parse(inputSpawnInterval.text);
            trapInWave.moveSpeed = float.Parse(inputMoveSpeed.text);
            trapInWave.numberOfTraps = int.Parse(inputTotalEnemy.text);
            trapInWave.position = int.Parse(inputGridPos.text);
            
            panelUI.UpdateData(trapInWave);
        }

        private void OnSetTrap(int i)
        {
            UpdateData();
        }
    }
}