using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TalentItemSO", menuName = "ScriptableObjects/TalentItemSO")]
public class TalentItemSO : ScriptableObject
{
    public string nameSkill;
    public int id;
    public bool isSpecial;
    public int costGold;
    public int costSkillPoint;
    public int costEvolutionPoint;
    public Sprite imageSprite;
}