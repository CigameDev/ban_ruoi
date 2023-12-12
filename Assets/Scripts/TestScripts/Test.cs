using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using I2.Loc;

public class Test : MonoBehaviour
{
    
    private void Awake()
    {
    }
    private void Start()
    {
        I2.Loc.LocalizationManager.CurrentLanguageCode = "vi";
    }
}
