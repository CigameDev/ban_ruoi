using com.ootii.Messages;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AimingController : MonoBehaviour
{
    [SerializeField] private GameObject aimingLine;
    [SerializeField] private GameObject aimingReflect;
    [SerializeField] private bool isReflect;


    private Animator animator;

    void Awake()
    {
        SetAiming();
    }

    private void OnEnable()
    {
        SetAiming();
        animator.enabled = false;
        MessageDispatcher.AddListener(EventsMessages.AIMING_LINE_START_BLINK, EnableBlink);
    }

    private void OnDisable()
    {
        animator.enabled = false;
        MessageDispatcher.RemoveListener(EventsMessages.AIMING_LINE_START_BLINK, EnableBlink);
    }

    public void EnableBlink(IMessage msg)
    {
        animator.enabled = true;
    }

    private void SetAiming()
    {
        if (!isReflect)
        {
            aimingLine.SetActive(true);
            aimingReflect.SetActive(false);
            animator = aimingLine.GetComponent<Animator>();
        }
        else
        {
            aimingLine.SetActive(false);
            aimingReflect.SetActive(true);
            animator = aimingReflect.GetComponent<Animator>();
        }
    }
}
