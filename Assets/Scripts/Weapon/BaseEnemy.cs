using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseEnemy : MonoBehaviour
{
    public float maxHp;

    public float _Hp;

    [HideInInspector] public List<WeaponEffect> currentEffects = new();

    [HideInInspector] public float speedMultiplier = 0;

    [HideInInspector] public float dmgMultiplier = 0;

    [HideInInspector] public float dmgOvertime = 0;

    [HideInInspector] public bool isFrozen;

    // Start is called before the first frame update
    protected virtual void Start()
    {
        
    }

    public virtual void TakeSlowEffect()
    {
        currentEffects.Add(WeaponEffect.Slow);
        speedMultiplier = 0.5f;
        var renderer = GetComponent<SpriteRenderer>();
        renderer.color = new Color(255, 240, 0, 255);
    }

    public virtual void TakeRadiantEffect()
    {
        currentEffects.Add(WeaponEffect.Radiant);
        dmgMultiplier = 0.5f;
        var renderer = GetComponent<SpriteRenderer>();
        renderer.color = new Color(255, 240, 0, 255);
        Debug.Log("RadiantEffect is Taken");
    }

    public virtual void TakeCorrosiveEffect()
    {
        currentEffects.Add(WeaponEffect.Corrosive);
        dmgOvertime = 1f;
        StartCoroutine("StartCorrosiveDmg");
    }

    IEnumerator StartCorrosiveDmg()
    {
        while(_Hp > 0)
        {
            yield return new WaitForSeconds(1f);
            _Hp -= dmgOvertime;
        }
    }

    public virtual void TakeFrozenEffect()
    {
        currentEffects.Add(WeaponEffect.Frozen);
        var time = 1f;
        isFrozen = true;
        StartCoroutine(UnFreezeCo(time));
    }

    IEnumerator UnFreezeCo(float time)
    {
        //AnimSetBool("isFreezing", true);
        if (!isFrozen)
            yield break;

        yield return new WaitForSeconds(time);
        UnFreeze();
    }

    void UnFreeze()
    {
        if (!isFrozen)
            return;
        isFrozen = false;
        var effectIndex = currentEffects.FindIndex(e => e == WeaponEffect.Frozen);
        if (effectIndex >= -1) currentEffects.RemoveAt(effectIndex);
        //AnimSetBool("isFreezing", false);
    }
}
