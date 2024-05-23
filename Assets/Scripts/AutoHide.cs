using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class AutoHide : MonoBehaviour
{
    [SerializeField] private float timeDelay = 0.2f;
    private void OnEnable()
    {
        Invoke(nameof(Hide), timeDelay);
    }

    private void Hide()
    {
        this.gameObject.SetActive(false);
    }    
}
