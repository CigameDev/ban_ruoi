using BehaviorDesigner.Runtime.Tasks.Unity.Math;
using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Use for Boss and MiniBoss
/// </summary>
public class HitboxComponent : MonoBehaviour
{
    [SerializeField] Color hitColorOne = new Color(1, 0.95f, 0, 1);
    [SerializeField] Color hitColorTwo = new Color(1, 0.3764f, 0, 1);

    [SerializeField] bool isSpecial = false;
    [SerializeField] int hitDuration = 4;
    [SerializeField] int coolDownDuration = 10;

    [SerializeField]private Material defaultMaterial;
    [SerializeField]private Material hitMaterialOne;
    [SerializeField]private Material hitMaterialTwo;

    private float countDownChangeColor ;
    private float lastTimeHitBullet;
    private SkeletonAnimation ske;
    private List<Slot> slots = new();
    private Coroutine coroutine;

    private string nameHitbox;
    private string nameHitbox_R = "Hitbox_R";
    private string nameHitbox_L = "Hitbox_L";
    private string nameHitbox_T = "Hitbox_T";
    private void Awake()
    {
        ske = GetComponentInParent<SkeletonAnimation>();
        
        lastTimeHitBullet = Time.time;

        countDownChangeColor = (hitDuration + coolDownDuration) * 1f / 60;

        //defaultMaterial = ske.GetComponent<Renderer>().sharedMaterial;

        SetNameHitbox();
    }

    private void Start()
    {
        GetSlot();
        SetUpMaterial();

    }
    private void SetNameHitbox()
    {
        string nameObject = this.gameObject.name;
        if (nameObject.Contains(nameHitbox_R))
        {
            nameHitbox = nameHitbox_R;
        }
        else if(nameObject.Contains(nameHitbox_L))
        {
            nameHitbox = nameHitbox_L;
        }   
        else if(nameObject.Contains(nameHitbox_T))
        {
            nameHitbox = nameHitbox_T;
        }    
        else
        {
            nameHitbox = nameObject;
            //Debug.LogError("Xem lai ten cua Object,sai o dau do");
        }    
    }    
    private void SetUpMaterial()
    {
        //Shader newShader = Shader.Find("Spine/Skeleton Fill");
        //if (newShader == null) Debug.LogError("Xem lai duong dan ,co ve nhu khong ton tai shader tren");
         

        //hitMaterialOne = new Material(defaultMaterial);
        //hitMaterialOne.shader = newShader;
        hitMaterialOne.SetColor("_FillColor", hitColorOne);
        hitMaterialOne.SetFloat("_FillPhase", 0.4f);


        //hitMaterialTwo = new Material(defaultMaterial);
        //hitMaterialTwo.shader = newShader;
        hitMaterialTwo.SetColor("_FillColor", hitColorTwo);
        hitMaterialTwo.SetFloat("_FillPhase", 0.6f);

        if (isSpecial) hitMaterialTwo.SetColor("_FillColor", Color.white);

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
        if (slots == null || slots.Count <= 0)
        {
            Debug.LogError("slots bi null hoac khong chua phan tu nao");
            DestroyImmediate(this);
            return;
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

            if (!isSpecial)
            {
                coroutine = StartCoroutine(ChangeColor());
            }
            else
            {
                coroutine = StartCoroutine(ChangeColorSpecial());
            }
        }    
    }

    private IEnumerator ChangeColor()
    {
        if (defaultMaterial == null) Debug.LogError("Material bi null");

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

    private IEnumerator ChangeColorSpecial()
    {
        if (defaultMaterial == null) Debug.LogError("Material bi null");

        DoChangeMaterial(hitMaterialTwo);
        for (int i = 0; i < (hitDuration + coolDownDuration); i++)
        {
            yield return new WaitForSeconds(1f / 60);
            hitMaterialTwo.SetFloat("_FillPhase", Mathf.Lerp(0.6f, 0, 1f * i / (hitDuration + coolDownDuration)));
        }

        DoChangeMaterial(defaultMaterial);
        coroutine = null;
    }

    private void DoChangeMaterial(Material material)
    {
        if (slots == null || slots.Count <= 0)
        {
            Debug.LogError("slots bi null hoac khong chua phan tu nao");
            return;
        }    
        foreach (var s in slots)
        {
            ske.CustomSlotMaterials[s] = material;
        }
    }
}
