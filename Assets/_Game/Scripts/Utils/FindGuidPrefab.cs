#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

namespace SpaceShip.Utils
{
	
	public class FindGuidPrefab : MonoBehaviour
	{
	    public string result;
	    [Button]
	    private void FindGuid()
	    {
	        // Path of the prefab
	        string assetPath = AssetDatabase.GetAssetPath(gameObject);
	        // Get the GUID of the prefab
	        result = AssetDatabase.AssetPathToGUID(assetPath);
	    }
	}
	#endif
	
}