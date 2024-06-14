using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Sirenix.OdinInspector;
using Unity.VisualScripting;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

public sealed class ObjectPool : MonoBehaviour
{
    public enum StartupPoolMode
    {
        Awake,
        Start,
        CallManually
    }

    [Serializable]
    public class StartupPool
    {
        private string Label => (prefab==null || prefab.gameObject==null) ? "Empty" : prefab.gameObject.name + $" - {size}";
        public int size;

        public GameObject prefab;
    }

    [Serializable]
    public class WarmupPool
    {
        private string Label => (prefab==null || prefab.gameObject==null) ? "Empty" :prefab.gameObject.name + $" - {size}";
        public int size;

        public GameObject prefab;
        public float delay;
    }

    private static ObjectPool _instance;

    private static List<GameObject> tempList = new List<GameObject>();

    private Dictionary<GameObject, List<GameObject>> pooledObjects = new Dictionary<GameObject, List<GameObject>>();

    private Dictionary<GameObject, GameObject> spawnedObjects = new Dictionary<GameObject, GameObject>();

    public StartupPoolMode startupPoolMode;

    protected static bool _isExists;


    protected static bool IsExists
    {
        get
        {
            return _isExists;
        }
        set
        {
            Debug.Log("Set IsExists");
            _isExists = value;
        }
    }
    
#if UNITY_EDITOR
    [FoldoutGroup("Dev")]
    public GameObject targetPrefab;
    [Button]
    [FoldoutGroup("Dev")]
    private void CheckPrefabIsPool()
    {
        if (targetPrefab == null)
        {
            EditorUtility.DisplayDialog("Prefab Missing", "Need Define Prefab to Find", "OK");
            return;
        }
        foreach (var p in startupPools)
        {
            if (p.prefab == targetPrefab)
            {
                EditorUtility.DisplayDialog("Find Prefab In Pool", "Found Prefab In Pool", "OK");
                return;
            }
        }
        EditorUtility.DisplayDialog("Find Prefab In Pool", "Not Found Prefab In Pool", "OK");
    }
    
    [Button]
    [FoldoutGroup("Dev")]
    private void AddPrefabIsPool(int size)
    {
        if (targetPrefab == null)
        {
            EditorUtility.DisplayDialog("Prefab Missing", "Need Define Prefab to Add", "OK");
            return;
        }

        for (int i = 0; i < startupPools.Length; i++)
        {
            var p = startupPools[i];
            if (p.prefab == targetPrefab)
            {
                if (size == -1)
                {
                    var lstRemove = startupPools.ToList();
                    lstRemove.RemoveAt(i);
                    startupPools = lstRemove.ToArray();
                    EditorUtility.DisplayDialog("Find Prefab In Pool", "Remove Prefab From Pool", "OK");
                }else if (p.size != size)
                {
                    p.size = size;
                    EditorUtility.DisplayDialog("Find Prefab In Pool", "Update Prefab Size In Pool", "OK");
                }
                else
                {
                    EditorUtility.DisplayDialog("Find Prefab In Pool", "Found Prefab In Pool", "OK");
                }
                return;
            }
        }
        var lst = startupPools.ToList();
        lst.Add(new StartupPool()
        {
            prefab = targetPrefab,
            size = size
        });
        startupPools = lst.ToArray();
        EditorUtility.DisplayDialog("Add Prefab In Pool", "Added", "OK");
    }
    
    
    [Button]
    [FoldoutGroup("Dev")]
    private void RemovePrefabFromPool()
    {
        if (targetPrefab == null)
        {
            EditorUtility.DisplayDialog("Prefab Missing", "Need Define Prefab to Add", "OK");
            return;
        }

        for (int i = 0; i < startupPools.Length; i++)
        {
            var p = startupPools[i];
            if (p.prefab == targetPrefab)
            {
                    var lstRemove = startupPools.ToList();
                    lstRemove.RemoveAt(i);
                    startupPools = lstRemove.ToArray();
                    EditorUtility.DisplayDialog("Remove Prefab In Pool", "Remove Prefab From Pool Success", "OK");
                return;
            }
        }
        EditorUtility.DisplayDialog("Remove Prefab In Pool", "Not Found", "OK");
    }
#endif

