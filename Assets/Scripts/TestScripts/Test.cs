using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using I2.Loc;
using Unity.VisualScripting;
using DG.Tweening;
using System;

public class Test : MonoBehaviour, ILocalizationParamsManager
{
    [SerializeField]LocalizationParamsManager localizationParamsManager;
    [SerializeField] Transform tf;
    [SerializeField] Button btn;
    private void OnEnable()
    {
        if(!LocalizationManager.ParamManagers.Contains(this))
        {
            LocalizationManager.ParamManagers.Add(this);
            LocalizationManager.LocalizeAll(true);
        }
        localizationParamsManager.SetParameterValue("WINNER","HAHAHA");
        btn.onClick.AddListener(OnclickBtn);
    }

    private void OnclickBtn()
    {
        Debug.Log("Click Button");
    }

    private void OnDisable()
    {
        LocalizationManager.ParamManagers.Remove(this);
    }
    public string GetParameterValue(string ParamName)
    {
        if (ParamName == "WINNER") return "Javier";

        if(ParamName =="NUM PLAYERS")
        {
            return 5.1.ToString();
        }

        return null;
    }

    private void Update()
    {
        //if (Input.GetMouseButtonDown(0))
        //{
        //    tf.DOShakePosition(0.1f, 0.5f, 10, 90, false);
        //    //tf.DOShakePosition(0.1f, new Vector3(0,1f,0), 10, 90, false);
        //    btn.interactable = false;
        //}
        //else if (Input.GetMouseButtonDown(1))
        //{
        //    btn.interactable = true;
        //}
    }

}
