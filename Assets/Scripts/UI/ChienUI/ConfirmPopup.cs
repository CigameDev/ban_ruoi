using EazyEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConfirmPopup : UIElement
{
    [SerializeField] Button continueBtn, nothankBtn_01, nothankBtn_02;

    private void Start()
    {
        continueBtn.onClick.AddListener(OnClickContinueBtn);
        nothankBtn_01.onClick.AddListener(OnClickNothankBtn);
        nothankBtn_02.onClick.AddListener(OnClickNothankBtn);
    }

    private void OnClickNothankBtn()
    {
        close();
    }

    private void OnClickContinueBtn()
    {
        close();
    }

    private void OnDestroy()
    {
        continueBtn.onClick.RemoveListener(OnClickContinueBtn);
        nothankBtn_01.onClick.RemoveListener(OnClickNothankBtn);
        nothankBtn_02.onClick.RemoveListener(OnClickNothankBtn);
    }
}
