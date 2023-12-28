using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitboxComponent : MonoBehaviour
{
    [SerializeField] string nameHitbox;
    [SerializeField] Color hitColor = Color.white;
    [SerializeField] float timeChangeColor;
    float countDownChangeColor = 0.5f;

    private float lastTimeHitBullet;
    private SkeletonAnimation ske;
    private List<Slot> slots = new();
    private Coroutine coroutine;

    private void Awake()
    {
        ske = GetComponentInParent<SkeletonAnimation>();
        lastTimeHitBullet = Time.time;
    }

    private void Start()
    {
        GetSlot();
    }
    private void GetSlot()
    {
        Slot[] slotArray = ske.Skeleton.Slots.Items;
        for (int i = 0; i < slotArray.Length; i++)
        {
            Slot slot = slotArray[i];
            if (slot.Data.Name.Contains(nameHitbox))
            {
                slots.Add(slot);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (Time.time - lastTimeHitBullet < countDownChangeColor) return;
        lastTimeHitBullet = Time.time;
        if(col.CompareTag("PlayerBullet") || col.CompareTag("Blast") || col.CompareTag("Orbit") ||col.CompareTag("Missile") ||col.CompareTag("Player"))
        {
            if(coroutine != null)
            {
                StopCoroutine(coroutine);
            }
            coroutine = StartCoroutine(ChangeColor());
        }    
    }

    private IEnumerator ChangeColor()
    {

        Color solidColor = new Color(hitColor.r, hitColor.g, hitColor.b, 0f);
        //Color solidColor = Color.white;

        for (int i = 0; i < slots.Count; i++)
        {
            slots[i].SetColor(hitColor);
            //slots[i].SetColor(solidColor);
        }

        yield return new WaitForSeconds(timeChangeColor);

        for (int i = 0; i < slots.Count; i++)
        {
            slots[i].SetColor(Color.white);
        }
    }
}
