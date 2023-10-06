using System.Collections.Generic;
using UnityEngine;

public class Manager : MonoBehaviour
{
	public static bool isShowVideo;

	public const string url = "https://play.google.com/store/apps/details?id=";

	public bool isEndGame;

	private List<AbilityItem> listAbilities;

	public static Manager Instance
	{
		get;
		private set;
	}

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		Input.multiTouchEnabled = false;
		AudioListener.volume = PlayerPrefs.GetFloat("Audio");
		var abilities = Resources.Load<ListAbilities>("ListAbilities");
		if(abilities != null)
        {
			listAbilities = abilities.listAbilities;
        }
	}
}
