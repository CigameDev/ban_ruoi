using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IGridToolEditor
{
    void EventsRegister();
    void GenerateGrid(int rows, int cols);

    public void OnGridChanged(object data);

    public void UpdateUI(int col, int row, float sx, float sy);

    public void ClearGrid();

    public string[,] GetGridData();

    public void UpdateGrid(string[,] formationData);
}
