using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HpElite : MonoBehaviour
{
    [SerializeField] GameObject gameObjectHP;
    [SerializeField] GameObject gameObjectHPWeak;

    private void OnEnable()
    {
        ShowHPStrong(true);
        SetValueHealthBar(1f);
    }

    private void ShowHPStrong(bool isStrong)
    {
        gameObjectHP?.SetActive(isStrong);
        gameObjectHPWeak?.SetActive(!isStrong);
    }

    public void SetValueHealthBar(float percentHP)
    {
        if (percentHP <= 0) percentHP = 0;

        if (percentHP >= 0.15f)
        {
            ShowHPStrong(true);
            gameObjectHP.transform.localScale = new Vector3(percentHP, 1, 1);
        }
        else
        {
            ShowHPStrong(false);
            if (percentHP < 0.1f) percentHP = 0.1f;
            gameObjectHPWeak.transform.localScale = new Vector3(percentHP, 1, 1);
        }
    }
}
