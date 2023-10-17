using UnityEngine;

public class BulletController : MonoBehaviour
{
	public float _Power;

	public GenEnemy genEnemy;

	private Rigidbody2D rigid;

	private void Awake()
	{
		//genEnemy = GameObject.FindGameObjectWithTag("GenEnemy").GetComponent<GenEnemy>();
		rigid = base.gameObject.GetComponent<Rigidbody2D>();
		rigid.isKinematic = true;
		base.enabled = false;
	}

	private void Update()
	{
		base.enabled = false;
	}

	private void OnEnable()
	{
		base.enabled = false;
	}

	private void OnDisable()
	{
	}
}
