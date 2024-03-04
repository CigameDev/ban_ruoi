using System;
using System.Collections;
using System.Collections.Generic;
using EmeraldPowder.CameraScaler;
using MoreMountains.Tools;
using UnityEngine;

public class ReflectEdge : MonoBehaviour, MMEventListener<CamSizeChanged>
{
    public float colDepth = 4f;
    private Vector2 screenSize;
    private Vector3 cameraPos;
    private float offset = 10f;
    [SerializeField] private Transform topEdge;
    [SerializeField] private Transform rightEdge;
    [SerializeField] private Transform bottomEdge;
    [SerializeField] private Transform leftEdge;

    // Start is called before the first frame update
    void Start()
    {
        UpdateWallPos();
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnEnable()
    {
        MMEventManager.AddListener(this);
    }

    private void OnDisable()
    {
        MMEventManager.RemoveListener(this);
    }

    public void OnMMEvent(CamSizeChanged eventType)
    {
        UpdateWallPos();
    }

    private void UpdateWallPos()
    {
        cameraPos = Camera.main.transform.position;
        screenSize.x = Vector2.Distance(Camera.main.ScreenToWorldPoint(new Vector2(0f, 0f)),
            Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, 0f))) * 0.5f;
        screenSize.y = Vector2.Distance(Camera.main.ScreenToWorldPoint(new Vector2(0f, 0f)),
            Camera.main.ScreenToWorldPoint(new Vector2(0f, Screen.height))) * 0.5f;
        // Debug.Log($"Cam Info {screenSize} {cameraPos} {Camera.main.orthographicSize}");
        rightEdge.localScale = new Vector3(colDepth, screenSize.y * 2f + offset, colDepth);
        Transform transform = rightEdge;
        float num = cameraPos.x + screenSize.x;
        Vector3 localScale = rightEdge.localScale;
        transform.position = new Vector3(num + localScale.x * 0.5f, cameraPos.y, 0f);

        leftEdge.localScale = new Vector3(colDepth, screenSize.y * 2f + offset, colDepth);
        Transform transform2 = leftEdge;
        float num2 = cameraPos.x - screenSize.x;
        Vector3 localScale2 = leftEdge.localScale;
        transform2.position = new Vector3(num2 - localScale2.x * 0.5f, cameraPos.y, 0f);

        topEdge.localScale = new Vector3(screenSize.x * 2f + offset, colDepth, colDepth);
        Transform transform3 = topEdge;
        float x = cameraPos.x;
        float num3 = cameraPos.y + screenSize.y;
        Vector3 localScale3 = topEdge.localScale;
        transform3.position = new Vector3(x, num3 + localScale3.y * 0.5f, 0f);

        bottomEdge.localScale = new Vector3(screenSize.x * 2f + offset, colDepth, colDepth);
        Transform transform4 = bottomEdge;
        float x2 = cameraPos.x;
        float num4 = cameraPos.y - screenSize.y;
        Vector3 localScale4 = bottomEdge.localScale;
        transform4.position = new Vector3(x2, num4 - localScale4.y * 0.5f, 0f);
    }
}