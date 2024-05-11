using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LanguageButton : MonoBehaviour
{
    [SerializeField] GameObject bg;//chi hien khi duoc chon
    [SerializeField] GameObject selectImage;

    public void SelectLanguage(bool isSelect)
    {
        bg.SetActive(isSelect);
        selectImage.SetActive(isSelect);
    }

}
