using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "ListSpriteMap", menuName = "ScriptableObjects/ListSpriteMap")]
public class ListSpriteMap : ScriptableObject
{
   public List<Sprite> spritesMap;
}
