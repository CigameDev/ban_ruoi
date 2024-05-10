using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LanguagePanel : MonoBehaviour
{
    [SerializeField] Button closeBtn, vnBtn, engBtn;
    private LanguageButton vnLanguageButton, engLanguageButton;

    private void Awake()
    {
        vnLanguageButton = vnBtn.gameObject.GetComponent<LanguageButton>(); 
        engLanguageButton = engBtn.gameObject.GetComponent<LanguageButton>();
    }

    private void OnEnable()
    {
        if (I2.Loc.LocalizationManager.CurrentLanguageCode == "vi")
        {
            vnLanguageButton.SelectLanguage(true);
            engLanguageButton.SelectLanguage(false);

        }
        else
        {
            vnLanguageButton.SelectLanguage(false);
            engLanguageButton.SelectLanguage(true);
        }
    }

    private void Start()
    {
        closeBtn.onClick.AddListener(OnClickCloseBtn);
        vnBtn.onClick.AddListener(OnClickVnBtn);
        engBtn.onClick.AddListener(OnClickEngBtn);
    }

    private void OnClickEngBtn()
    {
        vnLanguageButton.SelectLanguage(false);
        engLanguageButton.SelectLanguage(true);
        I2.Loc.LocalizationManager.CurrentLanguageCode = "en";

    }

    private void OnClickVnBtn()
    {
        vnLanguageButton.SelectLanguage(true);
        engLanguageButton.SelectLanguage(false);
        I2.Loc.LocalizationManager.CurrentLanguageCode = "vi";

    }

    private void OnClickCloseBtn()
    {
        this.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        closeBtn.onClick.RemoveListener(OnClickCloseBtn);
        vnBtn.onClick.RemoveListener(OnClickVnBtn);
        engBtn.onClick.RemoveListener(OnClickEngBtn);
    }

}
