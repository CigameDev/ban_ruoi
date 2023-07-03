using UnityEngine;

public class UbhSingletonMonoBehavior<T> : MonoBehaviour where T : MonoBehaviour
{
	private static T _Instance;

	private GameObject _MyGameObject;

	private Transform _MyTransform;

	public static T Instance
	{
		get
		{
			if ((Object)_Instance == (Object)null)
			{
				_Instance = UnityEngine.Object.FindObjectOfType<T>();
				if ((Object)_Instance == (Object)null)
				{
					_Instance = new GameObject(typeof(T).Name).AddComponent<T>();
				}
			}
			return _Instance;
		}
	}

	protected GameObject _GameObject
	{
		get
		{
			if (_MyGameObject == null)
			{
				_MyGameObject = base.gameObject;
			}
			return _MyGameObject;
		}
	}

	protected Transform _Transform
	{
		get
		{
			if (_MyTransform == null)
			{
				_MyTransform = base.transform;
			}
			return _MyTransform;
		}
	}

	protected virtual void Awake()
	{
		if (this != Instance)
		{
			GameObject gameObject = base.gameObject;
			UnityEngine.Object.Destroy(this);
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
