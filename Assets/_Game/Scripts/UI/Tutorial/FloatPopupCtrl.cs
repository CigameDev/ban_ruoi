using System;
using System.Collections;
using System.Collections.Generic;
using EazyEngine.UI;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using TMPro;
using UnityEngine;

namespace SpaceShip.UI
{
    public class FloatPopupCtrl : MonoBehaviour
    {
        public RectTransform mainPopup;
        public TMP_Text text;
        public UIElement popupElement;
        public Vector2 offsetDefault;
        private Vector2 _targetPos;
        private Transform _targetToPoint;
        private Vector2 _offset;
        private Coroutine _keepDialogAtTarget;


        private void OnDisable()
        {
            StopCoroutineKeepTarget();
        }

        [Button]
        private void TryShowWithOffset(Vector2 offset)
        {
            _offset = offset;
            popupElement.show();
        }
        
        public void ShowData(string content, Transform position, Vector2 offset)
        {
            text.text = string.Format(GameConst.I2_TUTORIAL,content).ToStringI2();
            _targetToPoint = position;
            _targetPos = WorldToCanvasPosition(position.position, mainPopup.parent.GetComponent<RectTransform>());
            mainPopup.anchoredPosition = _targetPos + offset;
            _offset = offset;
            
            StopCoroutineKeepTarget();

            _keepDialogAtTarget = StartCoroutine(KeepDialogAtTarget());
            popupElement.close(true);
            popupElement.show();
        }
        private IEnumerator KeepDialogAtTarget()
        {
            do
            {
                mainPopup.anchoredPosition =  WorldToCanvasPosition(_targetToPoint.position, mainPopup.parent.GetComponent<RectTransform>()) + _offset;
                yield return new WaitForSeconds(0.05f);
            } while (_targetToPoint != null);
        }
        
        [Button]
        public void ShowData(string content, Transform position)
        {
            ShowData(content,position,offsetDefault);
        }

        [Button]
        public void Hide()
        {
            StopCoroutineKeepTarget();
            popupElement.close();
        }

        private void StopCoroutineKeepTarget()
        {
            if (_keepDialogAtTarget != null)
            {
                StopCoroutine(_keepDialogAtTarget);
                _keepDialogAtTarget = null;
            }
        }

