using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCell : MonoBehaviour
{
    public int col;

    public int row;


    public void UpdateCell(int c, int r)
    {
        col = c;
        row = r;
    }
}
