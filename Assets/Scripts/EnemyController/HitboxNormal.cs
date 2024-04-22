using Spine.Unity;
using Spine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitboxNormal : MonoBehaviour
{
    [SerializeField] bool isSpecial = false;
    [SerializeField] Color hitColorOne = new Color(1, 0.95f, 0, 1);
    [SerializeField] Color hitColorTwo = new Color(1, 0.3764f, 0, 1);

    [SerializeField] int hitDuration = 4;
    [SerializeField] int coolDownDuration = 5;

    [SerializeField] private Material defaultMaterial;
    [SerializeField] private Material hitMaterialOne;
    [SerializeField] private Material hitMaterialTwo;

    [SerializeField] Shader hitShader;
    private Material mat1, mat2;

    private float countDownChangeColor;
    private float lastTimeHitBullet;
    private SkeletonAnimation ske;
    private Slot[] slotArr;
    private Coroutine coroutine;

    private void Awake()
    {
        ske = GetComponentInChildren<SkeletonAnimation>();

        lastTimeHitBullet = Time.time;

        countDownChangeColor = (hitDuration + coolDownDuration) * 1f / 60;
        if(hitShader == null)
        {
            hitShader = Shader.Find("Spine/Skeleton Fill");
        }    
        mat1 =new Material(defaultMaterial);
        mat2 =new Material(defaultMaterial);
        mat1.shader = hitShader;
        mat2.shader = hitShader;
    }
    private void Start()
    {
        GetSlot();
        SetUpMaterial();

    }

    private void SetUpMaterial()
    {
        //hitMaterialOne.SetColor("_FillColor", hitColorOne);
        //hitMaterialOne.SetFloat("_FillPhase", 0.4f);

        //hitMaterialTwo.SetColor("_FillColor", hitColorTwo);
        //hitMaterialTwo.SetFloat("_FillPhase", 0.6f);

        //if(isSpecial) hitMaterialTwo.SetColor("_FillColor", Color.white);

        mat1.SetColor("_FillColor", hitColorOne);
        mat1.SetFloat("_FillPhase", 0.4f);

        mat2.SetColor("_FillColor", hitColorTwo);
        mat2.SetFloat("_FillPhase", 0.6f);

        if (isSpecial) mat2.SetColor("_FillColor", Color.white);
    }

    private void GetSlot()
    {
        slotArr = ske.Skeleton.Slots.Items;
    }

    private void DoChangeMaterial(Material material)
    {
        if (slotArr == null || slotArr.Length <= 0)
        {
            Debug.LogError("slots bi null hoac khong chua phan tu nao");
            return;
        }
        foreach (var s in slotArr)
        {
            ske.CustomSlotMaterials[s] = material;
        }
    }

    private IEnumerator ChangeColor()
    {
        //if (defaultMaterial == null) Debug.LogError("Material bi null");

        //DoChangeMaterial(hitMaterialOne);

        //yield return new WaitForSeconds(1f * hitDuration / 60);
        //hitMaterialTwo.SetFloat("_FillPhase", 0.6f);
        //DoChangeMaterial(hitMaterialTwo);
        //for (int i = 0; i < coolDownDuration; i++)
        //{
        //    yield return new WaitForSeconds(1f / 60);
        //    hitMaterialTwo.SetFloat("_FillPhase", Mathf.Lerp(0.6f, 0, 1f * i / coolDownDuration));
        //}

        //DoChangeMaterial(defaultMaterial);
        //coroutine = null;


        if (defaultMaterial == null) Debug.LogError("Material bi null");

        DoChangeMaterial(mat1);

        yield return new WaitForSeconds(1f * hitDuration / 60);
        mat2.SetFloat("_FillPhase", 0.6f);
        DoChangeMaterial(mat2);
        for (int i = 0; i < coolDownDuration; i++)
        {
            yield return new WaitForSeconds(1f / 60);
            mat2.SetFloat("_FillPhase", Mathf.Lerp(0.6f, 0, 1f * i / coolDownDuration));
        }

        DoChangeMaterial(defaultMaterial);
        coroutine = null;
    }

    private IEnumerator ChangeColorSpecial()
    {
        //if (defaultMaterial == null) Debug.LogError("Material bi null");
        //DoChangeMaterial(hitMaterialTwo);
        //for (int i = 0; i < (hitDuration + coolDownDuration); i++)
        //{
        //    yield return new WaitForSeconds(1f / 60);
        //    hitMaterialTwo.SetFloat("_FillPhase", Mathf.Lerp(0.6f, 0, 1f * i / (hitDuration + coolDownDuration)));
        //}

        //DoChangeMaterial(defaultMaterial);
        //coroutine = null;

        if (defaultMaterial == null) Debug.LogError("Material bi null");
        DoChangeMaterial(mat2);
        for (int i = 0; i < (hitDuration + coolDownDuration); i++)
        {
            yield return new WaitForSeconds(1f / 60);
            mat2.SetFloat("_FillPhase", Mathf.Lerp(0.6f, 0, 1f * i / (hitDuration + coolDownDuration)));
        }

        DoChangeMaterial(defaultMaterial);
        coroutine = null;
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
}
