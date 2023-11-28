using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using com.ootii.Messages;
using DG.Tweening;

public class CardItem : MonoBehaviour
{
    [SerializeField] Image abilityIcon;
    [SerializeField] TMP_Text abilityName;
    [SerializeField] TMP_Text abilityDes;
    [SerializeField] Button btnSelect;

    [SerializeField] TextMeshProUGUI detailAbilityName;
    [SerializeField] TextMeshProUGUI detailAbilityDescription;

    private Image imageIcon;

    private GameObject iconMoveToPlane;

    private AbilityItem _item;

    private Transform canvasTransform;

    private CardPanel cardPanel;

    private void Awake()
    {
        cardPanel = GetComponentInParent<CardPanel>();
    }
    private void Start()
    {
        imageIcon = this.transform.GetChild(0).GetComponentInChildren<Image>();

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
            imageIcon.sprite = item.imageSprite;
        }

        detailAbilityName.text = item.name;
        detailAbilityDescription.text = item.description;
    }

    private void OnSelected()
    {
        UIManager.Instance.SetPlayerControll(true);
        Manager.Instance.UpdateSelectedAbilities(_item);

        iconMoveToPlane = Instantiate(imageIcon.gameObject, imageIcon.transform);
        iconMoveToPlane.transform.parent = canvasTransform;
        cardPanel.HideCardPanel();
        
        Invoke(nameof(IconMoveToPlane), 1f);
    }
    
    private void IconMoveToPlane()
    {
        var rect = iconMoveToPlane.transform.GetComponent<RectTransform>();
        rect.DOMove(UIManager.Instance.player.GetPlanePosition(), 0.5f).OnComplete(OnCompleteMoveIcon);
        rect.DOScale(0.3f, 0.5f);
    }    
    private void OnCompleteMoveIcon()
    {
        if (iconMoveToPlane != null)
        {
            Destroy(iconMoveToPlane);
        }
        MessageDispatcher.SendMessage(EventsMessages.PLAY_WAVE_START, 1f);

        //VfxManager.instance.PlayGetAbilityVfx(UIManager.Instance.player.GetPlanePosition());
        VfxManager.instance.SpawnAbilityVfx(UIManager.Instance.player.GetPlanePosition());

        UIManager.Instance.ShakeScreen(0.02f, 0.5f);
    }
}
