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
        [SerializeField] private int rowLength;
        [SerializeField] private int colLength;
        [SerializeField] public TMP_Text txtEnemyCount;
        public float spacingX;
        public float spacingY;
        public int enemyCount;

        private string[,] formationGrid;

        private const int rows = 7, cols = 7;
        private List<string> listEnemies = new();
        private List<EnemyGridCell> listSelectedEnemies = new();
        private List<EnemyGridCell> listEnemiesChangePos = new();
        private List<WaveGridItem> enemyGridItems = new();
        private string[,] enemyGrid;

        // Start is called before the first frame update
        void Start()
        {
            EventsRegister();
            EventsListener();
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
                            listEnemies.Add(enemyGrid[x, y]);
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
                var index = listEnemies.FindIndex(s => s == cell.enemyPos);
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
                        formationItem.OnUpdateEnemyGrid(enemyGrid); // Remove from Data
                    }
                   
                    indexRemoved.Add(i);// Remove from cached list
                }
            }
            for(var j = indexRemoved.Count - 1; j > -1; j--)
            {
                listSelectedEnemies.RemoveAt(indexRemoved[j]);
            }
        }

        public List<string> GetListEnemies()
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
            for (int x = 0; x < colLength; x++)
            {
                for (int y = 0; y < rowLength; y++)
                {
                    if(x == enemy.col && y == enemy.row)
                    {
                        enemyGrid[x, y] = enemy.enemyPos;
                        
                    } else
                    {
                        if (!string.IsNullOrEmpty(enemyGrid[x, y]) || enemyGrid[x, y] != "0") continue;
                        enemyGrid[x, y] = "0";
                    }
                }
            }
            //EventDispatcher.TriggerEvent(EventMessages.UPDATE_ENEMY_GRID, enemyGrid);
            formationItem.OnUpdateEnemyGrid(enemyGrid);
            // Update View
            listSelectedEnemies.Add(enemy);
            List<string> list = new List<string>();
            foreach (string e in listEnemies)
            {
                var found = listSelectedEnemies.FindIndex(se => se.enemyPos == e);
                if (found > -1) continue;
                list.Add(e);
            }
            var listEnemyLeft = GetEnemiesLeft();
            foreach (WaveGridItem gridItem in gridItems)
            {
                gridItem.UpdateOptions(listEnemyLeft);
            }
            
        }

        private void OnEnemyisRemoved(object data)
        {
            // Update Data
            var tuple = (Tuple<Vector2Int, WaveGridToolEditor>)data;
            if (tuple.Item2 != this) return;
            var cell = tuple.Item1;
            enemyGrid[cell.x, cell.y] = "";
            formationItem.OnUpdateEnemyGrid(enemyGrid);
            // Update View
            var found = listSelectedEnemies.FindIndex(e => e.col == cell.x && e.row == cell.y);
            if (found > -1) listSelectedEnemies.RemoveAt(found);
            var listEnemyLeft = GetEnemiesLeft();
            foreach (WaveGridItem gridItem in gridItems)
            {
                gridItem.UpdateOptions(listEnemyLeft);
            }
        }

        public List<string> GetEnemiesLeft()
        {
            List<string> list = new List<string>();
            if (listEnemies.Count <= 0) return list;
            for (var i = 0; i < listEnemies.Count; i++)
            {
                var e = listEnemies[i];
                var found = listSelectedEnemies.Find(se => se.enemyPos == e);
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
                    var stringEnemy = $"{pathInWave.index}-{i + 1}";
                    listEnemies.Add(stringEnemy);
                }
            }
        }

        private void SyncEnemyOnGrid()
        {
            for(var j = 0; j < listEnemiesChangePos.Count; j++) {
                var cell = listEnemiesChangePos[j];
                //remove from db
                enemyGrid[cell.col, cell.row] = "";

                for (var i = 0; i < enemyGridItems.Count; i++)
                {
                    var gridItem = enemyGridItems[i];
                    if (string.IsNullOrEmpty(gridItem.GetEnemyCellPos()))
                    {
                        // add new position
                        cell.col = gridItem.col;
                        cell.row = gridItem.row;
                        listEnemies.Add(cell.enemyPos);
                        listSelectedEnemies.Add(cell);

                        gridItem.SetEnemyGridCell(cell);

                        // add new position to db
                        enemyGrid[gridItem.col, gridItem.row] = cell.enemyPos;
                        formationItem.OnUpdateEnemyGrid(enemyGrid);
                    }
                }
            }
        }
    }
}