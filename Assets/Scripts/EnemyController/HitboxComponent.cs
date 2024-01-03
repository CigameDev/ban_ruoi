using BehaviorDesigner.Runtime.Tasks.Unity.Math;
using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitboxComponent : MonoBehaviour
{
    [SerializeField] Material defaultMaterial;
    private Material hitMaterialOne;
    private Material hitMaterialTwo;
    [SerializeField] Color hitColorOne = new Color(1, 0.95f, 0, 1);
    [SerializeField] Color hitColorTwo = new Color(1, 0.3764f, 0, 1);

    [SerializeField] string nameHitbox;
    [SerializeField] int hitDuration = 4;
    [SerializeField] int coolDownDuration = 10;

    float countDownChangeColor ;
    private float lastTimeHitBullet;
    private SkeletonAnimation ske;
    private List<Slot> slots = new();
    private Coroutine coroutine;
    private Material mat;
    private void Awake()
    {
        ske = GetComponentInParent<SkeletonAnimation>();
        
        lastTimeHitBullet = Time.time;

        countDownChangeColor = (hitDuration + coolDownDuration) * 1f / 60;

        SetUpMaterial();
    }

    private void SetUpMaterial()
    {
        Shader shader1 = Shader.Find("Spine/Skeleton Tint");
        Shader shader2 = Shader.Find("Spine/Skeleton Fill");

        hitMaterialOne = new Material(defaultMaterial);
        hitMaterialOne.shader = shader2;
        hitMaterialOne.SetColor("_FillColor", hitColorOne);
        hitMaterialOne.SetFloat("_FillPhase", 0.4f);


        hitMaterialTwo = new Material(defaultMaterial);
        hitMaterialTwo.shader = shader2;
        hitMaterialTwo.SetColor("_FillColor", hitColorTwo);
        hitMaterialTwo.SetFloat("_FillPhase", 0.6f);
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
        DoChangeMaterial(hitMaterialOne);

        yield return new WaitForSeconds(1f *hitDuration / 60);
        hitMaterialTwo.SetFloat("_FillPhase", 0.6f);
        DoChangeMaterial(hitMaterialTwo);
        for(int i =0; i < coolDownDuration;i++)
        {
            yield return new WaitForSeconds(1f / 60);
            hitMaterialTwo.SetFloat("_FillPhase",Mathf.Lerp(0.6f,0,1f*i/coolDownDuration));
        }

        DoChangeMaterial(defaultMaterial);
        coroutine = null;
    }

    private void DoChangeMaterial(Material material)
    {
        if (slots == null || slots.Count <= 0) return;
        foreach (var s in slots)
        {
            ske.CustomSlotMaterials[s] = material;
        }
    }
}
