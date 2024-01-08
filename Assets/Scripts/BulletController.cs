using UnityEngine;

public class BulletController : MonoBehaviour
{
	public float _Power;

	public float dmgMultiple;

	public GenEnemy genEnemy;

	public CharacterStat damage;

	private Rigidbody2D rigid;

	private void Awake()
	{
		//genEnemy = GameObject.FindGameObjectWithTag("GenEnemy").GetComponent<GenEnemy>();
		/*rigid = base.gameObject.GetComponent<Rigidbody2D>();
		rigid.isKinematic = true;*/
		base.enabled = false;
	}

    private void Start()
    {
		_Power = Manager.Instance.GetBaseDamage();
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
