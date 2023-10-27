using DG.Tweening;
using Game02ToolEditor;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGrid : MonoBehaviour
{
    [SerializeField] private GameObject cellPrefab;

    private int maxCol = 0;

    private int maxRow = 0;

    private EnemySettings enemySettings;

    public Dictionary<string, EnemyCell> enemyCells = new();

    public List<EnemyCell> listCells = new();

    // Start is called before the first frame update
    void Start()
    {
        enemySettings = GameServiceManager.Instance.enemySettings;
        transform.position = new Vector3(0, Camera.main.orthographicSize - enemySettings.gridEnemyHeight/2 - 1f, 0f);
    }

    public void UpdateGrid(int c, int r)
    {
        maxCol = c;
        maxRow = r;
        for (var i = 0; i < c; i++)
        {
            for(var j = 0; j < r; j++)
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
            }
        }
        
        enemyCells.Clear();
    }

    public void SetupCell(EnemyGridCell cellData)
    {
        enemyCells[cellData.enemyPos] = listCells.Find(c => c.col == cellData.col && c.row == cellData.row);
    }

    private Vector3 CalculatePosition(int col, int row)
    {
        var cellWidth = enemySettings.gridEnemyWidth / maxCol;
        var cellHeight = enemySettings.gridEnemyHeight / maxRow;
        var cellPos = new Vector3(-enemySettings.gridEnemyWidth / 2 + cellWidth * col + cellWidth/2, enemySettings.gridEnemyHeight/2 - enemySettings.gridSpacing.y - (cellHeight * row), 0f);
        return cellPos;
    }

    public void IdleSlowMoving(float movingOffset)
    {
        var moveX = UnityEngine.Random.Range(0, movingOffset);
        if (movingOffset <= 0) return;
        base.transform.DOMoveX(base.transform.position.x + movingOffset, 1f).SetLoops(-1, LoopType.Yoyo);
    }

    public void ResetPosition()
    {
        transform.DOKill();
        transform.position = new Vector3(0, Camera.main.orthographicSize - enemySettings.gridEnemyHeight / 2 - 1f, 0f);
    }
}
