using System.Collections;
using System.Collections.Generic;
using EazyEngine.Core;
using Sirenix.OdinInspector;
using TheraBytes.BetterUi;
using TheraBytes.BetterUi.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.Editor
{
	
	[CreateAssetMenu(menuName = "EazyEngine/EditorTools", fileName = "EditorTools")]
	public class EditorTools : GlobalConfig<EditorTools>
	{
		public List<GameObject> results;

		public List<string> searchFolders;
		
		[Button]
		public void FindAllButtonGameObject()
		{
			results = new List<GameObject>();
			foreach (var folderPath in searchFolders)
			{
				string[] allAssetPaths = AssetDatabase.GetAllAssetPaths();
				foreach (var path in allAssetPaths)
				{
					if (path.StartsWith(folderPath) && path.EndsWith(".prefab"))
					{
						// Debug.Log(path);
						GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

						foreach (var btn in prefab.GetComponentsInChildren<Button>())
						{
							if (btn is not BetterButton)
							{
								if (!results.Contains(btn.gameObject))
								{
									results.Add(btn.gameObject);
								}
							}	
						}
					}
				}
			}
		}
		
		[Button]
		public void FindAllBulletDamageOverTime()
		{
			results = new List<GameObject>();
			foreach (var folderPath in searchFolders)
			{
				string[] allAssetPaths = AssetDatabase.GetAllAssetPaths();
				foreach (var path in allAssetPaths)
				{
					if (path.StartsWith(folderPath) && path.EndsWith(".prefab"))
					{
						// Debug.Log(path);
						GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

						foreach (var btn in prefab.GetComponentsInChildren<UbhBullet>())
						{
							if (btn.isDamageOverTime && btn.colliderDamage==null)
							{
								if (!results.Contains(btn.gameObject))
								{
									results.Add(btn.gameObject);
								}
							}	
						}
					}
				}
			}
		}
		
		static bool IsNestedPrefab(GameObject go)
		{
			// Return false if gameobject is not part of a prefab
			if (!PrefabUtility.IsPartOfAnyPrefab(go))
			{
				return false;
			}

			// Loop upward through the object's parents.
			// If we find a prefab asset before we find a prefab instance, then the initial object is part of a nested prefab.
			while (go != null)
			{
				if (PrefabUtility.GetPrefabInstanceStatus(go) != PrefabInstanceStatus.NotAPrefab)
				{
					return false; // We've found an instance in the scene before finding an asset, so the initial object is not nested
				}
				else if (PrefabUtility.GetPrefabAssetType(go) != PrefabAssetType.NotAPrefab)
				{
					return true; // We've found an asset before finding an instance, so the initial object is nested
				}

				go = go.transform.parent?.gameObject; // Go up to the parent
			}

			return false; // Shouldn't get here
		}

		public GameObject target;
		[Button]
		public void TestChangeBetterButton()
		{
			var allBtn = target.GetComponentsInChildren<Button>();
			for (int i = allBtn.Length - 1; i >= 0; i--)
			{
				var btn = allBtn[i];
				if (btn is not BetterButton)
				{
					Betterizer.MakeBetter<Button, BetterButton>(btn);
				}
			}
		}
	}
	
}