using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using I2.Loc;
using Unity.VisualScripting;

public class Test : MonoBehaviour, ILocalizationParamsManager
{
    [SerializeField]LocalizationParamsManager localizationParamsManager;
    private void OnEnable()
    {
        if(!LocalizationManager.ParamManagers.Contains(this))
        {
            LocalizationManager.ParamManagers.Add(this);
            LocalizationManager.LocalizeAll(true);
        }
        localizationParamsManager.SetParameterValue("WINNER","HAHAHA");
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
}
