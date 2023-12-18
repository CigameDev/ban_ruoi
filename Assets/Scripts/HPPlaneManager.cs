using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HPPlaneManager : MonoBehaviour
{
    private PlaneController planeController;

    [SerializeField] GameObject gameObjectHP;
    [SerializeField] GameObject gameObjectHPWeak;


    private void OnEnable()
    {
        OnStart();
    }

    //private void Start()
    //{
    //    OnStart();
    //}

    

    private void OnStart()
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

        if(percentHP >= 0.15f)
        {
            ShowHPStrong(true);
            //gameObjectHP.transform.localScale = new Vector3(percentHP, 1, 1);
            gameObjectHP.transform.DOScaleX(percentHP, 0.1f).SetEase(Ease.OutQuad);
        }
        else
        {
            ShowHPStrong(false);
            gameObjectHPWeak.transform.DOScaleX(percentHP, 0.1f).SetEase(Ease.OutQuad);
        }
    }    
}
