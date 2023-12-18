using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Game02ToolEditor.Wave;
using Newtonsoft.Json;

namespace Game02ToolEditor
{
    public class WaveGridToolEditor : MonoBehaviour, IGridToolEditor
    {
        [SerializeField] private Wave.FormationItem formationItem;
        [SerializeField] private GridLayoutGroup gridLayout;
        [SerializeField] private GameObject gridItemPrefab;
        [SerializeField] private List<WaveGridItem> gridItems;
        [SerializeField] private GameObject ECBItem;
        [SerializeField] private int rowLength;
        [SerializeField] private int colLength;
        [SerializeField] public TMP_Text txtEnemyCount;
        public float spacingX;
        public float spacingY;
        public int enemyCount;

        private string[,] formationGrid;

        private const int rows = 7, cols = 7;
        private List<EnemyInWave> listEnemies = new();
        private List<EnemyGridCell> listSelectedEnemies = new();
        private List<EnemyGridCell> listEnemiesChangePos = new();
        private List<WaveGridItem> enemyGridItems = new();
        private string[,] enemyGrid;
        private PathInWave _curPathInWave;

        // Start is called before the first frame update
        void Start()
        {
            EventsRegister();
            //EventsListener();
        }

        public void EventsRegister()
        {
            formationGrid = new string[rowLength, colLength];
            EventDispatcher.RegisterListener(EventMessages.ON_GRID_CHANGED);
            EventDispatcher.RegisterListener(EventMessages.ON_ENEMY_IS_SELECTED);
            EventDispatcher.RegisterListener(EventMessages.ON_ENEMY_IS_REMOVED);
            EventDispatcher.RegisterListener(EventMessages.UPDATE_ENEMY_GRID);
        }

        public void EventsListener()
        {
            RemoveListener();
            EventDispatcher.AddListener(EventMessages.ON_GRID_CHANGED, OnGridChanged);
            EventDispatcher.AddListener(EventMessages.UPDATE_PATH_IN_WAVE, OnUpdatePathFromUI);
            EventDispatcher.AddListener(EventMessages.ON_ENEMY_IS_SELECTED, OnEnemyisSelected);
            EventDispatcher.AddListener(EventMessages.ON_ENEMY_IS_REMOVED, OnEnemyisRemoved);
        }

        public void RemoveListener()
        {
            EventDispatcher.RemoveListener(EventMessages.ON_GRID_CHANGED, OnGridChanged);
            EventDispatcher.RemoveListener(EventMessages.UPDATE_PATH_IN_WAVE, OnUpdatePathFromUI);
            EventDispatcher.RemoveListener(EventMessages.ON_ENEMY_IS_SELECTED, OnEnemyisSelected);
            EventDispatcher.RemoveListener(EventMessages.ON_ENEMY_IS_REMOVED, OnEnemyisRemoved);
        }

        // Update is called once per frame
        public void GenerateGrid(int rLength = rows, int cLength = cols)
        {
            colLength = cLength;
            rowLength = rLength;
            formationGrid = new string[cLength, rLength];
            enemyGrid = new string[colLength, rowLength];
            ClearGrid();
            for(int x = 0; x < colLength; x++)
            {
                for(int y = 0; y < rowLength; y++)
                {
                    var gridItemObj = Instantiate(gridItemPrefab, transform);
                    gridItemObj.SetActive(true);
                    if (gridItemObj.TryGetComponent(out WaveGridItem gridItem))
                    {
                        gridItem.UpdateData(x, y);
                        gridItems.Add(gridItem);
                        formationGrid[x, y] = "0";
                    }
                }
            }
            RemoveListener();
            EventsListener();
        }

        public void UpdateGrid(string[,] formationData)
        {
            enemyCount = 0;
            var listPathsInWave = WaveManager.Instance.GetWaveData().paths;
            UpdateListEnemies(listPathsInWave);
            var listEnemyLeft = GetEnemiesLeft();
            formationGrid = formationData;
            for (int x = 0; x < colLength; x++)
            {
                for (int y = 0; y < rowLength; y++)
                {
                    var gridItem = gridItems.Find(i => i.col == x && i.row == y);
                    if (formationGrid[x, y] != "0") enemyCount++;
                    gridItem.ToggleOn(formationGrid[x, y] != "0");
                    gridItem.DropdownEnable(formationGrid[x, y] != "0");
                    gridItem.UpdateOptions(listEnemyLeft);
                    if(formationGrid[x, y] != "0")
                    {
                        enemyGridItems.Add(gridItem);
                    }
                }
            }
            if(txtEnemyCount != null) txtEnemyCount.text = $"Number of enemy: {enemyCount}";
        }

