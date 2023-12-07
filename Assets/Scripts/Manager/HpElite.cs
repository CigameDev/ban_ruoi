using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HpElite : MonoBehaviour
{
    [SerializeField] GameObject gameObjectHP;

    private void OnEnable()
    {
        SetValueHealthBar(1f);
    }

    public void SetValueHealthBar(float percentHP)
    {
        if (percentHP <= 0) percentHP = 0;
        gameObjectHP.transform.localScale = new Vector3(percentHP, 1, 1);
    }
}
