using System;
using UnityEngine;

[Serializable]
public class GameConfig : ScriptableObject
{
	public bool isConfig;

	public string PackageName;

	public string ProductName;

	public string Name;

	public static string pathRate = "https://play.google.com/store/apps/details?id=";

	public static string pathMore = "https://play.google.com/store/apps/details?id=";

	public string ID_BANNER;

	public string ID_FULL;

	public string ID_UNITY_ADS;

	public string ID_REWARD;

	public string ID_FACEBOOK;

	public string NAME_FACEBOOK;

	public string ID_GA;

	public string LOG_GA => Application.identifier + " " + Application.version;

	public string UrlMore => pathMore + PackageName.Trim();

	public string UrlRate => pathRate + PackageName.Trim();

	public DatabaseEnum databaseType;
}

public enum DatabaseEnum
{
	json,
	pantry
}