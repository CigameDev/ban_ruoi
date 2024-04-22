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

	    public string guid;

	    [Button]
	    private void FindAssetByGUID()
	    {
		    string assetPath = AssetDatabase.GUIDToAssetPath(guid);
		    if (string.IsNullOrWhiteSpace(assetPath))
		    {
			    Debug.Log($"Not Found Asset with guid {guid}");
		    }
		    else
		    {
			    Debug.Log($"Found Asset {guid} at Path {assetPath}");
			    Object asset = AssetDatabase.LoadAssetAtPath(assetPath, typeof(Object));
		    }
	    }

	    [Button]
	    private void SetStatusRefresh(bool isLock)
	    {
		    if (isLock)
		    {
			    EditorApplication.LockReloadAssemblies();
		    }
		    else
		    {
			    EditorApplication.UnlockReloadAssemblies();
		    }
	    }
	}
	
}
#endif