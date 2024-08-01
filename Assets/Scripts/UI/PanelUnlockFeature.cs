using System;
using DG.Tweening;
using Doozy.Runtime.Common.Attributes;
using EazyEngine.UI;
using I2.Loc;
using MoreMountains.Tools;
using Sirenix.OdinInspector;
using SpaceShip.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PanelUnlockFeature : MonoBehaviour, MMEventListener<DoUnlockFeature>
{
    public UIElement container;

    public TMP_Text nameLabel;

    public Image iconFeature;
    private string _templateDisplay;
    private string _unlockFeatureId;
    public Transform lockIcon;
    private Transform _targetFly;
    public RectTransform fxUnlockExplosion;

    private void Awake()
    {
        nameLabel.GetComponent<Localize>().OnLocalize(true);
        _templateDisplay = nameLabel.text;
        nameLabel.GetComponent<Localize>().enabled = false;
    }

    private void OnEnable()
    {
        MMEventManager.AddListener(this);
    }

    private void OnDisable()
    {
        MMEventManager.RemoveListener(this);
    }

    public UnityEvent onAnimFlyDone;
    public float animFlyDurationPhase2 = 0.7f;
    public float animFlyDurationTotal = 1f;
    
    [Button]
    public void AnimFlyToTarget()
    {
        if (_targetFly != null)
        {
            fxUnlockExplosion.gameObject.SetActive(false);
            var targetPoint = WorldToCanvasPosition(_targetFly.position, GetComponent<RectTransform>());
            var targetSize = _targetFly.GetComponent<RectTransform>().rect;
            var targetPoint2 = new Vector2(targetPoint.x, targetPoint.y-targetSize.height/2f);
            var currentPoint = WorldToCanvasPosition(iconFeature.transform.position, GetComponent<RectTransform>());
            var backPoint = (currentPoint - targetPoint2).normalized * 300f;
            var rectTransform = iconFeature.GetComponent<RectTransform>();
            var sequence = DOTween.Sequence();
            float timePhase1 = animFlyDurationTotal - animFlyDurationPhase2;
            var currentSize = rectTransform.rect;
            var ratio = Mathf.Max(targetSize.width,targetSize.height) / Mathf.Max(currentSize.width,currentSize.height);
             sequence.AppendCallback(() =>
             {
                 rectTransform.DOScale(Vector3.one * 1.1f, timePhase1);
             });
            sequence.AppendCallback(() =>
            {
                rectTransform.DOAnchorPos(backPoint, timePhase1).SetEase(Ease.OutCubic);
            });
            
            sequence.AppendInterval(timePhase1);
            sequence.AppendCallback(() =>
            {
                rectTransform.DOScale(Vector3.one * 0.5f, animFlyDurationPhase2);
                iconFeature.DOFade(0f, animFlyDurationPhase2);
            });
            // Debug.DrawLine(iconFeature.transform.position,targetFly.transform.position,Color.red,1f);
            sequence.AppendCallback(() =>
            {
                rectTransform.DOAnchorPos(targetPoint2, animFlyDurationPhase2).SetEase(Ease.OutQuart).OnComplete(() =>
                {
                    fxUnlockExplosion.anchoredPosition = targetPoint;
                    fxUnlockExplosion.gameObject.SetActive(true);
                    iconFeature.DOFade(1f, 0f);
                    rectTransform.localScale=Vector3.one;
                    rectTransform.anchoredPosition = Vector2.zero;
                    onAnimFlyDone?.Invoke();
                });
            });
            /*Tween.UIAnchoredPosition(iconFeature.GetComponent<RectTransform>(),backPoint,0.3f).SetEase(EaseType.EaseOutBack).OnComplete(() =>
            {
                Tween.UIAnchoredPosition(iconFeature.GetComponent<RectTransform>(), targetPoint, animFlyDuration).SetEase(EaseType.EaseOutBack)
                    .OnComplete(() =>
                    {
                        onAnimFlyDone?.Invoke();
                    });
            });*/
        }
        else
        {
            onAnimFlyDone?.Invoke();
        }
    }
    
    protected Vector2 WorldToCanvasPosition(Vector3 worldPosition, RectTransform transformRoot)
    {
        Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(null, worldPosition);

        Vector2 localPosition;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(transformRoot, screenPosition, null,
            out localPosition);
        return localPosition;
    }

    public DoUnlockFeature testInfo;

    [Button]
    private void TestUnlock()
    {
        OnMMEvent(testInfo);
    }

    public void OnPanelClosed()
    {
        MMEventManager.TriggerEvent(new PanelUnlockFeatureCloseEvent()
        {
            idFeature = _unlockFeatureId
        });
    }

    public void OnMMEvent(DoUnlockFeature eventType)
    {
        if (eventType.usePanelUnlock)
        {
            _unlockFeatureId = eventType.idFeature;
            nameLabel.text = string.Format(_templateDisplay, eventType.featureName);
            iconFeature.sprite = eventType.featureIcon;
            _targetFly = eventType.targetFly;
            container.show();
        }
    }

    [Button]
    public void ShakeLock(float frequency = 10f)
    {
        PrimeTween.Tween.ShakeLocalRotation(lockIcon,
            strength: new Vector3(0, 0, 30),
            frequency: 10,
            duration: 1);
    }

    [Serializable]
    public struct PanelUnlockFeatureCloseEvent
    {
        public string idFeature;
    }
}