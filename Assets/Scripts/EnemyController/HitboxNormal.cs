using MoreMountains.Tools;
using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitboxNormal : MonoBehaviour
{
    [SerializeField] Color hitColorOne = new Color(1, 0.95f, 0, 1);
    [SerializeField] Color hitColorTwo = new Color(1, 0.3764f, 0, 1);

    [SerializeField] int hitDuration = 4;
    [SerializeField] int coolDownDuration = 5;

    private Material defaultMaterial;
    private Material hitMaterialOne;
    private Material hitMaterialTwo;

    private float countDownChangeColor;
    private float lastTimeHitBullet;
    private SkeletonAnimation ske;
    private Renderer myRenderer;
    private Coroutine coroutine;
    private List<Slot> slots = new();

    [SerializeField] private bool isSpecial = false;
    private void Awake()
    {
        ske =GetComponentInChildren<SkeletonAnimation>();

        lastTimeHitBullet = Time.time;

        countDownChangeColor = (hitDuration + coolDownDuration) * 1f / 60;

        myRenderer = ske.GetComponent<Renderer>();

        defaultMaterial = myRenderer.sharedMaterial;

    }

    private void Start()
    {
        GetSlot();
        SetUpMaterial();

    }
    private void GetSlot()
    {
        Slot[] slotArray = ske.Skeleton.Slots.Items;
        for (int i = 0; i < slotArray.Length; i++)
        {
            Slot slot = slotArray[i];
            slots.Add(slot);
        }

    }
    private void SetUpMaterial()
    {
        Shader newShader = Shader.Find("Spine/Skeleton Fill");
        if (newShader == null) Debug.LogError("Xem lai duong dan ,co ve nhu khong ton tai shader tren");


        hitMaterialOne = new Material(defaultMaterial);
        hitMaterialOne.shader = newShader;
        hitMaterialOne.SetColor("_FillColor", hitColorOne);
        hitMaterialOne.SetFloat("_FillPhase", 0.4f);


        hitMaterialTwo = new Material(defaultMaterial);
        hitMaterialTwo.shader = newShader;
        hitMaterialTwo.SetColor("_FillColor", hitColorTwo);
        hitMaterialTwo.SetFloat("_FillPhase", 0.6f);
        if(isSpecial)
        {
            hitMaterialTwo.SetColor("_FillColor", Color.white);

        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (Time.time - lastTimeHitBullet < countDownChangeColor) return;

        lastTimeHitBullet = Time.time;
        if (col.CompareTag("PlayerBullet") || col.CompareTag("Blast") || col.CompareTag("Orbit") || col.CompareTag("Missile") || col.CompareTag("Player"))
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
            }
            if(isSpecial)
            {
                coroutine = StartCoroutine(ChangeColorSpecial());
            }
            else
            {
                coroutine = StartCoroutine(ChangeColor());
            }
        }
    }

    private IEnumerator ChangeColor()
    {
        if (defaultMaterial == null) Debug.LogError("Material bi null");

        DoChangeMaterial(hitMaterialOne);

        yield return new WaitForSeconds(1f * hitDuration / 60);
        hitMaterialTwo.SetFloat("_FillPhase", 0.6f);
        DoChangeMaterial(hitMaterialTwo);
        for (int i = 0; i < coolDownDuration; i++)
        {
            yield return new WaitForSeconds(1f / 60);
            hitMaterialTwo.SetFloat("_FillPhase", Mathf.Lerp(0.6f, 0, 1f * i / coolDownDuration));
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
            hitMaterialTwo.SetFloat("_FillPhase", Mathf.Lerp(0.6f, 0, 1f * i / (hitDuration+coolDownDuration)));
        }

        DoChangeMaterial(defaultMaterial);
        coroutine = null;
    }

    private void DoChangeMaterial(Material material)
    {
       // myRenderer.material = material;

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
