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

public class Test : MonoBehaviour, ILocalizationParamsManager
{
    [SerializeField]LocalizationParamsManager localizationParamsManager;
    [SerializeField] Localize localize;
    [SerializeField] Transform tf;
    [SerializeField] Button btn;
    [SerializeField] ListPackVariable goldPurchase;

    IRequirement requirement;
    private void OnEnable()
    {
        localize.SetTerm("Test2");
        if(!LocalizationManager.ParamManagers.Contains(this))
        {
            LocalizationManager.ParamManagers.Add(this);
            LocalizationManager.LocalizeAll(true);
        }
        //localizationParamsManager.SetParameterValue("WINNER","HAHAHA");
        localizationParamsManager.SetParameterValue("Value","HAHAHA");
        btn.onClick.AddListener(OnclickBtn);

        Debug.Log("So pack " + goldPurchase.Value.packs.Count);
    }

    private void OnclickBtn()
    {
        Debug.Log("Click Button");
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

        if(ParamName =="NUM PLAYERS")
        {
            Debug.Log("22222222222222");
            return 5.1.ToString();
        }
        if(ParamName =="Value")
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
        if(Input.GetMouseButtonDown(0))
        {
            RequiredOne();
        }

    }

    private void RequiredOne()
    {
        IRequirement requirement = goldPurchase.Value.packs[0].requirementOptions.GetActiveRequirement();
        //IRequirement requirement = goldPurchase.Value.packs[0].requirementOptions.GetActiveRequirement(0 ,));
        if (requirement != null)
        {
            Debug.Log(requirement.ToString());
            requirement.FillRequirement(null,success =>
            {
                if(success)
                {
                    Debug.Log("Nhan thuong thanh cong");
                }    
                else
                {
                    Debug.Log("Nhan thuong that bai");
                }
            }, () =>
            {
                Debug.Log("Nhan thuong that bai");
            }
                );
        }
        else
        {
            Debug.Log("Khong co Required nao hoat dong");
        }    
    }    

}
