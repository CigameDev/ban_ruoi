using ScriptableObjectArchitecture;
using SpaceShip.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class PackItem : MonoBehaviour
	{
		[SerializeField]protected List<Image> icons;
		[SerializeField]protected List<TextMeshProUGUI> valueTexts;
		[SerializeField]protected TextMeshProUGUI priceText;
        [SerializeField]protected TextMeshProUGUI packName;
        [SerializeField] Button purchaseBtn;
        [SerializeField] Button purchaseBtn2;
        [SerializeField] bool isMultiRequirement;
        private IRequirement requirement;
        private IRequirement requirement2;
        private Pack pack;
        private IReward reward;

        private void Awake()
        {
            
        }
        private void Start()
        {

            if(!isMultiRequirement)
            {
                
            }    
            else
            {
                
            }
            if(requirement is AlterRequirement alter)
            {

            }   
            else if(requirement is RequirementOptions requirementOptions)
            {

            }    
            else
            {
                requirement = pack.requirement;
            }    

        }

        private void OnClickPurchaseBtn()
        {
            if(isMultiRequirement)
            {

            }   
            else
            {
                //Debug.Log()
            }    
        }

        private void OnclickPurchaseBtn_2()
        {
            purchaseBtn.onClick.RemoveListener(OnClickPurchaseBtn);
            if (isMultiRequirement)
            {
                purchaseBtn2.onClick.RemoveListener(OnclickPurchaseBtn_2);
            }
        }

        private void OnDestroy()
        {
            if (isMultiRequirement)
            {

            }
            else
            {
                purchaseBtn.onClick.RemoveListener(OnClickPurchaseBtn);
            }
        }
        public void VisualPack(Pack pack)
        {
            if(pack == null) return;
            packName.text = pack.packName;
            this.pack = pack;
            this.reward = pack.rewards;
            requirement = this.pack.requirement;
        }    
    }
	
}