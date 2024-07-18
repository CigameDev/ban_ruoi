using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScaleChangeOverTime : MonoBehaviour
{
	public float totalTime;
	public float endScale;
	public float speed;
	public Vector3 originalScale;
	private float startScale;
    private Vector3 baseLocalScale;
	private IEnumerator scaleCoroutine; 
    // Start is called before the first frame update
    void Start()
    {
		ResetScale();
	}

    private void OnEnable()
    {
		ResetScale();
	}

    private void OnDisable()
    {
		StopCoroutine(scaleCoroutine);
	}

	private void ResetScale()
    {
		base.transform.localScale = originalScale;
		baseLocalScale = base.transform.localScale;
		scaleCoroutine = ScaleCoroutine();
		if (scaleCoroutine == null) scaleCoroutine = ScaleCoroutine();
		StopCoroutine(scaleCoroutine);
		StartCoroutine(scaleCoroutine);
	}

    public IEnumerator ScaleCoroutine()
	{
		float selfTimeCount = 0;

		var baseScale = 1f;
		startScale = 1f;
		base.transform.localScale = baseLocalScale;
		while (gameObject.activeSelf)
		{
			if (selfTimeCount < totalTime)
			{
				baseScale += (endScale - startScale) * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime / totalTime;
				Debug.Log($"baseScale {baseScale}");
				base.transform.localScale = baseLocalScale * baseScale;

			}

			yield return 0;
			selfTimeCount += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
		}
	}
}
