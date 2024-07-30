using System;
using System.Collections;
using System.Collections.Generic;
using EazyEngine.UI;
using Game02ToolEditor;
using MoreMountains.Tools;
using Sirenix.OdinInspector;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PanelUnlockMap : MonoBehaviour
{
    public UIElement container;

    public TMP_Text nameLabel, des;

    public Image iconMap;

    [SerializeField] ListSkeletonDataMap listSkeDataMap;

    public SkeletonGraphic skeMap;

    private int _unlockMap;
    private void Awake()
    {
        /*var zone = ES3.Load<ZoneInfo>("UnlockZone", defaultValue: null);
        if (zone != null)
        {
            if (zone.zoneIndex >= LevelDataContainer.Instance.zoneData.Length) return;
            var zoneData = LevelDataContainer.instance.zoneData[zone.zoneIndex];
            nameLabel.text = string.Format(nameLabel.text, zone.zoneIndex + 1, zoneData.zoneName);
            des.text = zoneData.zoneDescription;
            iconMap.sprite = zoneData.zoneIcon.LoadAssets<Sprite>();
            ES3.Save<ZoneInfo>("UnlockZone", null);
            container.show();
        }*/
        
        _unlockMap = PlayerPrefs.GetInt("UnlockMap", 0);
        if (ShowData(_unlockMap))
        {
            PlayerPrefs.SetInt("UnlockMap", 0);
        }
    }

    [Button]
    private void Test(int mapId)
    {
        _unlockMap = mapId;
        ShowData(mapId);
    }

    private bool ShowData(int mapId)
    {
        if (mapId != 0)
        {
            if (listSkeDataMap == null || listSkeDataMap.spritesMap.Count <= 0 || listSkeDataMap.spritesMap.Count < mapId)
            {
                return false;
            }
            
            var allMap = MapManager.Instance.NumberMap;
            if (mapId > allMap)
            {
                Debug.Log("Not Show Map");
                return false;
            }

            // des.text = zoneData.zoneDescription;
            
            string name = I2.Loc.LocalizationManager.GetTranslation(GameConst.MAP_NAME + mapId);
            nameLabel.text = string.Format(nameLabel.text, mapId, name);
            
            string desStr = I2.Loc.LocalizationManager.GetTranslation(GameConst.MAP_DES + mapId);
            des.text = desStr;
            
            nameLabel.text = string.Format(nameLabel.text, mapId, name);
            ChangeSkeletonData(listSkeDataMap.GetSkeDataIndex(mapId - 1));
            container.show();
            return true;
        }

        return false;
    }
    
    private void ChangeSkeletonData(SkeletonDataAsset data)
    {
        if (skeMap == null || data == null)
        {
            return;
        }

        skeMap.skeletonDataAsset = data;
        skeMap.Initialize(true);
    }

    public void RaiseEventAfterUnlockMap()
    {
        MMEventManager.TriggerEvent(new AfterUnlockMapEvent()
        {
            map = _unlockMap
        });
    }
    
}

[Serializable]
public struct AfterUnlockMapEvent
{
    public int map;
}
