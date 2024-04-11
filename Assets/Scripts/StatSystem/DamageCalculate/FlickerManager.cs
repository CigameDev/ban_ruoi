using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlickerManager : MonoBehaviour
{
    [SerializeField] Material defaultMaterial;
    [SerializeField] Material hitMaterial;
    private SkeletonAnimation ske;
    private Slot[] slotArr;
    private Coroutine coroutine;

    private void Awake()
    {
        ske = GetComponentInChildren<SkeletonAnimation>();
    }
    private void OnEnable()
    {
        DoChangeMaterial(defaultMaterial);
    }
    private void Start()
    {
        GetSlot();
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

    private IEnumerator IEFlicker(float timeFicker)
    {
        float time = 0;
        while(time < timeFicker)
        {
            DoChangeMaterial(hitMaterial);
            yield return new WaitForSeconds(0.1f);
            DoChangeMaterial(defaultMaterial);
            yield return new WaitForSeconds(0.1f);
            time += 0.2f;
        }

        coroutine = null; 
    }    

    public void TriggerFlicker(float timeFlicker)
    {
        if (coroutine != null) return;
        coroutine = StartCoroutine(IEFlicker(timeFlicker));
    }    
}
