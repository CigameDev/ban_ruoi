using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BackGroundChapterPackSO", menuName = "ScriptableObjects/BackGroundChapterPackSO")]

public class BackGroundChapterPackSO : ScriptableObject
{
    public List<Sprite> backgrounds;
    public List<Sprite> rewardHolders;
    public List<Sprite> borders;
}
