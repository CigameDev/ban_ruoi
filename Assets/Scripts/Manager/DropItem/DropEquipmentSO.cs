using SpaceShip.Equipment;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "DropEquipmentSO", menuName = "Game02/DropEquipmentSO", order = 2)]
public class DropEquipmentSO : ScriptableObject
{
    public List<CharacterEquipmentItem> listEquipments;
    public List<ItemRarity> listRarity;

    public DropItemEquipmentData GetItemEquipment(Dictionary<string, float> rates)
    {
        DropItemEquipmentData itemEquipment = new();
        // rarity
        rates.OrderBy(x => x.Value).ToDictionary(x => x.Key, x => x.Value);
        System.Random rand = new();
        double randomRate = rand.NextDouble();
        string rarityName = "r_common";
        foreach (KeyValuePair<string, float> rate in rates)
        {
            if(randomRate < rate.Value)
            {
                rarityName = rate.Key;
                break;
            }
        }
        itemEquipment.rarity = listRarity.FirstOrDefault(r => r.ID == rarityName);
        System.Random randomItem = new();
        itemEquipment.item = listEquipments.OrderBy(x => randomItem.Next()).FirstOrDefault();
        return itemEquipment;
    }
}

[System.Serializable]
public class DropItemEquipmentData
{
    public CharacterEquipmentItem item;
    public ItemRarity rarity;
}