using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using I2.Loc;
using Unity.VisualScripting;
using DG.Tweening;
using System;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using ZUnityIAP;

public class Test : MonoBehaviour, ILocalizationParamsManager
{
    [SerializeField] LocalizationParamsManager localizationParamsManager;
    [SerializeField] Localize localize;
    [SerializeField] Transform tf;
    [SerializeField] Button btn;
    [SerializeField] Button btnIAP;

    IRequirement requirement;

    [SerializeField] ShopDataVariable shopDataVariable;
    private void OnEnable()
    {
        localize.SetTerm("Test2");
        if (!LocalizationManager.ParamManagers.Contains(this))
        {
            LocalizationManager.ParamManagers.Add(this);
            LocalizationManager.LocalizeAll(true);
        }
        //localizationParamsManager.SetParameterValue("WINNER","HAHAHA");
        localizationParamsManager.SetParameterValue("Value", "HAHAHA");
        btn.onClick.AddListener(OnclickBtn);

    }

    private void Start()
    {

    }
    private void OnclickBtn()
    {
        Debug.Log("Click Button");
    }
    private void OnIAPInitialized(bool success)
    {
        if (success)
        {
            Debug.Log("IAP initialization successful.");
        }
        else
        {
            Debug.Log("IAP initialization failed.");
        }
    }

    private void OnDisable()
    {
        LocalizationManager.ParamManagers.Remove(this);
    }
    public virtual string GetParameterValue(string ParamName)
    {
        if (ParamName == "WINNER")
        {
            Debug.Log("1111111111111");
            return "Javier";
        }

        if (ParamName == "NUM PLAYERS")
        {
            Debug.Log("22222222222222");
            return 5.1.ToString();
        }
        if (ParamName == "Value")
        {
            Debug.Log("3333333333333");
            return "hm";
        }
        return "";
        //return null;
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
        if (Input.GetMouseButtonDown(0))
        {
        }

    }
}
