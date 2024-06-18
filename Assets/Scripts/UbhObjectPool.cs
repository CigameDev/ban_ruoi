using System;
using System.Collections.Generic;
using MEC;
using UnityEngine;
using Object = UnityEngine.Object;

public class UbhObjectPool : UbhSingletonMonoBehavior<UbhObjectPool>
{
	private List<int> _PooledKeyList = new List<int>();

	private Dictionary<int, List<GameObject>> _PooledGoDic = new Dictionary<int, List<GameObject>>();

	protected override void Awake()
	{
		_isExists = true;
		base.Awake();
	}

	public GameObject GetGameObject(GameObject prefab, Vector3 position, Quaternion rotation, bool forceInstantiate = false)
	{
		if (prefab == null)
		{
			return null;
		}
		int instanceID = prefab.GetInstanceID();
		if (!_PooledKeyList.Contains(instanceID) && !_PooledGoDic.ContainsKey(instanceID))
		{
			_PooledKeyList.Add(instanceID);
			_PooledGoDic.Add(instanceID, new List<GameObject>());
		}
		List<GameObject> list = _PooledGoDic[instanceID];
		GameObject gameObject = null;
		if (!forceInstantiate)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				gameObject = list[num];
				if (gameObject == null)
				{
					list.Remove(gameObject);
				}
				else if (!gameObject.activeSelf)
				{
					Transform transform = gameObject.transform;
					transform.position = position;
					transform.rotation = rotation;
					gameObject.SetActive(value: true);
					return gameObject;
				}
			}
		}
		gameObject = Object.Instantiate(prefab, position, rotation);
		gameObject.transform.parent = base._Transform;
		list.Add(gameObject);
		return gameObject;
	}

	public static void ReleaseGameObjectProxy(GameObject go, bool destroy = false)
	{
		if(!_isExists) return;
		Instance.ReleaseGameObject(go,destroy);
	}
	public void ReleaseGameObject(GameObject go, bool destroy = false)
	{
		if (destroy)
		{
			UnityEngine.Object.Destroy(go);
		}
		else
		{
			if (go.gameObject.activeInHierarchy || go.activeSelf)
			{
				go.SetActive(value: false);
			}
			TryReparent(go);
		}
	}

	public int GetActivePooledObjectCount()
	{
		int num = 0;
		for (int i = 0; i < _PooledKeyList.Count; i++)
		{
			int key = _PooledKeyList[i];
			List<GameObject> list = _PooledGoDic[key];
			for (int j = 0; j < list.Count; j++)
			{
				GameObject gameObject = list[j];
				if (gameObject != null && gameObject.activeInHierarchy)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void ReleaseAll(bool destroy = false)
    {
	    // ObjectPool.CheckAll();
		for (int i = 0; i < _PooledKeyList.Count; i++)
		{
			int key = _PooledKeyList[i];
			List<GameObject> list = _PooledGoDic[key];
			for (int j = 0; j < list.Count; j++)
			{
				GameObject gameObject = list[j];
				if (gameObject != null && (gameObject.activeInHierarchy || gameObject.activeSelf))
				{
					ReleaseGameObject(gameObject, destroy);
				}
				// else if(gameObject !=null)
				// {
				// 	Debug.Log($"Cannot Release All {gameObject.name} {gameObject.activeSelf}");
				// }
			}
		}

		ObjectPool.ReleaseAll();
    }


	private static bool _isExists;
	private void OnDestroy()
	{
		_isExists = false;
	}

	public void TryReparent(GameObject go)
	{
		if(!_isExists) return;
		if (go.transform.parent != transform && GameServiceManager.Instance.isPlaying)
		{
			var instance = go.name;
			Timing.CallDelayed(0f, Segment.EndOfFrame, () =>
			{
				try
				{
					if (go != null && !go.gameObject.activeSelf && _isExists) //only reparent if not active
					{
						go.transform.SetParent(transform);
					}
				}
				catch (Exception e)
				{
					Debug.LogError($"Try reparent {instance} {e.Message}");
				}
			});
		}
	}
}
