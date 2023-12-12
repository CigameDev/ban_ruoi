using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardItemFadeAway : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI skillName;
    [SerializeField] private TextMeshProUGUI description;
    [SerializeField] private Image iconImage;

    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    private Localize localizeName;
    private Localize localizeDes;
    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();

        localizeDes = description.transform.GetComponent<Localize>();
        localizeName = skillName.transform.GetComponent<Localize>();
    }
    private void OnEnable()
    {
        canvasGroup.alpha = 1.0f;
        Invoke(nameof(FadeAway), 1f);
    }

    public void FadeAway()
    {
        canvasGroup.DOFade(0f, 0.5f).OnComplete(() =>
        {
            this.gameObject.SetActive(false);
        });
    }    

    public void SetData(string skillName,string description,Sprite sprite)
    {
        //this.skillName.text = skillName;
        //this.description.text = description;
        localizeDes.SetTerm(description);
        localizeName.SetTerm(skillName);
        iconImage.sprite = sprite;
    }    

    public void SetPosition(Vector3 pos)
    {
        rectTransform.position = pos;
    }    
}
