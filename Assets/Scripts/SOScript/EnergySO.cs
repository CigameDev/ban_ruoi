using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnergySO", menuName = "ScriptableObjects/EnergySO")]
public class EnergySO : ScriptableObject
{
    public int maxEnergy;
    public int energyPerPlay;
    public float recoverTimeEnergy;
    public int energyFromGem;
    public int energyFromAd;
    public int maxRemainAdsEnergy;
    public int maxRemainGemEnergy;
}