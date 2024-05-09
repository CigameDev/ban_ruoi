using System.Collections;
using System.Collections.Generic;
using System.IO;
using SpaceShip.Core;
using SpaceShip.SDK;
using UnityEditor;
using UnityEngine;

public class SDKMenu : Editor
{
    [MenuItem("Archer Game Studio/Ads Config")]
    public static void Settings()
    {
        Selection.activeObject = GameDatabase.instance.sdkSettings;
    }
}