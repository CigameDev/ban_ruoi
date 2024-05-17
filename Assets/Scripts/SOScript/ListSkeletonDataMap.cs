using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "ListSpriteMap", menuName = "ScriptableObjects/ListSpriteMap")]
public class ListSkeletonDataMap : ScriptableObject
{
    public List<Sprite> spritesMap;
    public List<SkeletonDataAsset> skeDatas;

    public SkeletonDataAsset GetSkeDataIndex(int index)
    {
        if(index >= skeDatas.Count)
        {
            Debug.LogError("Thieu Skedata ,dang dung tam phan tu cua cung cua list");
            index = skeDatas.Count -1;
        }

        return skeDatas[index];
    }    
}
