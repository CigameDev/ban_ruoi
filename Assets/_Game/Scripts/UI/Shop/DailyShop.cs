using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace SpaceShip.UI
{
	
	public class DailyShop : ShopGroup
	{
        [SerializeField] TextMeshProUGUI coolDownTime;

        private Coroutine coroutineCoolDown;
        private void OnEnable()
        {
            //Check Reset DailyShop
        }
        private void OnDisable()
        {
            if(coroutineCoolDown != null)
            {
                StopCoroutine(coroutineCoolDown);
                coroutineCoolDown = null;
            }
        }
        private IEnumerator IECoolDown()
        {
            yield return new WaitForSeconds(1f);
        }    

        private void ResetDailyShop()
        {

        }    
    }

    public class DailyShopData : ShopGroupData
    {

    }
	
}