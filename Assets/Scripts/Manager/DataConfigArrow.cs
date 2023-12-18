using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DataConfigArrow", menuName = "Game02/DataConfigArrow", order = 1)]
public class DataConfigArrow : ScriptableObject
{
    public Vector3 anchoredPositionRight;
    public Vector3 anchoredPositionLeft;
    public Vector3 eulerAnglesRight;
    public Vector3 eulerAnglesLeft;

    public float distanceXItem;
}
