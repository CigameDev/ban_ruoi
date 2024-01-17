using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletDynamicVisual : MonoBehaviour
{
    public AtkParternBullet_SO bullet_SO;
    public GameObject bulletVfx;
    public BulletSize bulletSize;
    private Renderer[] rendererComps;
    private SpriteRenderer spriteRenderer;

    // Start is called before the first frame update
    void Awake()
    {
        BulletVfxInit();
    }

    private void BulletVfxInit()
    {
        if (bullet_SO == null) return;
        if (bullet_SO.disableSpriteRenderer)
        {
            LoadSpriteRendererComp();
            for(var i = 0; i < rendererComps.Length; i++)
            {
                var comp = rendererComps[i];
                comp.enabled = false;
            }
        }
        switch (bulletSize)
        {
            case BulletSize.Small:
                if (bullet_SO.bullet_SM_Vfx != null) {
                    bulletVfx = bullet_SO.bullet_SM_Vfx.Spawn(transform, transform.position);
                }
                break;
            case BulletSize.Medium:
                if (bullet_SO.bullet_MD_Vfx != null)
                {
                    bulletVfx = bullet_SO.bullet_MD_Vfx.Spawn(transform, transform.position);
                }
                break;
            case BulletSize.Large:
                if (bullet_SO.bullet_LG_Vfx != null)
                {
                    bulletVfx = bullet_SO.bullet_LG_Vfx.Spawn(transform, transform.position);
                }
                break;
        }

        if(bullet_SO.bulletSprite != null)
        {
            LoadSpriteRenderer();
            spriteRenderer.sprite = bullet_SO.bulletSprite;
        }
    }

    private void LoadSpriteRendererComp()
    {
        if (rendererComps != null && rendererComps.Length > 0) return;
        rendererComps = transform.GetComponentsInChildren<SpriteRenderer>();
    }

    private void LoadSpriteRenderer()
    {
        if (spriteRenderer != null) return;
        spriteRenderer = transform.GetComponent<SpriteRenderer>();
    }
}


