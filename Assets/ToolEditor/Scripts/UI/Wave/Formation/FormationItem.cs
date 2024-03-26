using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Newtonsoft.Json;
using UnityEngine.UI;

namespace Game02ToolEditor.Wave
{
    public class FormationItem : MonoBehaviour
    {
        [SerializeField] private ListFormation panelUI;
        [SerializeField] private TMP_Dropdown formationDropdown;
        [SerializeField] private TMP_Dropdown groupDropdown;
        [SerializeField] private WaveGridToolEditor gridToolEditor;
        [SerializeField] private Button btnDelete;

        public int itemIndex;
        private List<FormationData> _formations;
        private FormationData _formation;
        private FormationInWave formationInWave = new();
        void Start()
        {
            groupDropdown.onValueChanged.AddListener(OnSelectGroup);
            formationDropdown.onValueChanged.AddListener(OnSetPath);
            //EventDispatcher.AddListener(EventMessages.UPDATE_ENEMY_GRID, OnUpdateEnemyGrid);
            btnDelete.onClick.AddListener(OnDeleteFormation);
        }

        private void OnSetPath(int i)
        {
            if (_formations.Count <= 0 || i > _formations.Count) return;
            var formationIndex = i - 1;
            if (formationIndex < 0)
            {
                return;
            }
            _formation = _formations[formationIndex];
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

        public void UpdateUI(List<FormationData> formations, int index, ListFormation panel, Dictionary<string, List<FormationData>> formationGroups)
        {
            _formations = formations;
            itemIndex = index;
            formationDropdown.ClearOptions();
            formationDropdown.options.Add(new TMP_Dropdown.OptionData() { text = "" });
            panelUI = panel;
            gridToolEditor.txtEnemyCount = panelUI.txtTotalEnemy;
            foreach (FormationData p in formations)
            {
                formationDropdown.options.Add(new TMP_Dropdown.OptionData() { text = $"{p.name}" });
            }
            groupDropdown.ClearOptions();
            groupDropdown.options.Add(new TMP_Dropdown.OptionData() { text = "" });
            foreach (KeyValuePair<string, List<FormationData>> group in formationGroups)
            {
                groupDropdown.options.Add(new TMP_Dropdown.OptionData() { text = $"{group.Key}" });
            }
        }

        public void UpdateUIWithData(FormationInWave fInWave)
        {
            formationInWave = fInWave;
            _formation = fInWave.formationData;
            itemIndex = fInWave.index;
            // Set group selected value;
            var groupSelected = !string.IsNullOrEmpty(_formation.groupName) ? _formation.groupName : "Default";
            var groupDropdownValue = groupDropdown.options.FindIndex(o => o.text == groupSelected);
            groupDropdown.SetValueWithoutNotify(groupDropdownValue);
            
            _formations = panelUI.GetListFormationInGroup(groupSelected);
            UpdateFormationDropdown(_formations);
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

        private void OnSelectGroup(int value)
        {
            var valueText = groupDropdown.options[value].text;
            _formations = panelUI.GetListFormationInGroup(valueText);
            UpdateFormationDropdown(_formations);
        }

        public void UpdateFormationDropdown(List<FormationData> formations)
        {
            formationDropdown.ClearOptions();
            formationDropdown.options.Add(new TMP_Dropdown.OptionData() { text = "" });
            foreach (FormationData p in formations)
            {
                formationDropdown.options.Add(new TMP_Dropdown.OptionData() { text = $"{p.name}" });
            }
        }

        private void OnDeleteFormation()
        {
            panelUI.DeleteFormationsInWave(formationInWave);
        }
    }
}