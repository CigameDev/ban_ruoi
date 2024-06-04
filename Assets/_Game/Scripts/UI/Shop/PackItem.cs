using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class PackItem : MonoBehaviour
	{
		[SerializeField] List<Image> icons;
		[SerializeField] List<TextMeshProUGUI> valueTexts;
		[SerializeField] TextMeshProUGUI priceText;
	}
	
}