using System.Linq;
using UnityEditor;
using UnityEngine;
using SpaceShip.Core;
using TheraBytes.BetterUi;
using TheraBytes.BetterUi.Editor;

public class ReplaceComponent : MonoBehaviour
{
    [MenuItem("Assets/Replace UbhShotCtrl On Child")]
    public static void ReplaceUbhShotCtrlOnChild()
    {
        foreach (var obj in Selection.objects)
        {
            if (!(obj is GameObject))
            {
                continue;
            }

            string path = AssetDatabase.GetAssetPath(obj);
            GameObject root = PrefabUtility.LoadPrefabContents(path);

            // Getting all the components in children
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                PrefabInstanceStatus status = PrefabUtility.GetPrefabInstanceStatus(t);

                var comp = t.GetComponent<UbhShotCtrl>();
                // Check if the game object is part of the prefab variant and not the base prefab
                if (status != PrefabInstanceStatus.Connected &&comp!=null && comp.GetType() == typeof(UbhShotCtrl))
                {
                    var newComponent = Betterizer.MakeBetter<UbhShotCtrl, AbilityShotCtrl>(comp);
                    if(newComponent==null) continue;
                    // UbhShotCtrl oldComponent = t.GetComponent<UbhShotCtrl>();
                    // AbilityShotCtrl newComponent = t.gameObject.AddComponent<AbilityShotCtrl>();

                    // Copy your fields...
                    // For example "_StartOnAwake" field,
                    newComponent._StartOnAwake = false;

                    // statSpeedDepend field
                    newComponent.statSpeedDepend = StatType.atkSpeedSkill;

                    // DestroyImmediate(oldComponent, true);
                }
            }

            // Save changes to the prefab asset with connection
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }
    }
}