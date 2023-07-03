using UnityEngine;

[RequireComponent(typeof(UbhSpaceship))]
public class UbhEnemy : UbhMonoBehaviour
{
	public const string NAME_PLAYER = "Player";

	public const string NAME_PLAYER_BULLET = "PlayerBullet";

	private const string ANIM_DAMAGE_TRIGGER = "Damage";

	[SerializeField]
	private int _Hp = 1;

	[SerializeField]
	private int _Point = 100;

	[SerializeField]
	private bool _UseStop;

	[SerializeField]
	private float _StopPoint = 2f;

	private UbhSpaceship _Spaceship;

	private void Start()
	{
		_Spaceship = GetComponent<UbhSpaceship>();
		Move(base.transform.up.normalized * -1f);
	}

	private void FixedUpdate()
	{
		if (_UseStop)
		{
			Vector3 position = base.transform.position;
			if (position.y < _StopPoint)
			{
				base.rigidbody2D.velocity = Vector2.zero;
				_UseStop = false;
			}
		}
	}

	public void Move(Vector2 direction)
	{
		base.rigidbody2D.velocity = direction * _Spaceship._Speed;
	}

	private void OnTriggerEnter2D(Collider2D c)
	{
		if (c.name.Contains("PlayerBullet"))
		{
			UbhSimpleBullet component = c.transform.parent.GetComponent<UbhSimpleBullet>();
			UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(c.transform.parent.gameObject);
			_Hp -= component._Power;
			if (_Hp <= 0)
			{
				Object.FindObjectOfType<UbhScore>().AddPoint(_Point);
				_Spaceship.Explosion();
				UnityEngine.Object.Destroy(base.gameObject);
			}
			else
			{
				_Spaceship.GetAnimator().SetTrigger("Damage");
			}
		}
	}
}
