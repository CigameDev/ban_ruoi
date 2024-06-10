using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DelayClickButton : MonoBehaviour
{
    [SerializeField] private float timeDelayClick = 0.5f;
    private Button button;

    private void OnEnable()
    {
        if(button != null)
        {
            button.interactable = true;
        }
    }
    void Start()
    {
        button = GetComponent<Button>();
        if(button != null )
        {
            button.onClick.AddListener(OnClickButton);
        }
    }

    private void OnClickButton()
    {
        if(button.gameObject.activeSelf)
        {
            StartCoroutine(IEClickButton());
        }
    }

    private void OnDestroy()
    {
        if(button != null)
        {
            button.onClick.RemoveListener(OnClickButton);
        }
    }

    private IEnumerator IEClickButton()
    {
        button.interactable = false;
        yield return new WaitForSeconds(timeDelayClick);
        button.interactable = true;
    }

}
