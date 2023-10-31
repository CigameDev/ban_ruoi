using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

namespace Game02ToolEditor
{
    public class WaveGridItem : GridItem
    {
        [SerializeField] private TMP_Dropdown dropdown;

        [SerializeField] private Button btnChangePos;

        [SerializeField] private TMP_Text txtEnemyPos;

        private EnemyGridCell cell = new();

        public void Start()
        {
            btnChangePos.onClick.AddListener(SetEnemyToPos);
        }
        public new void UpdateData(int r, int c)
        {
            row = r;
            col = c;
            dropdown.gameObject.SetActive(false);
        }

        public void UpdateOptions(List<string> listEnemies)
        {
            dropdown.onValueChanged.RemoveAllListeners();
            if (!btnChangePos.gameObject.activeSelf)
            {
                toggle.interactable = false;
                return;
            }
            if (!string.IsNullOrEmpty(cell.enemyPos))
            {
                txtEnemyPos.text = cell.enemyPos;
            }
            /*if (!dropdown.gameObject.activeInHierarchy)
            {
                toggle.interactable = false;
                return;
            }
            
            dropdown.ClearOptions();
            dropdown.options.Add(new TMP_Dropdown.OptionData() { text = "" });
            if (!string.IsNullOrEmpty(cell.enemyPos))
            {
                dropdown.options.Add(new TMP_Dropdown.OptionData() { text = cell.enemyPos });
                dropdown.value = 1;
            }
            foreach (string str in listEnemies)
            {
                dropdown.options.Add(new TMP_Dropdown.OptionData() { text = str });
            }
            
            dropdown.onValueChanged.AddListener(OnSelectEnemy);*/
        }

        public void ClearSelectedOption()
        {
            dropdown.SetValueWithoutNotify(0);
            dropdown.options.RemoveAt(1);
            cell = new();
        }

        void OnSelectEnemy(int i)
        {
            dropdown.onValueChanged.RemoveListener(OnSelectEnemy);
            var enemy = dropdown.options[dropdown.value].text;
            var grid = GetComponentInParent<WaveGridToolEditor>();
            if (!string.IsNullOrEmpty(enemy)) { 
                cell.enemyPos = enemy;
                cell.col = col;
                cell.row = row;
                EventDispatcher.TriggerEvent(EventMessages.ON_ENEMY_IS_SELECTED, Tuple.Create(cell, grid));
            } else
            {
                cell = new();
                EventDispatcher.TriggerEvent(EventMessages.ON_ENEMY_IS_REMOVED, Tuple.Create(new Vector2Int(col,row), grid));
            }
        }

        public void DropdownEnable(bool isOn)
        {
            //if (isOn) dropdown.gameObject.SetActive(true);
            btnChangePos.gameObject.SetActive(isOn);
        }

        public void SetEnemyGridCell(EnemyGridCell c)
        {
            cell = c;
        }

        public string GetEnemyCellPos()
        {
            return cell.enemyPos;
        }

        void SetEnemyToPos()
        {
            var grid = GetComponentInParent<WaveGridToolEditor>();
            if (string.IsNullOrEmpty(txtEnemyPos.text))
            {
                var _listEnemies = grid.GetEnemiesLeft();
                if (_listEnemies.Count <= 0) return;
                var enemy = _listEnemies[0];
                txtEnemyPos.text = enemy;
                cell.enemyPos = enemy;
                cell.col = col;
                cell.row = row;
                EventDispatcher.TriggerEvent(EventMessages.ON_ENEMY_IS_SELECTED, Tuple.Create(cell, grid));
            } else
            {
                txtEnemyPos.text = "";
                cell = new();
                EventDispatcher.TriggerEvent(EventMessages.ON_ENEMY_IS_REMOVED, Tuple.Create(new Vector2Int(col, row), grid));
            }
        }
    }

}
