using Spine.Unity;
using Spine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Game02ToolEditor.Wave;
/// <summary>
/// Use for Elite ,Champion and Normal Enemy
/// </summary>
public class HitboxChangeMaterial : MonoBehaviour
{
    [SerializeField] Color hitColorOne = new Color(1, 0.95f, 0, 1);
    [SerializeField] Color hitColorTwo = new Color(1, 0.3764f, 0, 1);

    [SerializeField] int hitDuration = 4;
    [SerializeField] int coolDownDuration = 5;

    private Material[] defaultMaterial;
    private Material[] hitMaterialOne;
    private Material[] hitMaterialTwo;

    private float countDownChangeColor;
    private float lastTimeHitBullet;
    private SkeletonAnimation ske;
    private Renderer myRenderer;
    private Coroutine coroutine;

    [SerializeField] private bool isSpecial = false;

    private void Awake()
    {
        ske = GetComponentInChildren<SkeletonAnimation>();

        lastTimeHitBullet = Time.time;

        countDownChangeColor = (hitDuration + coolDownDuration) * 1f / 60;

        myRenderer = ske.GetComponent<Renderer>();
        if(myRenderer != null )
        {
            Debug.Log("MyRenderer khac null ");
        }    
        else
        {
            Debug.Log("MyRenderer bang null ");

        }
        defaultMaterial = myRenderer.materials;
        hitMaterialOne = defaultMaterial;
        hitMaterialTwo = defaultMaterial;
    }

    private void Start()
    {
        SetUpMaterial();
    }

    private void SetUpMaterial()
    {
        Shader newShader = Shader.Find("Spine/Skeleton Fill");
        if (newShader == null) Debug.LogError("Xem lai duong dan ,co ve nhu khong ton tai shader tren");


        foreach(var mat  in hitMaterialOne)
        {
            mat.shader = newShader;
            mat.SetColor("_FillColor", hitColorOne);
            mat.SetFloat("_FillPhase", 0.4f);
        }

        foreach (var mat in hitMaterialTwo)
        {
            mat.shader = newShader;
            mat.SetColor("_FillColor", hitColorTwo);
            mat.SetFloat("_FillPhase", 0.6f);
        }

        if (isSpecial)
        {
            foreach (var mat in hitMaterialTwo)
            {
                mat.SetColor("_FillColor", Color.white);
            }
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
            if (isSpecial)
            {
                coroutine = StartCoroutine(ChangeColorSpecial());
            }
            else
            {
                coroutine = StartCoroutine(ChangeColor());
            }
        }
    }

    private IEnumerator ChangeColorSpecial()
    {
        if (defaultMaterial == null) Debug.LogError("Material bi null");
        DoChangeMaterial(hitMaterialTwo);
        for (int i = 0; i < (hitDuration + coolDownDuration); i++)
        {
            yield return new WaitForSeconds(1f / 60);
            foreach (var mat in hitMaterialTwo)
            {
                mat.SetFloat("_FillPhase", Mathf.Lerp(0.6f, 0, 1f * i / (hitDuration + coolDownDuration)));
            }
        }

        DoChangeMaterial(defaultMaterial);
        coroutine = null;
    }
    private IEnumerator ChangeColor()
    {
        if (defaultMaterial == null) Debug.LogError("Material bi null");

        DoChangeMaterial(hitMaterialOne);

        yield return new WaitForSeconds(1f * hitDuration / 60);

        foreach (var mat in hitMaterialTwo)
        {
            mat.SetFloat("_FillPhase", 0.6f);
        }
        DoChangeMaterial(hitMaterialTwo);
        for (int i = 0; i < coolDownDuration; i++)
        {
            yield return new WaitForSeconds(1f / 60);

            foreach(var mat in hitMaterialTwo)
            {
                mat.SetFloat("_FillPhase", Mathf.Lerp(0.6f, 0, 1f * i / coolDownDuration));
            }    
        }

        DoChangeMaterial(defaultMaterial);
        coroutine = null;
    }
    private void DoChangeMaterial(Material[] materials)
    {
        myRenderer.materials = materials;
    }
}
