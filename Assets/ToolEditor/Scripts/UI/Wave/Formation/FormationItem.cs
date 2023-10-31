using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Newtonsoft.Json;

namespace Game02ToolEditor.Wave
{
    public class FormationItem : MonoBehaviour
    {
        [SerializeField] private ListFormation panelUI;
        [SerializeField] private TMP_Dropdown formationDropdown;
        [SerializeField] private WaveGridToolEditor gridToolEditor;

        public int itemIndex;
        private List<FormationData> _formations;
        private FormationData _formation;
        private FormationInWave formationInWave = new();
        void Start()
        {
            formationDropdown.onValueChanged.AddListener(OnSetPath);
            //EventDispatcher.AddListener(EventMessages.UPDATE_ENEMY_GRID, OnUpdateEnemyGrid);
        }

        private void OnSetPath(int i)
        {
            _formation = (_formations == null)?panelUI.GetFormationsData()[i - 1] :_formations[i - 1];
            //DataManagerLocal.Instance.SetCurrentPath(_path);
            var gridData = JsonConvert.DeserializeObject<string[,]>(_formation.formation);
            gridToolEditor.ClearGrid();
            gridToolEditor.GenerateGrid(gridData.GetLength(0), gridData.GetLength(1));
            gridToolEditor.UpdateGrid(gridData);
            var sx = _formation.spacing != null && _formation.spacing.x > 0 ? _formation.spacing.x : 10f;
            var sy = _formation.spacing != null && _formation.spacing.y > 0 ? _formation.spacing.y : 10f;
            gridToolEditor.UpdateUI(gridData.GetLength(0), gridData.GetLength(1), sx/3.6f, sy/ 3.6f);
            //gridToolEditor.UpdateGridWithData();
        }

        public void UpdateUI(List<FormationData> formations, int index, ListFormation panel)
        {
            _formations = formations;
            itemIndex = index;
            formationDropdown.ClearOptions();
            formationDropdown.options.Add(new TMP_Dropdown.OptionData() { text = "" });
            panelUI = panel;
            gridToolEditor.txtEnemyCount = panelUI.txtTotalEnemy;
            foreach (FormationData p in formations)
            {
                formationDropdown.options.Add(new TMP_Dropdown.OptionData() { text = $"{p.name}_ID:{p.id}" });
            }
        }

        public void UpdateUIWithData(FormationInWave fInWave)
        {
            formationInWave = fInWave;
            _formation = fInWave.formationData;
            itemIndex = fInWave.index;
            var dropdownValue = _formations.FindIndex(f => f.id == _formation.id) + 1;
            formationDropdown.SetValueWithoutNotify(dropdownValue);
            OnSetPath(dropdownValue);
            gridToolEditor.UpdateGridWithData(fInWave.enemyPositions);
        }

        public void OnUpdateEnemyGrid(string[,] enemyGrid)
        {
            formationInWave.index = itemIndex;
            formationInWave.enemyPositions = JsonConvert.SerializeObject(enemyGrid, Formatting.Indented);
            formationInWave.formationData = _formation;
            panelUI.UpdateFormationsInWave(formationInWave);
        }
    }
}