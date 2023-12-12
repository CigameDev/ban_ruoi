using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class I2GlobalParameters : MonoBehaviour, ILocalizationParamsManager
{
    private void OnEnable()
    {
        if (!LocalizationManager.ParamManagers.Contains(this))
        {
            LocalizationManager.ParamManagers.Add(this);
            LocalizationManager.LocalizeAll(true);
        }
    }

    private void OnDisable()
    {
        LocalizationManager.ParamManagers.Remove(this);
    }

    public string GetParameterValue(string ParamName)
    {
        if (ParamName == "WINNER") return "Javier";

        if (ParamName == "NUM PLAYERS")
        {
            return 5.1.ToString();
        }

        return null;
    }

}