    [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "Label")]
    public StartupPool[] startupPools;
    
    

    [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "Label")]
    public WarmupPool[] warmupPools;

    private bool startupPoolsCreated;
    private bool warmupPoolsCreated;

    public static ObjectPool instance
    {
        get
        {
            if (_instance != null)
            {
                return _instance;
            }

            _instance = UnityEngine.Object.FindObjectOfType<ObjectPool>();
            if (_instance != null)
            {
                return _instance;
            }

            GameObject gameObject = new GameObject("ObjectPool");
            gameObject.transform.localPosition = Vector3.zero;
            gameObject.transform.localRotation = Quaternion.identity;
            gameObject.transform.localScale = Vector3.one;
            _instance = gameObject.AddComponent<ObjectPool>();
            return _instance;
        }
    }

    private void Awake()
    {
        _instance = this;
        IsExists = true;
        if (startupPoolMode == StartupPoolMode.Awake)
        {
            CreateStartupPools();
            CreateWarmupPools();
        }
    }

    private void Start()
    {
        if (startupPoolMode == StartupPoolMode.Start)
        {
            CreateStartupPools();
        }
    }

    private void OnDestroy()
    {
        IsExists = false;
    }

    public static void CreateStartupPools()
    {
        if (instance.startupPoolsCreated)
        {
            return;
        }

        instance.startupPoolsCreated = true;
        StartupPool[] array = instance.startupPools;
        if (array != null && array.Length > 0)
        {
            for (int i = 0; i < array.Length; i++)
            {
                CreatePool(array[i].prefab, array[i].size);
            }
        }
    }

    public static void CreateWarmupPools()
    {
        if (instance.warmupPoolsCreated)
        {
            return;
        }

        instance.warmupPoolsCreated = true;
        WarmupPool[] array = instance.warmupPools;
        if (array != null && array.Length > 0)
        {
            var seq = DOTween.Sequence();
            for (int i = 0; i < array.Length; i++)
            {
                var localI = i;
                seq.AppendCallback(() =>
                    {
                        Debug.Log($"Warmup 1 {localI}");
                        CreatePoolWarmup(array[localI].prefab, array[localI].size, array[localI].delay);
                    })
                    .AppendInterval(array[i].size * array[i].delay);
            }
        }
    }

    public static void CreatePool<T>(T prefab, int initialPoolSize) where T : Component
    {
        CreatePool(prefab.gameObject, initialPoolSize);
    }

    public static void CreatePool(GameObject prefab, int initialPoolSize)
    {
        if (!(prefab != null) || instance.pooledObjects.ContainsKey(prefab))
        {
            return;
        }

        List<GameObject> list = new List<GameObject>();
        instance.pooledObjects.Add(prefab, list);
        if (initialPoolSize > 0)
        {
            bool activeSelf = prefab.activeSelf;
            prefab.SetActive(value: false);
            Transform transform = instance.transform;
            while (list.Count < initialPoolSize)
            {
                GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
                gameObject.transform.parent = transform;
                list.Add(gameObject);
            }

            prefab.SetActive(activeSelf);
        }
    }


    public static void CreatePoolWarmup(GameObject prefab, int initialPoolSize, float delay)
    {
        if (!(prefab != null) || instance.pooledObjects.ContainsKey(prefab))
        {
            return;
        }

        List<GameObject> list = new List<GameObject>();
        instance.pooledObjects.Add(prefab, list);
        if (initialPoolSize > 0)
        {
            var seq = DOTween.Sequence();
            for (int i = 0; i < initialPoolSize; i++)
            {
                var localI = i;
                seq.AppendCallback(() =>
                {
                    bool activeSelf = prefab.activeSelf;
                    prefab.SetActive(value: false);
                    Transform transform = instance.transform;

                    GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
                    gameObject.transform.parent = transform;
                    gameObject.transform.localPosition = Vector3.one * -1000f;
                    gameObject.SetActive(true);
                    list.Add(gameObject);

                    prefab.SetActive(activeSelf);
                }).AppendInterval(delay);
            }
        }
    }

    public static T Spawn<T>(T prefab, Transform parent, Vector3 position, Quaternion rotation) where T : Component
    {
        return Spawn(prefab.gameObject, parent, position, rotation).GetComponent<T>();
    }

    public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation) where T : Component
    {
        return Spawn(prefab.gameObject, null, position, rotation).GetComponent<T>();
    }

    public static T Spawn<T>(T prefab, Transform parent, Vector3 position) where T : Component
    {
        return Spawn(prefab.gameObject, parent, position, Quaternion.identity).GetComponent<T>();
    }

    public static T Spawn<T>(T prefab, Vector3 position) where T : Component
    {
        return Spawn(prefab.gameObject, null, position, Quaternion.identity).GetComponent<T>();
    }

    public static T Spawn<T>(T prefab, Transform parent) where T : Component
    {
        return Spawn(prefab.gameObject, parent, Vector3.zero, Quaternion.identity).GetComponent<T>();
    }

    public static T Spawn<T>(T prefab) where T : Component
    {
        return Spawn(prefab.gameObject, null, Vector3.zero, Quaternion.identity).GetComponent<T>();
    }

    public static bool IsObjectInPool(GameObject prefab)
    {
        return instance.pooledObjects.ContainsKey(prefab);
    }

    public static bool PoolObjectIfNotInPool(GameObject prefab,int poolSize = 5)
    {
        if (!IsObjectInPool(prefab))
        {
            CreatePool(prefab, poolSize);
            return true;
        }

        return false;
    }

    public static void ReleaseAll()
    {
        var keys = instance.spawnedObjects.Keys.ToList();
        foreach (var k in keys)
        {
            if (k != null)
            {
                k.Recycle();
            }
        }
        instance.spawnedObjects.Clear();
    }
    
    public static void CheckAll()
    {
        var keys = instance.spawnedObjects.Keys.ToList();
        foreach (var k in keys)
        {
            Debug.Log($"Pool Check {k.gameObject.name}");
        }
    }

    public static GameObject Spawn(GameObject prefab, Transform parent, Vector3 position, Quaternion rotation)
    {
        if (!IsExists)
        {
            Debug.Log("Object Pool Call Spawn");
        }
        if (instance.pooledObjects.TryGetValue(prefab, out List<GameObject> value))
        {
            GameObject gameObject = null;
            if (value.Count > 0)
            {
                while (gameObject == null && value.Count > 0)
                {
                    gameObject = value[0];
                    value.RemoveAt(0);
                }

                if (gameObject != null)
                {
                    Transform transform = gameObject.transform;
                    transform.parent = parent;
                    transform.position = position;
                    transform.rotation = rotation;
                    gameObject.SetActive(value: true);
                    instance.spawnedObjects.Add(gameObject, prefab);
                    
                    return gameObject;
                }
            }

            gameObject = UnityEngine.Object.Instantiate(prefab, position, rotation, parent);
            instance.spawnedObjects.Add(gameObject, prefab);
            gameObject.GetOrAddComponent<PoolObjectState>();
            return gameObject;
        }

        return UnityEngine.Object.Instantiate(prefab, position, rotation, parent);
    }

    public static GameObject Spawn(GameObject prefab, Transform parent, Vector3 position)
    {
        return Spawn(prefab, parent, position, Quaternion.identity);
    }

    public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        return Spawn(prefab, null, position, rotation);
    }

    public static GameObject Spawn(GameObject prefab, Transform parent)
    {
        return Spawn(prefab, parent, Vector3.zero, Quaternion.identity);
    }

    public static GameObject Spawn(GameObject prefab, Vector3 position)
    {
        return Spawn(prefab, null, position, Quaternion.identity);
    }

    public static GameObject Spawn(GameObject prefab)
    {
        return Spawn(prefab, null, Vector3.zero, Quaternion.identity);
    }

    public static void Recycle<T>(T obj) where T : Component
    {
        Recycle(obj.gameObject);
    }

    public static void Recycle(GameObject obj)
    {
        if (instance.spawnedObjects.TryGetValue(obj, out GameObject value))
        {
            Recycle(obj, value);
        }
        else
        {
            if (obj.TryGetComponent<UbhBullet>(out var bullet))
            {
                UbhObjectPool.ReleaseGameObjectProxy(obj);
            }
            else
            {
                UnityEngine.Object.Destroy(obj);
            }
        }
    }

    public static bool IsGOFreeSpawn(GameObject obj)
    {
        if (!IsExists) return false;
        return instance.spawnedObjects.ContainsKey(obj);
    }

    private static void Recycle(GameObject obj, GameObject prefab)
    {
        instance.pooledObjects[prefab].Add(obj);
        instance.spawnedObjects.Remove(obj);
        obj.transform.parent = instance.transform;
        obj.SetActive(value: false);
    }

    public static void RecycleAll<T>(T prefab) where T : Component
    {
        RecycleAll(prefab.gameObject);
    }

    public static void RecycleAll(GameObject prefab)
    {
        foreach (KeyValuePair<GameObject, GameObject> spawnedObject in instance.spawnedObjects)
        {
            if (spawnedObject.Value == prefab)
            {
                tempList.Add(spawnedObject.Key);
            }
        }

        for (int i = 0; i < tempList.Count; i++)
        {
            Recycle(tempList[i]);
        }

        tempList.Clear();
    }

    public static void RecycleAll()
    {
        tempList.AddRange(instance.spawnedObjects.Keys);
        for (int i = 0; i < tempList.Count; i++)
        {
            Recycle(tempList[i]);
        }

        tempList.Clear();
    }

    public static bool IsSpawned(GameObject obj)
    {
        return instance.spawnedObjects.ContainsKey(obj);
    }

    public static int CountPooled<T>(T prefab) where T : Component
    {
        return CountPooled(prefab.gameObject);
    }

    public static int CountPooled(GameObject prefab)
    {
        if (instance.pooledObjects.TryGetValue(prefab, out List<GameObject> value))
        {
            return value.Count;
        }

        return 0;
    }

    public static int CountSpawned<T>(T prefab) where T : Component
    {
        return CountSpawned(prefab.gameObject);
    }

    public static int CountSpawned(GameObject prefab)
    {
        int num = 0;
        foreach (GameObject value in instance.spawnedObjects.Values)
        {
            if (prefab == value)
            {
                num++;
            }
        }

        return num;
    }

    public static int CountAllPooled()
    {
        int num = 0;
        foreach (List<GameObject> value in instance.pooledObjects.Values)
        {
            num += value.Count;
        }

        return num;
    }

    public static List<GameObject> GetPooled(GameObject prefab, List<GameObject> list, bool appendList)
    {
        if (list == null)
        {
            list = new List<GameObject>();
        }

        if (!appendList)
        {
            list.Clear();
        }

        if (instance.pooledObjects.TryGetValue(prefab, out List<GameObject> value))
        {
            list.AddRange(value);
        }

        return list;
    }

    public static List<T> GetPooled<T>(T prefab, List<T> list, bool appendList) where T : Component
    {
        if (list == null)
        {
            list = new List<T>();
        }

        if (!appendList)
        {
            list.Clear();
        }

        if (instance.pooledObjects.TryGetValue(prefab.gameObject, out List<GameObject> value))
        {
            for (int i = 0; i < value.Count; i++)
            {
                list.Add(value[i].GetComponent<T>());
            }
        }

        return list;
    }

    public static List<GameObject> GetSpawned(GameObject prefab, List<GameObject> list, bool appendList)
    {
        if (list == null)
        {
            list = new List<GameObject>();
        }

        if (!appendList)
        {
            list.Clear();
        }

        foreach (KeyValuePair<GameObject, GameObject> spawnedObject in instance.spawnedObjects)
        {
            if (spawnedObject.Value == prefab)
            {
                list.Add(spawnedObject.Key);
            }
        }

        return list;
    }

    public static List<T> GetSpawned<T>(T prefab, List<T> list, bool appendList) where T : Component
    {
        if (list == null)
        {
            list = new List<T>();
        }

        if (!appendList)
        {
            list.Clear();
        }

        GameObject gameObject = prefab.gameObject;
        foreach (KeyValuePair<GameObject, GameObject> spawnedObject in instance.spawnedObjects)
        {
            if (spawnedObject.Value == gameObject)
            {
                list.Add(spawnedObject.Key.GetComponent<T>());
            }
        }

        return list;
    }

    public static void DestroyPooled(GameObject prefab)
    {
        if (instance.pooledObjects.TryGetValue(prefab, out List<GameObject> value))
        {
            for (int i = 0; i < value.Count; i++)
            {
                UnityEngine.Object.Destroy(value[i]);
            }

            value.Clear();
        }
    }

    public static void DestroyPooled<T>(T prefab) where T : Component
    {
        DestroyPooled(prefab.gameObject);
    }

    public static void DestroyAll(GameObject prefab)
    {
        RecycleAll(prefab);
        DestroyPooled(prefab);
    }

    public static void DestroyAll<T>(T prefab) where T : Component
    {
        DestroyAll(prefab.gameObject);
    }
}