using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyReduceDamageShield : MonoBehaviour
{
    public StatModifier damageReduceModifier;
    [SerializeField] private CharacterStatComponent characterStatComponent;
    public bool applyOnEnable = true;
    public bool removeOnDisable = true;
    // Start is called before the first frame update
    void Start()
    {
        if (applyOnEnable)
        {
            ApplyDamageReduce();
        }
    }

    void OnEnable()
    {
        if (applyOnEnable)
        {
            ApplyDamageReduce();
        }
    }

    private void OnDisable()
    {
        if (!removeOnDisable) return;
        RemoveDamageReduce();
    }

    public void ApplyDamageReduce()
    {
        characterStatComponent.RemoveBuff(damageReduceModifier);
        characterStatComponent.AddBuff(damageReduceModifier);
    }

    public void RemoveDamageReduce()
    {
        characterStatComponent.RemoveBuff(damageReduceModifier);
    }
}
