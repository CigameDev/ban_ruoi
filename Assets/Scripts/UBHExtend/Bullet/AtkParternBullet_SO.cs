using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game02/Bullet/AtkParternBullet")]
public class AtkParternBullet_SO : ScriptableObject
{
    public bool disableSpriteRenderer;
    public GameObject bullet_SM_Vfx;
    public GameObject bullet_MD_Vfx;
    public GameObject bullet_LG_Vfx;
    public Sprite bulletSprite;
}
