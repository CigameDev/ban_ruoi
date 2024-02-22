using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using com.ootii.Messages;
using DG.Tweening;
using Game02ToolEditor;
using I2.Loc;
using SpaceShip.SO_Data;


namespace SpaceShip.UI
{
    public class CardSelectEvo : ViewBase
    {
        [SerializeField] List<CardItem> cardItems;

        [SerializeField] Button btnReRoll;

        [SerializeField] Button btnShowListAbilities;

        [SerializeField] AbilitiesPanel _abilitiesPanel;

        [SerializeField] Transform abilitiesWrapper;

        [SerializeField] GameObject abilityPrefab;

        [SerializeField] Button toolTipBg;

        [SerializeField] Button listBg;

        [SerializeField] Button closeButton;

        [SerializeField] TextMeshProUGUI levelText;

        [SerializeField] Localize localizeNameToolTip;

        [SerializeField] Localize localizeDesToolTip;

        [SerializeField] LocalizationParamsManager paramsI2DesToolTip;

        private List<ICardData> threeAbilities = new();

        private List<SelectedAbilityItem> listSelectedAbilities = new();


        private void OnEnable()
        {
            //MessageDispatcher.AddListener(EventsMessages.CHECK_SELECTED_ITEM_INFO, OnCheckSelectedItem);
            //MessageDispatcher.AddListener(EventsMessages.HIDE_CARD_PANEL, OnHideCardPanel);
            //levelText.text = "Lv." + Manager.Instance.UpgradeLevel;

            SetLevelText();
        }

        private void Start()
        {
            MessageDispatcher.AddListener(EventsMessages.CHECK_SELECTED_ITEM_INFO, OnCheckSelectedItem);
            MessageDispatcher.AddListener(EventsMessages.HIDE_CARD_PANEL, OnHideCardPanel);

            btnReRoll.gameObject.SetActive(false);
            btnShowListAbilities.onClick.AddListener(OnShowListAbilities);
            toolTipBg.onClick.AddListener(OnToolTipClick);
            listBg.onClick.AddListener(OnToolTipClick);
            closeButton.onClick.AddListener(OnClickCloseButton);
        }


        private void OnDisable()
        {
            //MessageDispatcher.RemoveListener(EventsMessages.CHECK_SELECTED_ITEM_INFO, OnCheckSelectedItem);
            //MessageDispatcher.RemoveListener(EventsMessages.HIDE_CARD_PANEL, OnHideCardPanel);
        }

        private void OnDestroy()
        {
            MessageDispatcher.RemoveListener(EventsMessages.CHECK_SELECTED_ITEM_INFO, OnCheckSelectedItem);
            MessageDispatcher.RemoveListener(EventsMessages.HIDE_CARD_PANEL, OnHideCardPanel);

            btnShowListAbilities.onClick.RemoveListener(OnShowListAbilities);
            toolTipBg.onClick.RemoveListener(OnToolTipClick);
            listBg.onClick.RemoveListener(OnToolTipClick);
            closeButton.onClick.RemoveListener(OnClickCloseButton);
        }

        private SelectCardNeedEvo _selectCardNeedEvo;
        public void SetData(SelectCardNeedEvo abilityUpgrades)
        {
            _selectCardNeedEvo =  abilityUpgrades;
        }
        public void Show()
        {
            //gameObject.SetActive(true);
            //Open();
            ShowPopup();
            // Manager.Instance.ReRoll();
            StartCoroutine(GetAbilities());
        }

        private void SetLevelText()
        {
            levelText.text = $"Lv.{Manager.Instance.UpgradeLevel}";
        }
        public override void OnStartShow()
        {
            //base.OnStartShow();
            //SetLevelText();
        }
        private IEnumerator GetAbilities()
        {
            yield return new WaitForEndOfFrame();
            threeAbilities = _selectCardNeedEvo.upgrades.Cast<ICardData>().ToList();
            UpdateUI();
        }

        public void Hide()
        {
            Manager.Instance.ClearAbilitiesList();
            gameObject.SetActive(false);
        }

        public void UpdateUI()
        {
            for (var i = 0; i < cardItems.Count; i++)
            {
                cardItems[i].upgradeAbility = (AbilityItem)_selectCardNeedEvo.selectCard;
                cardItems[i].upgradeIndex = i;
                cardItems[i].UpdateUI(threeAbilities[i]);
            }
        }

        public void OnReRoll()
        {
            Manager.Instance.ReRoll();
            StartCoroutine(GetAbilities());
        }

        public void OnShowListAbilities()
        {
            var selectedAbilities = Manager.Instance.GetSelectedAbilities();
            _abilitiesPanel.Open();
            for (var i = 0; i < selectedAbilities.Count; i++)
            {
                if (i >= listSelectedAbilities.Count)
                {
                    var itemObj = Instantiate(abilityPrefab, abilitiesWrapper);
                    itemObj.SetActive(true);
                    if (itemObj.TryGetComponent(out SelectedAbilityItem item))
                    {
                        item.UpdateUI(selectedAbilities[i]);
                        listSelectedAbilities.Add(item);
                    }
                }
            }
        }

        private void OnCheckSelectedItem(IMessage msg)
        {
            AbilityItem ability = (AbilityItem)msg.Data;
            //toolTipBg.gameObject.SetActive(true);
            toolTipBg.transform.parent.gameObject.SetActive(true);

            if (localizeNameToolTip == null) Debug.LogError("localizeNameToolTip = null");
            localizeNameToolTip.SetTerm(ability.nameCodeI2 + "_NAME");

            if (localizeDesToolTip == null) Debug.LogError("localizeDesToolTip = null");
            localizeDesToolTip.SetTerm(ability.nameCodeI2 + "_DES");

            if (paramsI2DesToolTip == null) Debug.LogError("paramsI2DesToolTip = null");
            foreach (AbilitiParams abilitiParam in ability.abilitiParams)
            {
                paramsI2DesToolTip.SetParameterValue(abilitiParam.key.ToString(),
                    abilitiParam.valueAbilitiParams.ToString());
            }
        }

        private void OnToolTipClick()
        {
            toolTipBg.transform.parent.gameObject.SetActive(false);
        }

        private void OnClickCloseButton()
        {
            toolTipBg.transform.parent.gameObject.SetActive(false);
            _abilitiesPanel.Close();
        }

        private void OnHideCardPanel(IMessage msg)
        {
            //canvasGroup.DOFade(0, 0.5f).OnComplete(() =>
            //{
            //    this.gameObject.SetActive(false);
            //    canvasGroup.alpha = 1f;
            //});
            HidePopup();
        }
    }
}