        private void ShowPopupDetails(RectTransform rectTransTarget)
        {
            mainPopup.gameObject.SetActive(true);
            Debug.DrawLine(Vector3.zero, rectTransTarget.transform.position, Color.green, 10f);
            var anchoredPosition =
                WorldToCanvasPosition(rectTransTarget.transform.position,
                    mainPopup.parent.GetComponent<RectTransform>());
            mainPopup.localPosition = anchoredPosition;

            Vector2 panelSize = mainPopup.GetComponent<RectTransform>().sizeDelta;
            var panelRect = mainPopup.GetComponent<RectTransform>();

            var startPos = mainPopup.GetComponent<RectTransform>().anchoredPosition;
            // var distance = rectTransTarget.sizeDelta.x / 2f + 10f; //+ panelSize.x / 2f;
            var distance = rectTransTarget.sizeDelta.x / 2f; //+ panelSize.x / 2f;
            var parentRectTransform = mainPopup.parent.GetComponent<RectTransform>();

            // float stepCheck = 90f;
            float degree = 0f;

            var tryPos = (Vector3)startPos + Quaternion.Euler(0, 0, degree) * (Vector2.up * distance);
            // tryPos += (Vector3)offset;
            mainPopup.anchoredPosition = tryPos;

            /*do
            {
                /*if (
                        !(
                            (degree >= 60 && degree <= 120)
                            ||
                            (degree >= -120 && degree <= -60)
                        )
                    )
                    // if (degree >= 120 && degree <= 240)
                {
                    //avoid bottom for show link
                    degree += stepCheck;
                    continue;
                }
                #1#

                var tryPos = (Vector3)startPos + Quaternion.Euler(0, 0, degree) * (Vector2.up * distance);
                tryPos += (Vector3)offsetPos;
                // popupDetails.anchoredPosition = tryPos;
                // Debug.DrawLine(rectTransTarget.transform.position, popupDetails.transform.position, Color.red, 10f);

                // if (degree >= 0 && degree > 90)
                // {
                //     popupDetails.pivot = new Vector2(0.5f, 0f);
                // }
                // else if (degree >= 90 && degree < 180)
                // {
                //     popupDetails.pivot = new Vector2(1f, 0.5f);
                // }
                // else if (degree >= 90 && degree < 180)
                // {
                //     // popupDetails.pivot = new Vector2(0.5f, 1f);
                // }
                // else if (degree >= 90 && degree < 180)
                // {
                //     popupDetails.pivot = new Vector2(0.5f, 0f);
                // }

                // if (tryPos.x > startPos.x)
                // {
                //     popupDetails.pivot = new Vector2(0, 0.5f);
                // }
                // else
                // {
                //     popupDetails.pivot = new Vector2(1f, 0.5f);
                // }

                Debug.Log("Degree" + degree);

                if (IsInsideBoundary(panelRect, tryPos, parentRectTransform))
                {
                    popupDetails.anchoredPosition = tryPos;

                    Debug.Log("Found pos");
                    break;
                }

                degree += stepCheck;
            } while (degree <= 360);*/


            //
            //
            // Vector3 parentMin = parentRectTransform.rect.min;
            // Vector3 parentMax = parentRectTransform.rect.max;
            //
            // var panelPosition = popupDetails.GetComponent<RectTransform>().anchoredPosition;
            //
            // Vector3 clampedPanelPosition = new Vector3(
            //     Mathf.Clamp(panelPosition.x, parentMin.x, parentMax.x - panelSize.x),
            //     Mathf.Clamp(panelPosition.y, parentMin.y, parentMax.y - panelSize.y)
            // );
            //
            // // Loop through other panels and check for overlaps
            // foreach (RectTransform otherPanel in otherPanels)
            // {
            //     if (RectTransformUtility.RectangleContainsScreenPoint(otherPanel, panelPosition, null))
            //     {
            //         // Adjust panel position to avoid overlap with otherPanel
            //         float xOffset = otherPanel.sizeDelta.x + panelPadding;
            //         panelPosition.x = Mathf.Max(panelPosition.x, otherPanel.anchoredPosition3D.x + xOffset);
            //     }
            // }
            //
            // popupDetails.anchoredPosition = clampedPanelPosition;
        }


        private bool IsInsideBoundary(RectTransform display, Vector2 tryPos, RectTransform boundary)
        {
            // var rect = boundary.rect;
            // Vector3 parentMin = rect.min;
            // Vector3 parentMax = rect.max;
            //
            // Vector2 panelSize = display.sizeDelta;
            // return (parentMin.x + panelSize.x / 2f) <= tryPos.x
            //        &&
            //        (parentMax.x - panelSize.x / 2f) >= tryPos.x
            //        &&
            //        (parentMin.y + panelSize.y / 2f) <= tryPos.y
            //        &&
            //        (parentMax.y - panelSize.y / 2f) >= tryPos.y;

            Vector3 parentMin = boundary.rect.min;
            Vector3 parentMax = boundary.rect.max;

            Vector2 displaySize = display.sizeDelta;
            Vector2 pivotOffset = new Vector2((0.5f - display.pivot.x) * displaySize.x,
                (0.5f - display.pivot.y) * displaySize.y);

            Vector2 adjustedMin = (Vector2)parentMin + pivotOffset;
            Vector2 adjustedMax = (Vector2)parentMax - displaySize + display.sizeDelta - pivotOffset;

            return (adjustedMin.x <= tryPos.x && tryPos.x <= adjustedMax.x) &&
                   (adjustedMin.y <= tryPos.y && tryPos.y <= adjustedMax.y);
        }

        protected Vector2 WorldToCanvasPosition(Vector3 worldPosition, RectTransform transformRoot)
        {
            Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(null, worldPosition);

            Vector2 localPosition;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(transformRoot, screenPosition, null,
                out localPosition);
            return localPosition;
        }
    }

    public enum FloatPopupDirection
    {
        Top,Bottom,Left,Right
    }
}