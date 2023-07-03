using UnityEngine;
using UnityEngine.UI;

public class UbhTitle : UbhMonoBehaviour
{
	private const string TITLE_PC = "Press X";

	private const string TITLE_MOBILE = "Tap To Start";

	[SerializeField]
	private Text _StartGUIText;

	private void Start()
	{
		_StartGUIText.text = ((!UbhUtil.IsMobilePlatform()) ? "Press X" : "Tap To Start");
	}
}