        public void UpdateGridWithData(string enemyPosition)
        {
            enemyGrid = JsonConvert.DeserializeObject<string[,]>(enemyPosition);
            listEnemies.Clear();
            listSelectedEnemies.Clear();
            for (int x = 0; x < colLength; x++)
            {
                for (int y = 0; y < rowLength; y++)
                {
                    if (!string.IsNullOrEmpty(enemyGrid[x, y]) && enemyGrid[x, y] != "0" )
                    {
                        var cell = new EnemyGridCell(x, y, enemyGrid[x, y]);
                        if (formationGrid[x, y] != "0") { //sync with formation Grid
                            EnemyInWave newEnemyInWave = new();
                            
                            Debug.Log($"enemyGrid[x, y] {enemyGrid[x, y]}");
                            var enemyStringArr = enemyGrid[x, y].Split(",");
                            if (enemyStringArr.Length > 1)
                            {
                                cell.enemyColor = (EnemyColor)System.Enum.Parse(typeof(EnemyColor), enemyStringArr[1]);
                                cell.enemyPos = enemyStringArr[0];
                                newEnemyInWave.enemyPos = enemyStringArr[0];
                                if (enemyStringArr.Length > 2 && !string.IsNullOrEmpty(enemyStringArr[2]))
                                {
                                    cell.enemyType = (EnemyType)System.Enum.Parse(typeof(EnemyType), enemyStringArr[2]);
                                    newEnemyInWave.enemyType = (EnemyType)System.Enum.Parse(typeof(EnemyType), enemyStringArr[2]);
                                }

                                if (enemyStringArr.Length > 3 && !string.IsNullOrEmpty(enemyStringArr[3]))
                                {
                                    cell.enemyRank = (EnemyRank)System.Enum.Parse(typeof(EnemyRank), enemyStringArr[3]);
                                    newEnemyInWave.enemyRank = (EnemyRank)System.Enum.Parse(typeof(EnemyRank), enemyStringArr[3]);
                                    
                                }
                            }
                            listEnemies.Add(newEnemyInWave);
                            listSelectedEnemies.Add(cell);
                            var gridItem = gridItems.Find(i => i.col == x && i.row == y);
                            if(gridItem != null)
                            {
                                gridItem.SetEnemyGridCell(cell);
                            }
                        } else
                        {
                            Debug.Log($"{cell.col} {cell.row} {cell.enemyPos}");
                            listEnemiesChangePos.Add(cell);
                        }
                    }
                }
            }
            
            SyncEnemyOnGrid();
            
            var listEnemyLeft = GetEnemiesLeft();
            foreach (WaveGridItem gridItem in gridItems)
            {
                gridItem.UpdateOptions(listEnemyLeft);
            }
            Invoke(nameof(ShowEnemyEliteGrid), 1f);
        }

        public void UpdateUI(int col, int row, float sx, float sy)
        {
            colLength = col;
            rowLength = row;
            spacingX = sx;
            spacingY = sy;
            gridLayout.spacing = new Vector2(spacingX, spacingY);
            gridLayout.constraintCount = colLength;
            RectTransform rect = gridLayout.GetComponent<RectTransform>();
            var cellSizeX = (rect.rect.width - spacingX * (colLength - 1)) / colLength;
            var cellSizeY = (rect.rect.height - spacingY * (rowLength - 1)) / rowLength;
            gridLayout.cellSize = new Vector2(cellSizeX, cellSizeY);
        }

        public void ClearGrid()
        {
            IEnumerator enumerator = base.transform.GetEnumerator();
            try
            {
                while (enumerator.MoveNext())
                {
                    Transform transform = (Transform)enumerator.Current;
                    UnityEngine.Object.Destroy(transform.gameObject);
                }
            }
            finally
            {
                IDisposable disposable;
                if ((disposable = (enumerator as IDisposable)) != null)
                {
                    disposable.Dispose();
                }
            }
            gridItems.Clear();
            listSelectedEnemies.Clear();
        }

