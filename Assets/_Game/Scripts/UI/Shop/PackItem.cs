using Facebook.Unity;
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
        [SerializeField]protected bool isMultiRequirement;
        [SerializeField] protected RequirementObject requi_1, requi_2;
        public IRequirement requirement;
        private Pack pack;
        private IReward reward;

        private void Start()
        {

        }

        private void OnDestroy()
        {
           
        }
        public void SetPack(Pack pack)
        {
            if(pack == null) return;
            packName.text = pack.packName;
            this.pack = pack;
            this.reward = pack.rewards;
            requirement = this.pack.requirement;

            SetRequirement();
        }    

        private void SetRequirement()
        {
            if (!isMultiRequirement)
            {
                if (requi_2)
                {
                    requi_2.gameObject.SetActive(false);
                }
                requi_1.SetRequirement(requirement);
            }
            else
            {
                if (requi_2)
                {
                    requi_2.gameObject.SetActive(true);
                }
                List<IRequirement> listRq = new List<IRequirement>();
                if(requirement is RequirementOptions option)
                {
                    listRq = option.GetAllRequirements();
                    if(listRq.Count >= 2)
                    {
                        requi_1.SetRequirement(listRq[0]);
                        requi_2.SetRequirement(listRq[1]);
                    }
                    else
                    {
                        Debug.Log("Setup bi sai ,can 2 phan tu requirement");
                    }
                }
                else if(requirement is AlterRequirement alter)
                {
                    requi_1.SetRequirement(alter.mainRequirement);
                    requi_2.SetRequirement(alter.alterRequirement);
                }
                else
                {
                    Debug.LogError("Requirement phai la dang Requirement option hoac alter Requirement");
                }
            }
        }
    }
	
}