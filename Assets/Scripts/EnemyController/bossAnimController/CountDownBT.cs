 using BehaviorDesigner.Runtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CountDownBT : MonoBehaviour
{
    public BehaviorTree tree;

    public string cdVarName = "countdownTimer";

    public SharedFloat countdownTimer;

    // Start is called before the first frame update
    void Start()
    {
        countdownTimer = (SharedFloat)tree.GetVariable(cdVarName);
    }

    private void FixedUpdate()
    {
        if (countdownTimer.Value > 0)
        {

            countdownTimer.Value -= Time.deltaTime;
            countdownTimer.SetValue(countdownTimer.Value);
        }
    }
}
