using com.ootii.Messages;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AimingController : MonoBehaviour
{
    [SerializeField] public GameObject aimingLine;
    [SerializeField] public GameObject aimingReflect;
    [SerializeField] public bool isReflect;
    public bool disableBlink;
    private Renderer aimingLineRenderer;
    private Renderer reflectRenderer;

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
        aimingLine.SetActive(false);
        aimingReflect.SetActive(false);
        MessageDispatcher.RemoveListener(EventsMessages.AIMING_LINE_START_BLINK, EnableBlink);
    }

    public void EnableBlink(IMessage msg)
    {
        if (disableBlink) return;
        animator.enabled = true;
    }

    public void EnableBlink()
    {
        if (disableBlink) return;
        animator.enabled = true;
    }

    private void SetAiming()
    {
        if (!isReflect)
        {
            aimingLine.SetActive(true);
            LazyLoadAimingLineRenderer();
            if(aimingLineRenderer != null) aimingLineRenderer.enabled = true;
            aimingReflect.SetActive(false);
            animator = aimingLine.GetComponent<Animator>();
        }
        else
        {
            aimingLine.SetActive(false);
            aimingReflect.SetActive(true);
            LazyLoadAimingLineReflect();
            reflectRenderer.enabled = true;
            animator = aimingReflect.GetComponent<Animator>();
        }
    }

    private void LazyLoadAimingLineRenderer()
    {
        if(aimingLineRenderer == null)
        {
            aimingLineRenderer = aimingLine.GetComponent<Renderer>();
        }
    }

    private void LazyLoadAimingLineReflect()
    {
        if (reflectRenderer == null)
        {
            reflectRenderer = aimingReflect.GetComponentInChildren<Renderer>();
        }
    }

    public void EnableAnim(bool enable)
    {
        if (animator == null) return;
        animator.enabled = enable;
    }
}