        public void OnGridChanged(object data)
        {
            enemyCount = 0;
            for (int x = 0; x < colLength; x++)
            {
                for (int y = 0; y < rowLength; y++)
                {
                    var gridItem = gridItems.Find(i => i.col == x && i.row == y);
                    if (gridItem.CheckIsOn()) enemyCount++;
                    formationGrid[x, y] = gridItem.CheckIsOn()?"1":"0";
                }
            }

            if(txtEnemyCount != null) txtEnemyCount.text = $"Number of enemy: {enemyCount}";
        }

        public string[,] GetGridData() {
            return formationGrid;
        }

        public void FlipGrid()
        {
            var grid = new string[colLength, rowLength];
            for (int i = 0; i < colLength; i++)
            {
                for (int j = 0; j < rowLength; j++)
                {
                    grid[i, rowLength - 1 - j] = formationGrid[i, j];
                }
            }
            GenerateGrid(colLength, rowLength);
            formationGrid = grid;
            UpdateGrid(formationGrid);
        }

        void OnUpdatePathFromUI(object data)
        {
            var listPathInWave = (List<PathInWave>)data;
            
            UpdateListEnemies(listPathInWave);
            var listEnemyLeft = GetEnemiesLeft();
            foreach (WaveGridItem gridItem in gridItems)
            {
                gridItem.UpdateOptions(listEnemyLeft);
            }
            List<int> indexRemoved = new();
            for(var i = 0; i < listSelectedEnemies.Count; i++) // remove selected enemy which is no longer in list enemies;
            {
                var cell = listSelectedEnemies[i];
                var index = listEnemies.FindIndex(s => s.enemyPos == cell.enemyPos);
                if(index <= -1)
                {
                    var found = gridItems.Find(item => item.col == cell.col && item.row == cell.row);
                    if (found)
                    {
                        found.ClearSelectedOption(); // Remove from UI
                        for (int x = 0; x < colLength; x++) // Remove from enemyGrid
                        {
                            for (int y = 0; y < rowLength; y++)
                            {
                                if (x == found.col && y == found.row)
                                {
                                    enemyGrid[x, y] = "0";
                                }
                            }
                        }
                        
                    }
                    formationItem.OnUpdateEnemyGrid(enemyGrid); // Remove from Data
                    indexRemoved.Add(i);// Remove from cached list
                }
            }
            for(var j = indexRemoved.Count - 1; j > -1; j--)
            {
                listSelectedEnemies.RemoveAt(indexRemoved[j]);
            }
            
        }

        public List<EnemyInWave> GetListEnemies()
        {
            return listEnemies;
        }

