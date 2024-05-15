using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using com.ootii.Messages;
using AudioManager;
using SpaceShip.Audio;

public class IconMoveToPlane : MonoBehaviour
{
    private RectTransform rectTransform;

    [SerializeField] Image icon;
    [SerializeField] int id;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    private void OnEnable()
    {
        rectTransform.localScale = new Vector3(1, 1, 1);
        //Invoke(nameof(MoveToPlane), 1.5f);
    }

    private IEnumerator CoroutineMoveToPlane()
    {
        yield return new WaitForSeconds(1.5f);
        rectTransform.DOMove(UIManager.Instance.player.GetPlanePosition(), 0.3f).OnComplete(OnCompleteMoveIcon);
        rectTransform.DOScale(0.1f, 0.3f);
    }    
    public void MoveToPlane()
    {
        StartCoroutine(CoroutineMoveToPlane());
    }

    private void OnCompleteMoveIcon()
    {
        this.gameObject.SetActive(false);

        if(id ==0)
        {
            //VfxManager.instance.SpawnPowerUpVfx(UIManager.Instance.player.GetPlanePosition());
            VfxManager.instance.SpawnReceiAbiVfxTf(UIManager.Instance.player.transform);
            SoundManager.FastPlaySound(AudioConstant.ABILITYCOLLECT_SFX);
        }
    }

    public void SetPosition(Vector3 pos)
    {
        rectTransform.position = pos;
    }    

    public void SetSpriteIcon(Sprite sprite)
    {
        icon.sprite = sprite;
    }    

}
