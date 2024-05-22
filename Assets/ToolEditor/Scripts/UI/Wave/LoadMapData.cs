using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game02ToolEditor;
using UnityEngine.UI;

public class LoadMapData : MonoBehaviour
{
    public Image overlay;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(Loading());
    }

    private IEnumerator Loading()
    {
        overlay.gameObject.SetActive(true);
        float timeCount = 0f;
        float timeLoading = 20f;
        bool isSetupMap = false;
        Maps map = null;
        bool loadedTime = false;
        while (true)
        {
            if (!isSetupMap)
            {
                isSetupMap = GameServiceManager.Instance != null && GameServiceManager.Instance.SetupMaps();
            }
            if (map == null)
            {
                map = MapManager.Instance != null ? MapManager.Instance.GetMaps() : null;
            }
            if (!loadedTime)
            {
                loadedTime = WorldTimeAPI.Instance != null && WorldTimeAPI.Instance.IsTimeLodaed;
            }
            timeCount += Time.deltaTime;
            yield return null;
            if ((isSetupMap && map != null && loadedTime) || timeCount >= timeLoading)
            {
                Debug.Log($"timeCount {timeCount} {isSetupMap} {map}");
                overlay.gameObject.SetActive(false);
                break;
            }
        }
    }
}
