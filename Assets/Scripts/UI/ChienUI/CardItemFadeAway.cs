using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardItemFadeAway : MonoBehaviour
{
    [SerializeField] private Localize localizeName;
    [SerializeField] private Localize localizeDes;
    [SerializeField] private Image iconImage;

    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;

    private LocalizationParamsManager paramsI2Des;
    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();

        paramsI2Des = GetComponentInChildren<LocalizationParamsManager>();
    }
    private void OnEnable()
    {
        canvasGroup.alpha = 1.0f;
        Invoke(nameof(FadeAway), 0.5f);
    }

    public void FadeAway()
    {
        canvasGroup.DOFade(0f, 0.5f).OnComplete(() =>
        {
            this.gameObject.SetActive(false);
        });
    }    

    public void SetData(ICardData cardData)
    {

        localizeDes.SetTerm(cardData.GetNameCodeI2() +"_DES");
        localizeName.SetTerm(cardData.GetNameCodeI2() +"_NAME");
        iconImage.sprite = cardData.GetImageSprite();

        if (paramsI2Des == null) Debug.LogError("paramsI2Des = null");

        foreach (AbilitiParams abilitiParam in cardData.GetAbilityParam())
        {
            paramsI2Des.SetParameterValue(abilitiParam.key.ToString(), abilitiParam.valueAbilitiParams.ToString());
        }
    }
   

    public void SetPosition(Vector3 pos)
    {
        rectTransform.position = pos;
    }    
}
