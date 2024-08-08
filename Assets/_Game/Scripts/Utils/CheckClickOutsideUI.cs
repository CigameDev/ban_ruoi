using ScriptableObjectArchitecture;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SpaceShip.Utils
{

    public class CheckClickOutsideUI : MonoBehaviour
	{
        [SerializeField] private GameObject uiElement;
        [SerializeField] public GameObject targetUIElement;
        [SerializeField] private GameEvent eventForceHide;

        private void Start()
        {
            if(uiElement == null)
            {
                uiElement = gameObject;
            }

            if (targetUIElement == null)
            {
                targetUIElement = gameObject;
            }
        }

        private void OnEnable()
        {
            eventForceHide.AddListener(ForceHide);
        }

        private void OnDisable()
        {
            eventForceHide.RemoveListener(ForceHide);
        }

        private void FixedUpdate()
        {
            if (Input.GetMouseButtonDown(0))
            {
                CheckAndHideObject();
            }
        }

        public void CheckAndHideObject()
        {
            if (!IsPointerOverUIObject())
            {
                uiElement.SetActive(false);
            }
        }

        private bool IsPointerOverUIObject()
        {
            PointerEventData pointerEventData = new PointerEventData(EventSystem.current)
            {
                position = Input.mousePosition
            };

            var raycastResults = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(pointerEventData, raycastResults);

            foreach (var result in raycastResults)
            {
                if (result.gameObject == targetUIElement)
                {
                    return true;
                }
            }
            return false;
        }

        private void ForceHide()
        {
            uiElement.SetActive(false);
        }
    }
	
}