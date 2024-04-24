using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NotiItem : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textMesh;
    private RectTransform rect;
    private CanvasGroup canvasGroup;
    private Tweener tweener;

    [HideInInspector] public NotiPanel notiPanel;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
    }
    private void OnEnable()
    {
        Invoke(nameof(FadeOut), GameConst.TIME_DELAY_NOTI);
    }
    public void SetText(string text)
    {
        textMesh.text = text;
    }    

    public void MoveUp(float anchorY)
    {
        if(tweener != null)
        {
            tweener.Complete();
            tweener = null;
        }
        tweener = rect.DOAnchorPosY(anchorY, 0.5f);
    }
    private void FadeOut()
    {
        canvasGroup.DOFade(0, 0.5f).OnComplete(() =>
        {
            this.gameObject.SetActive(false );
            rect.anchoredPosition = Vector2.zero;
            canvasGroup.alpha = 1.0f;
            notiPanel.RemoveNoti(this);
        });
    }

}
