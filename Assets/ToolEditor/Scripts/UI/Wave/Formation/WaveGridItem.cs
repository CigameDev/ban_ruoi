using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using Game02ToolEditor.Wave;

namespace Game02ToolEditor
{
    public class WaveGridItem : GridItem
    {
        [SerializeField] private TMP_Dropdown dropdown;

        [SerializeField] private Button btnChangePos;

        [SerializeField] private TMP_Text txtEnemyPos;

        private EnemyGridCell cell = new();

        private FormationPanel formationPanel;

        public bool isUsing;

        public Color colorOrigin; 

        public void Start()
        {
            btnChangePos.onClick.AddListener(SetEnemyToPos);
            formationPanel = UbhUtil.FindInParents<FormationPanel>(gameObject);
            colorOrigin = toggle.graphic.color;
        }
        public new void UpdateData(int r, int c)
        {
            row = r;
            col = c;
            dropdown.gameObject.SetActive(false);
        }

        public void UpdateOptions(List<EnemyInWave> listEnemies)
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
                isUsing = true;
            }
            if (cell.enemyColor != EnemyColor.none)
            {
                switch (cell.enemyColor)
                {
                    case EnemyColor.red:
                        toggle.graphic.color = Color.red;
                        break;
                    case EnemyColor.green:
                        toggle.graphic.color = Color.green;
                        break;
                    case EnemyColor.blue:
                        toggle.graphic.color = Color.blue;
                        break;
                    case EnemyColor.yellow:
                        toggle.graphic.color = Color.yellow;
                        break;
                    case EnemyColor.purple:
                        toggle.graphic.color = Color.magenta;
                        break;
                }

            }
            if (cell.enemyRank == EnemyRank.Elite)
            {
                toggle.graphic.color = Color.magenta;
            }
            if (cell.enemyRank == EnemyRank.Champion)
            {
                toggle.graphic.color = new Color32(255, 130, 0, 255);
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

        public void SetToggleBGColor(EnemyRank rank, bool reset = false)
        {
            if (rank == EnemyRank.Elite)
            {
                toggle.graphic.color = Color.magenta;
            }
            if (rank == EnemyRank.Champion)
            {
                toggle.graphic.color = new Color32(255, 130, 0, 255);
            }
            if (reset)
            {
                toggle.graphic.color = colorOrigin;
            }
        }

        public void ClearSelectedOption()
        {
            dropdown.SetValueWithoutNotify(0);
            dropdown.options.RemoveAt(1);
            cell = new();
        }

        /*void OnSelectEnemy(int i)
        {
            dropdown.onValueChanged.RemoveListener(OnSelectEnemy);
            var enemy = dropdown.options[dropdown.value].text;
            var grid = GetComponentInParent<WaveGridToolEditor>();
            if (!string.IsNullOrEmpty(enemy)) { 
                cell.enemyPos = enemy;
                cell.col = col;
                cell.row = row;
                if(formationPanel.curColor != EnemyColor.none)
                {
                    cell.enemyColor = formationPanel.curColor;
                }
                EventDispatcher.TriggerEvent(EventMessages.ON_ENEMY_IS_SELECTED, Tuple.Create(cell, grid));
                isUsing = true;
            } else
            {
                cell = new();
                EventDispatcher.TriggerEvent(EventMessages.ON_ENEMY_IS_REMOVED, Tuple.Create(new Vector2Int(col,row), grid));
                isUsing = false;
            }
        }*/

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

                txtEnemyPos.text = enemy.enemyPos;
                cell.enemyPos = enemy.enemyPos;
                cell.col = col;
                cell.row = row;
                cell.enemyRank = enemy.enemyRank;
                cell.enemyType = enemy.enemyType;
                if(enemy.enemyRank == EnemyRank.undefined && enemy.enemyType == EnemyType.undefined)
                {
                    GameServiceManager.Instance.ShowFloatMessage("Enemy Type is wrong");
                    return;
                }
                //toggle.graphic.color = Color.grey;
                
                if (formationPanel.curColor != EnemyColor.none)
                {
                    cell.enemyColor = formationPanel.curColor;
                    switch (formationPanel.curColor)
                    {
                        case EnemyColor.red:
                            toggle.graphic.color = Color.red;
                            break;
                        case EnemyColor.green:
                            toggle.graphic.color = Color.green;
                            break;
                        case EnemyColor.blue:
                            toggle.graphic.color = Color.blue;
                            break;
                        case EnemyColor.yellow:
                            toggle.graphic.color = Color.yellow;
                            break;
                        case EnemyColor.purple:
                            toggle.graphic.color = Color.magenta;
                            break;
                    }
                }
                if(cell.enemyRank == EnemyRank.Elite)
                {
                    toggle.graphic.color = Color.cyan;
                }
                if(cell.enemyRank == EnemyRank.Champion)
                {
                    toggle.graphic.color = new Color32(255, 130, 0, 255);
                }
                EventDispatcher.TriggerEvent(EventMessages.ON_ENEMY_IS_SELECTED, Tuple.Create(cell, grid));
                isUsing = true;
            } else
            {
                
                EventDispatcher.TriggerEvent(EventMessages.ON_ENEMY_IS_REMOVED, Tuple.Create(cell, grid));
                cell = new();
                isUsing = false;
                txtEnemyPos.text = "";
            }

        }

        public void SetUsing(bool used)
        {
            isUsing = used;
        }
    }

}
