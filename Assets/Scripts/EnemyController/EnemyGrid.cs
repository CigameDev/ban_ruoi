using com.ootii.Messages;
using DG.Tweening;
using Game02ToolEditor;
using Game02ToolEditor.Wave;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGrid : MonoBehaviour
{
    [SerializeField] private GameObject cellPrefab;

    public bool isEditMode;

    public int maxCol = 0;

    public int maxRow = 0;

    private EnemySettings enemySettings;

    [SerializeField] public Dictionary<string, EnemyCell> enemyCells = new();

    [SerializeField] public List<Dictionary<string, EnemyCell>> listFormations = new();

    public List<EnemyCell> listCells = new();

    private Vector3 centerPoint;

    public Dictionary<int, Dictionary<string, EnemyCell>> cols = new();

    public float cellWidth;
    public float cellHeight;

    // Start is called before the first frame update
    void Awake()
    {
        enemySettings = GameServiceManager.Instance.enemySettings;
        ResetPosition();
    }

    private void OnEnable()
    {
        MessageDispatcher.AddListener(EventsMessages.ON_ENEMY_DIE, OnEnemyDie);
        MessageDispatcher.AddListener(EventsMessages.ON_CALL_REINFORCEMENT, OnCallReinforcement);
    }

    private void OnDisable()
    {
        MessageDispatcher.RemoveListener(EventsMessages.ON_ENEMY_DIE, OnEnemyDie);
        MessageDispatcher.RemoveListener(EventsMessages.ON_CALL_REINFORCEMENT, OnCallReinforcement);
    }

    public void UpdateGrid(int c, int r)
    {
        maxCol = c;
        maxRow = r;
        for (var i = 0; i < c; i++)
        {
            for (var j = 0; j < r; j++)
            {
                var enemyCell = listCells.Find(c => c.col == i && c.row == j);
                if (enemyCell == null)
                {
                    var cellObj = Instantiate(cellPrefab, transform);
                    enemyCell = cellObj.GetComponent<EnemyCell>();
                    enemyCell.UpdateCell(i, j);
                    listCells.Add(enemyCell);
                } 
                enemyCell.transform.localPosition = CalculatePosition(i, j);
                enemyCell.SetDead(false);
            }
        }
        
        enemyCells.Clear();
        cols.Clear();
    }

    public void UpdateEnemyCells(List<EnemyGridCell> enemyGridCells) {
        Debug.Log($"enemyGridCells {enemyGridCells.Count}");
        for (var i = 0; i < enemyGridCells.Count; i++)
        {
            var enemyGridCell = enemyGridCells[i];
            foreach (KeyValuePair<string, EnemyCell> enemyCell in enemyCells)
            {
                if(enemyGridCell.enemyPos == enemyCell.Key)
                {
                    enemyCell.Value.SetDead(enemyGridCell.enemyType != EnemyType.Swarm);
                    Debug.Log($"enemyGridCell.enemyType != EnemyType.Swarm {enemyGridCells.Count} {enemyGridCell.enemyType != EnemyType.Swarm} {enemyGridCell.enemyType}");
                    break;
                } 
            }
        }
    }

    public void SetupCell(EnemyGridCell cellData)
    {
        enemyCells[cellData.enemyPos] = listCells.Find(c => c.col == cellData.col && c.row == cellData.row);
        if (cellData.enemyColor != EnemyColor.none) enemyCells[cellData.enemyPos].enemyColor = cellData.enemyColor;
        if (!cols.ContainsKey(cellData.col))
        {
            cols[cellData.col] = new Dictionary<string, EnemyCell>();
        }
        cols[cellData.col][cellData.enemyPos] = enemyCells[cellData.enemyPos];
    }

    private Vector3 CalculatePosition(int col, int row)
    {
        cellWidth = enemySettings.gridEnemyWidth / maxCol;
        cellHeight = enemySettings.gridEnemyHeight / maxRow;
        var cellPos = new Vector3(-enemySettings.gridEnemyWidth / 2 + cellWidth * col + cellWidth/2, enemySettings.gridEnemyHeight/2 - enemySettings.gridSpacing.y - (cellHeight * row), 0f);
        return cellPos;
    }

    public void IdleSlowMoving()
    {
        var movingOffset = UnityEngine.Random.Range(enemySettings.minOffsetHorizontal, enemySettings.maxOffsetHorizontal);
        base.transform.DOMoveX(base.transform.position.x + movingOffset, enemySettings.horizontalMoveDuration).SetLoops(-1, LoopType.Yoyo);
    }

    public void ResetPosition()
    {
        transform.DOKill();
        if (centerPoint != null && centerPoint != Vector3.zero)
        {
            transform.position = centerPoint;
        }
        else
        {
            var topEdge = Camera.main.orthographicSize;
            var offset = Vector3.zero;
            if (isEditMode)
            {
                topEdge = 5.5f;
            }

            transform.position = new Vector3(0, topEdge - enemySettings.gridEnemyHeight / 2 - 1f, 0f);
            if (WaveManager.Instance != null)
            {
                offset = WaveManager.Instance.GetPreviewPanelOffset();
                transform.position += offset;
            }
            centerPoint = transform.position;
        }
    }

    public Dictionary<int, Dictionary<string, EnemyCell>> GetEmptyCols()
    {
        Dictionary <int, Dictionary<string, EnemyCell>> cells = new();
        for (var i = 0; i < maxCol; i++)
        {
            if (cols.ContainsKey(i))
            {
                var empty = true;
                foreach (KeyValuePair<string, EnemyCell> cell in cols[i])
                {
                    if (!cell.Value.isDead)
                    {
                        empty = false;
                        //Debug.Log($"GetEmptyCols notempty {i} {cell.Value.col} {cell.Value.row}");
                        break;
                    }
                }
                if (empty) {
                    cells.Add(i, cols[i]);
                    //Debug.Log($"GetEmptyCols empty {i}");
                }
            }
            
        }
        return cells;
    }
   

    public void UpdateListFormation()
    {
        Dictionary<string, EnemyCell> cells = new Dictionary<string, EnemyCell>();
       
        listFormations.Add(cells);
    }

    public void OnEnemyDie(IMessage message)
    {
        var enemyPos = (System.Tuple<string, Transform>)message.Data;
        if (!enemyCells.ContainsKey(enemyPos.Item1)) return;
        enemyCells[enemyPos.Item1].SetDead(true);
    }

    public void OnCallReinforcement(IMessage message)
    {
        var enemyPos = (string)message.Data;
        if (!enemyCells.ContainsKey(enemyPos)) return;
        enemyCells[enemyPos].SetDead(false);
    }

    public Vector3 GetGridCenterPoint()
    {
        return centerPoint;
    }

    public Vector3 GetGridCellPosition(int col, int row)
    {
        var cell = listCells.Find(c => c.col == col && c.row == row);
        if(cell != null)
        {
            return cell.transform.position;
        } else
        {
            return Vector3.zero;
        }
        
    }
}
