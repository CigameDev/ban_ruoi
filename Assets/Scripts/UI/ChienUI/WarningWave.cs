using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarningWave : MonoBehaviour
{
    private float timeDisable = 1.5f;
    private void OnEnable()
    {
        Invoke(nameof(Hide), timeDisable);
    }

    private void Hide()
    {
        this.gameObject.SetActive(false);
    }    
}
