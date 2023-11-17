using Game02ToolEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCell : MonoBehaviour
{
    public int col;

    public int row;

    public EnemyColor enemyColor;

    public bool isDead;

    public void UpdateCell(int c, int r)
    {
        col = c;
        row = r;
    }

    public void SetDead(bool dead)
    {
        isDead = dead;
    }
}
