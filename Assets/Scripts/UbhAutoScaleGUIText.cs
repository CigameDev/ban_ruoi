using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class UbhAutoScaleGUIText : MonoBehaviour
{
	private Text _GuiText;

	private float _OrgFontSize;

	private void Awake()
	{
		_GuiText = GetComponent<Text>();
		_OrgFontSize = _GuiText.fontSize;
	}

	private void Update()
	{
		float num = (float)Screen.width / 600f;
		float num2 = (float)Screen.height / 450f;
		float num3 = (Screen.height >= Screen.width) ? num : num2;
		_GuiText.fontSize = (int)(_OrgFontSize * num3);
	}
}
