using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SpaceShip.UI
{

    public class BaseButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private RectTransform rectTransform;
        private bool isHolding = false;
        private Vector3 normalScale = Vector3.one;
        private Vector3 pressedScale = new Vector3(0.9f, 0.9f, 0.9f);
        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
        }
        public void OnPointerDown(PointerEventData eventData)
        {
            isHolding = true;
            rectTransform.DOKill();
            rectTransform.DOScale(pressedScale, 0.1f).SetEase(Ease.OutQuad);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isHolding = false;
            rectTransform.DOScale(normalScale, 0.15f).SetEase(Ease.OutQuad);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (isHolding)
            {
                rectTransform.DOKill();
                rectTransform.DOScale(normalScale, 0.15f).SetEase(Ease.OutQuad);
                isHolding = false;
                Debug.Log("Up");
            }
        }
    }

}