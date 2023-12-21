using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoDisable : MonoBehaviour
{
    [SerializeField] float timeWait = 0.1f;

    private void OnEnable()
    {
        Invoke(nameof(Hide), timeWait);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }    
}
