using EmeraldPowder.CameraScaler;
using MoreMountains.Tools;
using UnityEngine;

public class CreateEdge : MonoBehaviour, MMEventListener<CamSizeChanged>
{
    public float colDepth = 4f;

    public float zPosition;

    private Vector2 screenSize;

    private Transform topCollider;

    private Transform bottomCollider;

    private Transform leftCollider;

    private Transform rightCollider;

    private Vector3 cameraPos;

    private float offset = 3.5f;

    public GameObject prefabCollider;

    public Transform CreateWall()
    {
        if (prefabCollider != null)
        {
            return Instantiate(prefabCollider).transform;
        }

        return new GameObject().transform;
    }

    private void Awake()
    {
        CamResponsive();
        CreateEdgeWall();
    }

    private void OnEnable()
    {
        MMEventManager.AddListener(this);
    }

    private void OnDisable()
    {
        MMEventManager.RemoveListener(this);
    }

    private void CamResponsive()
    {
    }

    public void OnMMEvent(CamSizeChanged eventType)
    {
        CreateEdgeWall();
    }

    private void CreateEdgeWall()
    {
        if (topCollider != null) Destroy(topCollider.gameObject);
        if (bottomCollider != null) Destroy(bottomCollider.gameObject);
        if (rightCollider != null) Destroy(rightCollider.gameObject);
        if (leftCollider != null) Destroy(leftCollider.gameObject);
        // topCollider = new GameObject().transform;
        // bottomCollider = new GameObject().transform;
        // rightCollider = new GameObject().transform;
        // leftCollider = new GameObject().transform;
        topCollider = CreateWall();
        bottomCollider = CreateWall();
        rightCollider = CreateWall();
        leftCollider = CreateWall();
        topCollider.name = "TopCollider";
        bottomCollider.name = "BottomCollider";
        rightCollider.name = "RightCollider";
        leftCollider.name = "LeftCollider";
        topCollider.tag = "Edge";
        bottomCollider.tag = "Edge";
        rightCollider.tag = "Edge";
        leftCollider.tag = "Edge";
        topCollider.gameObject.AddComponent<BoxCollider2D>();
        bottomCollider.gameObject.AddComponent<BoxCollider2D>();
        rightCollider.gameObject.AddComponent<BoxCollider2D>();
        leftCollider.gameObject.AddComponent<BoxCollider2D>();
        topCollider.gameObject.AddComponent<Rigidbody2D>();
        bottomCollider.gameObject.AddComponent<Rigidbody2D>();
        rightCollider.gameObject.AddComponent<Rigidbody2D>();
        leftCollider.gameObject.AddComponent<Rigidbody2D>();
        if (topCollider.TryGetComponent(out Rigidbody2D topBody))
        {
            topBody.mass = 0;
            topBody.bodyType = RigidbodyType2D.Kinematic;
        }

        if (bottomCollider.TryGetComponent(out Rigidbody2D bottomBody))
        {
            bottomBody.mass = 0;
            bottomBody.bodyType = RigidbodyType2D.Kinematic;
        }

        if (rightCollider.TryGetComponent(out Rigidbody2D rightBody))
        {
            rightBody.mass = 0;
            rightBody.bodyType = RigidbodyType2D.Kinematic;
        }

        if (leftCollider.TryGetComponent(out Rigidbody2D leftBody))
        {
            leftBody.mass = 0;
            leftBody.bodyType = RigidbodyType2D.Kinematic;
        }

        topCollider.gameObject.AddComponent<EdgeController>();
        if (topCollider.TryGetComponent(out EdgeController topEdge))
        {
            topEdge.isTop = true;
        }

        bottomCollider.gameObject.AddComponent<EdgeController>();
        if (bottomCollider.TryGetComponent(out EdgeController bottomEdge))
        {
            bottomEdge.isBottom = true;
        }

        rightCollider.gameObject.AddComponent<EdgeController>();
        leftCollider.gameObject.AddComponent<EdgeController>();
        topCollider.parent = base.transform;
        bottomCollider.parent = base.transform;
        rightCollider.parent = base.transform;
        leftCollider.parent = base.transform;
        cameraPos = Camera.main.transform.position;
        screenSize.x = Vector2.Distance(Camera.main.ScreenToWorldPoint(new Vector2(0f, 0f)),
            Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, 0f))) * 0.5f;
        screenSize.y = Vector2.Distance(Camera.main.ScreenToWorldPoint(new Vector2(0f, 0f)),
            Camera.main.ScreenToWorldPoint(new Vector2(0f, Screen.height))) * 0.5f;
        rightCollider.localScale = new Vector3(colDepth, screenSize.y * 2f + offset, colDepth);
        Transform transform = rightCollider;
        float num = cameraPos.x + screenSize.x;
        Vector3 localScale = rightCollider.localScale;
        transform.position = new Vector3(num + localScale.x * 0.5f + 1f, cameraPos.y, zPosition);
        leftCollider.localScale = new Vector3(colDepth, screenSize.y * 2f + offset, colDepth);
        Transform transform2 = leftCollider;
        float num2 = cameraPos.x - screenSize.x;
        Vector3 localScale2 = leftCollider.localScale;
        transform2.position = new Vector3(num2 - localScale2.x * 0.5f - 1f, cameraPos.y, zPosition);
        topCollider.localScale = new Vector3(screenSize.x * 2f + offset, colDepth, colDepth);
        Transform transform3 = topCollider;
        float x = cameraPos.x;
        float num3 = cameraPos.y + screenSize.y;
        Vector3 localScale3 = topCollider.localScale;
        transform3.position = new Vector3(x, num3 + localScale3.y * 0.5f + 1f, zPosition);
        bottomCollider.localScale = new Vector3(screenSize.x * 2f + offset, colDepth, colDepth);
        Transform transform4 = bottomCollider;
        float x2 = cameraPos.x;
        float num4 = cameraPos.y - screenSize.y;
        Vector3 localScale4 = bottomCollider.localScale;
        transform4.position = new Vector3(x2, num4 - localScale4.y * 0.5f - 1f, zPosition);
        topCollider.GetComponent<BoxCollider2D>().isTrigger = true;
        bottomCollider.GetComponent<BoxCollider2D>().isTrigger = true;
        rightCollider.GetComponent<BoxCollider2D>().isTrigger = true;
        leftCollider.GetComponent<BoxCollider2D>().isTrigger = true;
    }
}