        private void OnEnemyisSelected(object data)
        {
            // Update Data
            var tuple = (Tuple<EnemyGridCell, WaveGridToolEditor>)data;
            if (tuple.Item2 != this) return;
            var enemy = tuple.Item1;
            Debug.Log($"{enemy.enemyPos}");
            if(enemyGrid == null) enemyGrid = new string[colLength, rowLength];
            var enemyRankSettings = GameServiceManager.Instance.enemyRankSettings;
            var rankSetting = enemyRankSettings.enemyRanks.Find(r => r.rank == enemy.enemyRank);
            var sizeX = rankSetting != null?rankSetting.sizeX:1;
            var sizeY = rankSetting != null ?rankSetting.sizeY:1;
            var startX = -1;
            var startY = -1;
            for (int x = 0; x < colLength; x++)
            {
                for (int y = 0; y < rowLength; y++)
                {
                    if(x == enemy.col && y == enemy.row)
                    {
                        enemyGrid[x, y] = enemy.enemyPos;
                        enemyGrid[x, y] = enemyGrid[x, y] + $",{enemy.enemyColor},{enemy.enemyType},{enemy.enemyRank}";
                        
                    } else
                    {
                        if (!string.IsNullOrEmpty(enemyGrid[x, y]) || enemyGrid[x, y] != "0") continue;
                        enemyGrid[x, y] = "0";
                    }
                }
            }
            formationItem.OnUpdateEnemyGrid(enemyGrid);
            // Update View
            listSelectedEnemies.Add(enemy);
            /*List<EnemyInWave> list = new List<EnemyInWave>();
            foreach (EnemyInWave e in listEnemies)
            {
                var found = listSelectedEnemies.FindIndex(se => se.enemyPos == e.enemyPos);
                if (found > -1) continue;
                list.Add(e);
            }
            var listEnemyLeft = GetEnemiesLeft();
            foreach (WaveGridItem gridItem in gridItems)
            {
                gridItem.UpdateOptions(listEnemyLeft);
            }*/
            if (sizeX > 1)
            {
                startX = enemy.col;
                startY = enemy.row;
                var gridItem = gridItems.Find(i => i.col == startX && i.row == startY);
                var gridECB = Instantiate(ECBItem, formationItem.transform);
                gridECB.transform.position = gridItem.transform.position;
                if (gridECB.TryGetComponent(out ECBGrid ecbGrid))
                {
                    ecbGrid.GenerateGrid(sizeX, sizeY);
                    ecbGrid.UpdateUI(sizeX, sizeY, spacingX, spacingY, enemy.enemyPos, gridLayout.cellSize);
                }
                /*List<WaveGridItem> tempGridItems = new();
                for(var x = 0; x < sizeX; x++)
                {
                    for(var y = 0; y < sizeY; y++)
                    {
                        if (x == 0 && y == 0) continue;
                        var gridItem = gridItems.Find(i => i.col == startX + x && i.row == startY + y);
                        Debug.Log($"gridItem {x} {y}");
                        if (gridItem.isUsing)
                        {
                            Debug.Log($"gridItem {x} {y} {startX + x} {startY + y}");
                            GameServiceManager.Instance.ShowFloatMessage($"Không còn vị trí cho {enemy.enemyPos}");
                            foreach(WaveGridItem item in tempGridItems)
                            {
                                item.ToggleOn(false);
                                item.SetUsing(false);
                                item.SetToggleBGColor(enemy.enemyRank, true);
                            }
                            break;
                        } else
                        {
                            gridItem.ToggleOn(true);
                            gridItem.SetUsing(true);
                            tempGridItems.Add(gridItem);
                            gridItem.SetToggleBGColor(enemy.enemyRank);
                        }
                    }
                }*/
            }
        }

        private void OnEnemyisRemoved(object data)
        {
            // Update Data
            var tuple = (Tuple<EnemyGridCell, WaveGridToolEditor>)data;
            if (tuple.Item2 != this) return;
            var cell = tuple.Item1;
            enemyGrid[cell.col, cell.row] = "";
            var enemyRankSettings = GameServiceManager.Instance.enemyRankSettings;
            var rankSetting = enemyRankSettings.enemyRanks.Find(r => r.rank == cell.enemyRank);
            var sizeX = rankSetting.sizeX;
            var sizeY = rankSetting.sizeY;
            var startX = -1;
            var startY = -1;
            formationItem.OnUpdateEnemyGrid(enemyGrid);
            // Update View
            var found = listSelectedEnemies.FindIndex(e => e.col == cell.col && e.row == cell.row);
            if (found > -1) listSelectedEnemies.RemoveAt(found);
            var listEnemyLeft = GetEnemiesLeft();
            foreach (WaveGridItem gridItem in gridItems)
            {
                gridItem.UpdateOptions(listEnemyLeft);
            }
            if (sizeX > 1)
            {
                startX = cell.col;
                startY = cell.row;
                for (var x = 0; x < sizeX; x++)
                {
                    for (var y = 0; y < sizeY; y++)
                    {
                        if (x == 0 && y == 0) continue;
                        var gridItem = gridItems.Find(i => i.col == startX + x && i.row == startY + y);
                        if(!gridItem.toggle.interactable) gridItem.ToggleOn(false);
                        gridItem.SetUsing(false);
                        gridItem.SetToggleBGColor(EnemyRank.undefined, true);
                    }
                }
            }
        }

        public List<EnemyInWave> GetEnemiesLeft()
        {
            List<EnemyInWave> list = new List<EnemyInWave>();
            if (listEnemies.Count <= 0) return list;
            for (var i = 0; i < listEnemies.Count; i++)
            {
                var e = listEnemies[i];
                var found = listSelectedEnemies.Find(se => se.enemyPos == e.enemyPos);
                if (found != null) continue;
                list.Add(e);
            }
            //list.Sort();
            return list;
        }

