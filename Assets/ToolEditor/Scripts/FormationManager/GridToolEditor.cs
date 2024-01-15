using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game02ToolEditor
{
    public class GridToolEditor : MonoBehaviour, IGridToolEditor
    {
        [SerializeField] private GridLayoutGroup gridLayout;
        [SerializeField] private GameObject gridItemPrefab;
        [SerializeField] private List<GridItem> gridItems;
        [SerializeField] private int rowLength;
        [SerializeField] private int colLength;
        [SerializeField] public TMP_Text txtEnemyCount;
        public float spacingX;
        public float spacingY;
        public int enemyCount;

        private string[,] formationGrid;

        private const int rows = 7, cols = 7;

        // Start is called before the first frame update
        void Start()
        {
            EventsRegister();
        }

        public void EventsRegister()
        {
            formationGrid = new string[rowLength, colLength];
            EventDispatcher.RegisterListener(EventMessages.ON_GRID_CHANGED);
            EventDispatcher.AddListener(EventMessages.ON_GRID_CHANGED, OnGridChanged);
        }

        // Update is called once per frame
        public void GenerateGrid(int rLength = rows, int cLength = cols)
        {
            colLength = cLength;
            rowLength = rLength;
            formationGrid = new string[cLength, rLength];
            ClearGrid();
            Debug.Log($"{colLength} {rowLength}");
            for(int x = 0; x < colLength; x++)
            {
                for(int y = 0; y < rowLength; y++)
                {
                    var gridItemObj = Instantiate(gridItemPrefab, transform);
                    gridItemObj.SetActive(true);
                    if (gridItemObj.TryGetComponent(out GridItem gridItem))
                    {
                        gridItem.UpdateData(x, y);
                        gridItems.Add(gridItem);
                        Debug.Log($"col {x} row {y} {formationGrid[x, y]}"); 
                        formationGrid[x, y] = "0";
                    }
                }
            }
        }

        public void UpdateGrid(string[,] formationData)
        {
            enemyCount = 0;
            formationGrid = formationData;
            for (int x = 0; x < colLength; x++)
            {
                for (int y = 0; y < rowLength; y++)
                {
                    if (y >= colLength) continue;
                    var gridItem = gridItems.Find(i => i.col == x && i.row == y);
                    Debug.Log($"{x} {y} {rowLength} {colLength}");
                    if (formationData[x, y] != "0") enemyCount++;
                    gridItem.ToggleOn(formationData[x, y] != "0");
                }
            }
            if(txtEnemyCount != null) txtEnemyCount.text = $"Number of enemy: {enemyCount}";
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
            enemyCount = 0;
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

        public int GetEnemyCount()
        {
            return enemyCount;
        }
    }
}