using System;
using EazyEngine.UI;
using ScriptableObjectArchitecture;
using System.Collections;
using System.Collections.Generic;
using MoreMountains.Tools;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class ShopBox : BaseBox<ShopGroup,ShopGroupData>
	{
        [SerializeField] ShopDataVariable shopDataVariable;

        private void OnEnable()
        {
            SetData(shopDataVariable.Value.shopDatas);
            if(scrollView != null )
            {
                scrollView.verticalNormalizedPosition = 1f;
            }    
        }
        public void SetData(List<ShopGroupData> datas)
        {
            DataSource = datas;
        }

        public void ClaimReward(object item)
        {
            var i = (ShopGroup)item;
            var index = i.Index;
        }
        
        
        
        public ScrollRect scrollView;
        public RectTransform content;
        public Transform targetElement; // The element you want to scroll to.
        public float scrollSpeed = 1.0f;
        public float offset = 0.5f;

        [Button]
        public void ScrollTo(float animTime = 0.3f)
        {
            if (targetElement == null)
            {
                Debug.LogError("Target element not assigned!");
                return;
            }

            var origin = content.anchoredPosition;
            content.anchoredPosition = (Vector3.down * scrollView.viewport.rect.height / 2f) + (
                scrollView.transform.InverseTransformPoint(
                    content.position)
                - scrollView.transform.InverseTransformPoint(targetElement
                    .position)).MMSetX(0.5f);
            scrollView.verticalNormalizedPosition = Mathf.Clamp01(scrollView.verticalNormalizedPosition);
            var target = Mathf.Clamp01(scrollView.verticalNormalizedPosition);
            Debug.Log($"{content.anchoredPosition}");
            if (animTime > 0)
            {
                content.anchoredPosition = origin;
                AnimScrollToPos(target, animTime);
            }
            else
            {
                scrollView.verticalNormalizedPosition = target;
            }
            // Calculate the target normalized position
            // float normalizedPosition = (targetElement.position.y - content.position.y) /
            //                            (content.rect.height - scrollView.viewport.rect.height);
            //
            // Debug.Log(
            //     $"Scroll {targetElement.position.y}/{content.position.y}/{content.rect.height}/{scrollView.viewport.rect.height}/{normalizedPosition}");
            // // Clamp the normalized position to be within [0, 1]
            // normalizedPosition = Mathf.Clamp01(normalizedPosition);
            // Debug.Log($"{normalizedPosition}");
            //
            // // Set the Scroll View's vertical normalized position
            // scrollView.verticalNormalizedPosition = normalizedPosition;
        }

        private bool scrolling;

        [Button]
        public void AnimScrollToPos(float target, float duration)
        {
            if (scrolling) return;
            target = Math.Min(Math.Max(0, target), 1);
            var scroll = GetComponentInChildren<ScrollRect>();
            scroll.movementType = ScrollRect.MovementType.Unrestricted;
            scrolling = true;
            var scrollView = scroll;
            float cur = scrollView.verticalNormalizedPosition;

            float distance = target - cur;

            if (duration > 0)
            {
                float step = 0.02f;
                float speed = distance / duration;
                float numberCall = distance / (speed * step);
                // Debug.LogFormat("TestSetViewPort {0}/{1}/{2}/{3}", cur, target, distance, numberCall);

                for (int i = 0; i < numberCall; i++)
                {
                    var localI = i;
                    StartCoroutine(DoDelayAction(step * localI, delegate()
                    {
                        scrollView.verticalNormalizedPosition = (cur + localI * step * speed);
                        // Debug.Log("Set Pos " + scrollView.horizontalNormalizedPosition);
                    }));
                }
            }

            StartCoroutine(DoDelayAction(duration, delegate()
            {
                scroll.movementType = ScrollRect.MovementType.Elastic;
                scroll.verticalNormalizedPosition = target;
                scroll.vertical = true;
                scrolling = false;
            }));

            // GetComponent<ItemUIRefUtil>().GetRefByCode("scrollView").GetComponent<ScrollRect>().horizontalNormalizedPosition = target;
        }

        public void AnimScrollToShopGroupItem(Transform shopGroup)
        {
            //var viewportHeight = scrollView.viewport.rect.height;
            var contentHeight = scrollView.content.rect.height;
            var shopGroupHeight = shopGroup.GetComponent<RectTransform>().rect.height;
            float targetPosition = 1- (contentHeight/2f - shopGroup.localPosition.y + shopGroupHeight/2f) / contentHeight;
            AnimScrollToPos(targetPosition, 0.5f);
        }    

        private IEnumerator DoDelayAction(float animTime, Action action)
        {
            yield return new WaitForSecondsRealtime(animTime);
            action?.Invoke();
        }
    }
}