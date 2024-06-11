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
        //chapter pack mua bang tien
        //dailyshop mua bang gem free hoac xem ads,mua item bang gem
        //draw event 300 gem mua duoc 1 item,2600 gem mua duoc 10 item
        //normalbox mua bang gem,normalkey,ads.EpicBox mua bang EpicKey,ads(4 ngay 1 lan)
        //gold mua bang gem
        //gems mua bang tien
        [SerializeField] Button purchaseBtn;
        private PackInfos packInfos;

        private void OnEnable()
        {
            
        }
        public void VisualPack(PackInfos packInfos)
        {
            if (packInfos == null) return;
            packName.text = packInfos.packName;
        }    
    }
	
}