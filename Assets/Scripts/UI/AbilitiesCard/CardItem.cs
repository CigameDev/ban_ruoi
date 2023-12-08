using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using com.ootii.Messages;
using DG.Tweening;

[RequireComponent(typeof(CanvasGroup))]
public class CardItem : MonoBehaviour
{
    [SerializeField] Image abilityIcon;
    [SerializeField] TMP_Text abilityName;
    [SerializeField] TMP_Text abilityDes;
    [SerializeField] CardItemFadeAway cardItemFadeAway;

    private Button btnSelect;
    private RectTransform rectTransform;

    private IconMoveToPlane iconMoveToPlane;

    private AbilityItem _item;

    private Transform canvasTransform;

    private CardPanel cardPanel;

    private void Awake()
    {
        cardPanel = GetComponentInParent<CardPanel>();
        btnSelect = GetComponent<Button>();
        rectTransform = GetComponent<RectTransform>();

        iconMoveToPlane = UIManager.Instance.iconMoveToPlane;
    }
    private void Start()
    {

        btnSelect.onClick.AddListener(OnSelected);

        canvasTransform = transform.GetComponentInParent<Canvas>().transform;
    }

    public void UpdateUI(AbilityItem item)
    {
        _item = item;
        abilityName.text = item.name;
        abilityDes.text = item.description;

        if(item.imageSprite != null)
        {
            abilityIcon.sprite = item.imageSprite;
        }

    }

    private void OnSelected()
    {
        UIManager.Instance.SetPlayerControll(true);
        Manager.Instance.UpdateSelectedAbilities(_item);

        UIManager.Instance.ShowIconMoveToPlane(true);
        iconMoveToPlane.SetPosition(abilityIcon.gameObject.GetComponent<RectTransform>().position);
        iconMoveToPlane.SetSpriteIcon(_item.imageSprite);

        MessageDispatcher.SendMessage(EventsMessages.HIDE_CARD_PANEL, 0.5f);


        cardItemFadeAway.gameObject.SetActive(true);
        cardItemFadeAway.SetData(_item.name, _item.description, _item.imageSprite);
        cardItemFadeAway.SetPosition(rectTransform.position);

    }
}
