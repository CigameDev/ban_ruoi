using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImmortalManager : MonoBehaviour
{
    [SerializeField] private float countDownNotHit = 1f;
    public float CountDownNotHit =>countDownNotHit;

    public bool notHit = false;
    public bool shield = false;

    private IEnumerator IECountDownNotHit()
    {
        notHit = true;
        yield return new WaitForSeconds(countDownNotHit);
        notHit = false;
    }

    public void TriggerCountDownNotHit()
    {
        StartCoroutine(IECountDownNotHit());
    }    

    public void SetImmortal(bool isHit)
    {
        notHit = isHit;
    }    
}
