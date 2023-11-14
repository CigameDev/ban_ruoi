using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss1AnimController : MonoBehaviour
{
    public BossController bossController;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PreScreamFinish()
    {
        bossController.bossAnimator.SetTrigger("skill_2_1_action");
    }
}
