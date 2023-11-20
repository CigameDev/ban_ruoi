using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game02ToolEditor.Wave
{
    public class ListPathItem : MonoBehaviour
    {
        [SerializeField] private ListPath panelUI;
        [SerializeField] private TMP_Dropdown groupDropdown;
        [SerializeField] private TMP_Dropdown pathDropdown;
        [SerializeField] private TMP_Dropdown enemyDropdown;
        [SerializeField] private TMP_InputField inputDelayTime;
        [SerializeField] private TMP_InputField inputSpawnInterval;
        [SerializeField] private TMP_InputField inputReturnTime;
        [SerializeField] private TMP_InputField inputTotalEnemy;
        [SerializeField] private TMP_InputField inputTotalSpeed;
        [SerializeField] private TMP_InputField inputTotalLoopSpeed;
        [SerializeField] private Toggle toggleIsBoss;
        [SerializeField] private Toggle toggleIsMinions;

        [SerializeField] private TMP_Text labelTotalLoopSpeed;

        [SerializeField] private Button btnDelete;
        [SerializeField] private Button btnEdit;

        [SerializeField] private Toggle toggleFlipX;
        [SerializeField] private Toggle toggleFlipY;

        public int itemIndex;
        private List<PathData> _pathDatas;
        private PathInWave pathInWave = new();

        // Start is called before the first frame update
        void Start()
        {
            pathDropdown.onValueChanged.AddListener(OnSetPath);
            enemyDropdown.onValueChanged.AddListener(OnSetEnemy);
            inputDelayTime.onEndEdit.AddListener(text => UpdateData());
            inputSpawnInterval.onEndEdit.AddListener(text => UpdateData());
            inputReturnTime.onEndEdit.AddListener(text => UpdateData());
            inputTotalEnemy.onEndEdit.AddListener(text => UpdateData());
            inputTotalSpeed.onEndEdit.AddListener(text => UpdateData());
            inputTotalLoopSpeed.onEndEdit.AddListener(text => UpdateData());
            toggleIsBoss.onValueChanged.AddListener(Toggle => UpdateData());
            toggleIsMinions.onValueChanged.AddListener(Toggle => UpdateData());
            toggleFlipX.onValueChanged.AddListener(OnFlipX);
            toggleFlipY.onValueChanged.AddListener(OnFlipY);

            btnDelete.onClick.AddListener(OnDeleteClicked);
            btnEdit.onClick.AddListener(OnEditClicked);

            groupDropdown.onValueChanged.AddListener(OnSelectGroup);
        }

        private void OnSetPath(int i)
        {
            UpdateData();
            panelUI.SetPath(itemIndex, pathInWave);
        }

        private void OnFlipX(bool isOn)
        {
            var newPoints = new List<PointData>(pathInWave.pathData.points);
            for (int i = 0; i < pathInWave.pathData.points.Count; i++)
            {
                var oldPos = pathInWave.pathData.points[i].position;
                var newPoint = new PointData();
                newPoints[i] = pathInWave.pathData.points[i].Clone(newPoint);
                newPoints[i].position = new Vector3(-1 * oldPos.x, oldPos.y, oldPos.z);
            }
            pathInWave.pathData.points = newPoints;
            pathInWave.pathData.subName = "aasdf";
            pathInWave.pathData.points[0].subName = "ccc";
            UpdateData();
            panelUI.SetPath(itemIndex, pathInWave);
        }

        private void OnFlipY(bool isOn)
        {
            var newPoints = new List<PointData>(pathInWave.pathData.points);
            for (int i = 0; i < pathInWave.pathData.points.Count; i++)
            {
                var oldPos = pathInWave.pathData.points[i].position;
                var newPoint = new PointData();
                newPoints[i] = pathInWave.pathData.points[i].Clone(newPoint);
                newPoints[i].position = new Vector3(oldPos.x, -1 * oldPos.y, oldPos.z);
            }
            pathInWave.pathData.points = newPoints;
            UpdateData();
            panelUI.SetPath(itemIndex, pathInWave);
        }

        private void OnSetEnemy(int i)
        {
            UpdateData();
        }

        public void UpdateUI(List<PathData> paths, int index, Dictionary<string, List<PathData>> pathGroups)
        {
            itemIndex = index;

            groupDropdown.ClearOptions();
            groupDropdown.options.Add(new TMP_Dropdown.OptionData() { text = "" });
            foreach(KeyValuePair<string, List<PathData>> group in pathGroups)
            {
                groupDropdown.options.Add(new TMP_Dropdown.OptionData() { text = $"{group.Key}" });
            }
            
            pathDropdown.ClearOptions();
            pathDropdown.options.Add(new TMP_Dropdown.OptionData() { text = "" });
            foreach (PathData p in paths)
            {
                pathDropdown.options.Add(new TMP_Dropdown.OptionData() { text = $"{p.name}_ID:{p.id}" });
            }

            if (GameServiceManager.Instance != null)
            {
                var listBoss = GameServiceManager.Instance.bossSettings.listBosses;
                var listEnemies = GameServiceManager.Instance.s_ListEnemies.enemies;

                enemyDropdown.ClearOptions();
                enemyDropdown.options.Add(new TMP_Dropdown.OptionData() { text = "" });
                foreach (EnemyData enemy in listEnemies)
                {
                    enemyDropdown.options.Add(new TMP_Dropdown.OptionData() { text = $"{enemy.name}_ID:{enemy.id}" });
                }
                foreach (BossData boss in listBoss)
                {
                    enemyDropdown.options.Add(new TMP_Dropdown.OptionData() { text = $"{boss.name}_ID:{boss.id}" });
                }
            }
        }

        public void UpdateUIWithData(PathInWave pInWave)
        {
            pathInWave = pInWave;

            // Set group selected value;
            var groupSelected = !string.IsNullOrEmpty(pInWave.pathData.groupName) ? pInWave.pathData.groupName : "Default";
            var groupDropdownValue = groupDropdown.options.FindIndex(o => o.text == groupSelected);
            groupDropdown.SetValueWithoutNotify(groupDropdownValue);
            _pathDatas = panelUI.GetListPathInGroup(groupSelected);
            UpdatePathDropdown(_pathDatas);

            var index = _pathDatas.FindIndex(p => p.id == pInWave.pathData.id) + 1;
            pathDropdown.SetValueWithoutNotify(index);
            itemIndex = pInWave.index;
            inputDelayTime.text = $"{pInWave.delayTime}";
            inputSpawnInterval.text = $"{pInWave.spawnInterval}";
            inputTotalEnemy.text = $"{pInWave.totalEnemy}";
            inputReturnTime.text = $"{pInWave.returnTime}";
            inputTotalSpeed.text = $"{pInWave.pathData.totalTime}";
            inputTotalLoopSpeed.text = $"{pInWave.pathData.totalLoopTime}";
            var enemyIndex = enemyDropdown.options.FindIndex(o => o.text == pInWave.enemyName);
            inputTotalLoopSpeed.gameObject.SetActive(pInWave.pathData.isLoop);
            labelTotalLoopSpeed.gameObject.SetActive(pInWave.pathData.isLoop);
            toggleIsBoss.isOn = pInWave.isBoss;
            toggleIsMinions.isOn = pathInWave.isMinions;
            enemyDropdown.SetValueWithoutNotify(enemyIndex);
            toggleFlipX.SetIsOnWithoutNotify(pathInWave.isFlipX);
            toggleFlipY.SetIsOnWithoutNotify(pathInWave.isFlipY);
        }

        void OnDeleteClicked()
        {
            EventDispatcher.TriggerEvent(EventMessages.ON_DELETE_PATH_FROM_WAVE, itemIndex);
        }

        public int GetTotalEnemy()
        {
            return int.Parse(inputTotalEnemy.text);
        }

        public void UpdateData()
        {
            if (pathInWave.pathData == null)
            {
                var newPathData = new PathData();
                pathInWave.pathData = _pathDatas[pathDropdown.value - 1].Clone(newPathData);
            }
            pathInWave.index = itemIndex;
            pathInWave.delayTime = float.Parse(inputDelayTime.text);
            pathInWave.spawnInterval = float.Parse(inputSpawnInterval.text);
            pathInWave.returnTime = float.Parse(inputReturnTime.text);
            pathInWave.totalEnemy = int.Parse(inputTotalEnemy.text);
            pathInWave.enemyName = enemyDropdown.options[enemyDropdown.value].text;
            pathInWave.pathData.totalTime = float.Parse(inputTotalSpeed.text);
            pathInWave.isBoss = toggleIsBoss.isOn;
            pathInWave.isMinions = toggleIsMinions.isOn;
            pathInWave.isFlipX = toggleFlipX.isOn;
            pathInWave.isFlipY = toggleFlipY.isOn;
            if (pathInWave.pathData.isLoop)
            {
                pathInWave.pathData.totalLoopTime = float.Parse(inputTotalLoopSpeed.text);
            }
            panelUI.UpdateData(pathInWave);
        }

        public void OnEditClicked()
        {
            panelUI.OpenPathEdit(itemIndex);
        }

        private void OnSelectGroup(int i)
        {
            var valueText = groupDropdown.options[i].text;
            _pathDatas = panelUI.GetListPathInGroup(valueText);
            UpdatePathDropdown(_pathDatas);
        }

        private void UpdatePathDropdown(List<PathData> paths) 
        {
            pathDropdown.ClearOptions();
            pathDropdown.options.Add(new TMP_Dropdown.OptionData() { text = "" });
            foreach (PathData p in paths)
            {
                pathDropdown.options.Add(new TMP_Dropdown.OptionData() { text = $"{p.name}_ID:{p.id}" });
            }
        }

        public PathInWave GetPathInWave()
        {
            return pathInWave;
        }
    }
}