        private void UpdateListEnemies(List<PathInWave> listPathInWave)
        {
            if (listPathInWave == null) return;
            var countPath = 0;
            listEnemies.Clear();
            foreach (PathInWave pathInWave in listPathInWave)
            {
                countPath++;
                for (int i = 0; i < pathInWave.totalEnemy; i++)
                {
                    var enemyInWave = new EnemyInWave();
                    var stringEnemy = $"{pathInWave.index}-{i + 1}";
                    var enemyName = pathInWave.enemyName;
                    var enemyNameArr = enemyName.Split("&");
                    var enemyNameStr = enemyNameArr[0];
                    EnemyType type = EnemyType.undefined;
                    EnemyRank rank = EnemyRank.undefined;
                    if (pathInWave.isBoss) {
                        type = EnemyType.Boss;
                        rank = EnemyRank.Champion;
                    } else
                    {
                        var settings = GameServiceManager.Instance.s_ListEnemies;
                        var enemyData = settings.enemies.Find(e => e.name == enemyNameStr);
                        if(enemyData != null)
                        {
                            type = enemyData.enemyType;
                            rank = enemyData.enemyRank;
                        }
                        
                    }

                    enemyInWave.enemyPos = stringEnemy;
                    enemyInWave.enemyType = type;
                    enemyInWave.enemyRank = rank;
                    listEnemies.Add(enemyInWave);
                }
            }
        }

        // Use when user select a new formation after fill all the enemyInWave to old formation
        private void SyncEnemyOnGrid()
        {
            for(var j = 0; j < listEnemiesChangePos.Count; j++) {
                var cell = listEnemiesChangePos[j];
                //remove from db
                enemyGrid[cell.col, cell.row] = "";

                for (var i = 0; i < enemyGridItems.Count; i++)
                {
                    var gridItem = enemyGridItems[i];
                    EnemyInWave newEnemyInWave = new();
                    if (string.IsNullOrEmpty(gridItem.GetEnemyCellPos()))
                    {
                        // add new position
                        cell.col = gridItem.col;
                        cell.row = gridItem.row;
                        newEnemyInWave.enemyPos = cell.enemyPos;
                        newEnemyInWave.enemyRank = cell.enemyRank;
                        newEnemyInWave.enemyType = cell.enemyType;

                        listEnemies.Add(newEnemyInWave);
                        listSelectedEnemies.Add(cell);

                        gridItem.SetEnemyGridCell(cell);

                        // add new position to db
                        enemyGrid[gridItem.col, gridItem.row] = cell.enemyPos;
                        formationItem.OnUpdateEnemyGrid(enemyGrid);
                    }
                }
            }
        }

        private void ShowEnemyEliteGrid()
        {
            foreach (EnemyGridCell enemy in listSelectedEnemies)
            {
                var enemyRankSettings = GameServiceManager.Instance.enemyRankSettings;
                var rankSetting = enemyRankSettings.enemyRanks.Find(r => r.rank == enemy.enemyRank);
                var sizeX = rankSetting != null?rankSetting.sizeX:1;
                var sizeY = rankSetting != null ? rankSetting.sizeY:1;
                var startX = -1;
                var startY = -1;
                if (sizeX > 1)
                {
                    startX = enemy.col;
                    startY = enemy.row;
                    var gridItem = gridItems.Find(i => i.col == startX && i.row == startY);
                    var gridECB = Instantiate(ECBItem, formationItem.transform);
                    gridECB.transform.position = gridItem.transform.position;
                    if (gridECB.TryGetComponent(out ECBGrid ecbGrid))
                    {
                        ecbGrid.GenerateGrid(sizeX, sizeY);
                        ecbGrid.UpdateUI(sizeX, sizeY, spacingX, spacingY, enemy.enemyPos, gridLayout.cellSize);
                    }
                    /*for (var x = 0; x < sizeX; x++)
                    {
                        for (var y = 0; y < sizeY; y++)
                        {
                            if (x == 0 && y == 0) continue;
                            var gridItem = gridItems.Find(i => i.col == startX + x && i.row == startY + y);
                            gridItem.ToggleOn(true);
                            gridItem.SetUsing(true);
                            gridItem.SetToggleBGColor(enemy.enemyRank);
                        }
                    }*/
                }
            }
        }
    }
}