using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class UnlockPopup_Talent : PopupBase
	{
		[SerializeField] Button learnButton;
        private TalentTreeItem talentTreeItem;

        protected override void Awake()
        {
            base.Awake();
            talentTreeItem = GetComponentInParent<TalentTreeItem>();

        }
        private void Start()
        {
            learnButton.onClick.AddListener(OnClickLearnButton);
        }

        private void OnClickLearnButton()
        {
            talentTreeItem.ClickLearnButton();
            Debug.Log("Click Learn Button");
        }

        private void OnDestroy()
        {
            learnButton.onClick.RemoveListener(OnClickLearnButton);
        }
    }
	
}