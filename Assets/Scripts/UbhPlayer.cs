using System.Collections;
using UnityEngine;

[RequireComponent(typeof(UbhSpaceship))]
public class UbhPlayer : UbhMonoBehaviour
{
	public const string NAME_ENEMY_BULLET = "EnemyBullet";

	public const string NAME_ENEMY = "Enemy";

	private const string AXIS_HORIZONTAL = "Horizontal";

	private const string AXIS_VERTICAL = "Vertical";

	private readonly Vector2 VIEW_PORT_LEFT_BOTTOM = new Vector2(0f, 0f);

	private readonly Vector2 VIEW_PORT_RIGHT_TOP = new Vector2(1f, 1f);

	[SerializeField]
	private GameObject _BulletPrefab;

	[SerializeField]
	private float _ShotDelay;

	[SerializeField]
	private UbhUtil.AXIS _UseAxis;

	private UbhSpaceship _Spaceship;

	private UbhManager _Manager;

	private Transform _BackgroundTransform;

	private bool _IsTouch;

	private float _LastXpos;

	private float _LastYpos;

	private Vector2 _TempVector2 = Vector2.zero;

	private AudioSource _AudioShot;

	private IEnumerator Start()
	{
		_Spaceship = GetComponent<UbhSpaceship>();
		_Manager = Object.FindObjectOfType<UbhManager>();
		_BackgroundTransform = Object.FindObjectOfType<UbhBackground>().transform;
		_AudioShot = GetComponent<AudioSource>();
		while (true)
		{
			Shot();
			yield return new WaitForSeconds(_ShotDelay);
		}
	}

	private void Update()
	{
		if (UbhUtil.IsMobilePlatform())
		{
			TouchMove();
		}
		else
		{
			KeyMove();
		}
	}

	private void KeyMove()
	{
		_TempVector2.x = UnityEngine.Input.GetAxisRaw("Horizontal");
		_TempVector2.y = UnityEngine.Input.GetAxisRaw("Vertical");
		Move(_TempVector2.normalized);
	}

	private void TouchMove()
	{
		float num = 0f;
		float num2 = 0f;
		if (Input.GetMouseButtonDown(0))
		{
			_IsTouch = true;
			Vector3 vector = Camera.main.ScreenToWorldPoint(UnityEngine.Input.mousePosition);
			num = vector.x;
			num2 = vector.y;
		}
		else if (Input.GetMouseButton(0))
		{
			Vector3 vector2 = Camera.main.ScreenToWorldPoint(UnityEngine.Input.mousePosition);
			num = vector2.x;
			num2 = vector2.y;
			if (_IsTouch)
			{
				_TempVector2.x = (num - _LastXpos) * 10f;
				_TempVector2.y = (num2 - _LastYpos) * 10f;
				Move(_TempVector2.normalized);
			}
		}
		else if (Input.GetMouseButtonUp(0))
		{
			_IsTouch = false;
		}
		_LastXpos = num;
		_LastYpos = num2;
	}

	private void Move(Vector2 direction)
	{
		Vector2 vector;
		Vector2 vector2;
		if (_Manager != null && _Manager._ScaleToFit)
		{
			vector = Camera.main.ViewportToWorldPoint(VIEW_PORT_LEFT_BOTTOM);
			vector2 = Camera.main.ViewportToWorldPoint(VIEW_PORT_RIGHT_TOP);
		}
		else
		{
			Vector2 a = _BackgroundTransform.localScale;
			vector = a * -0.5f;
			vector2 = a * 0.5f;
		}
		Vector2 vector3 = base.transform.position;
		if (_UseAxis == UbhUtil.AXIS.X_AND_Z)
		{
			Vector3 position = base.transform.position;
			vector3.y = position.z;
		}
		vector3 += direction * _Spaceship._Speed * Time.deltaTime;
		vector3.x = Mathf.Clamp(vector3.x, vector.x, vector2.x);
		vector3.y = Mathf.Clamp(vector3.y, vector.y, vector2.y);
		if (_UseAxis == UbhUtil.AXIS.X_AND_Z)
		{
			Transform transform = base.transform;
			float x = vector3.x;
			Vector3 position2 = base.transform.position;
			transform.SetPosition(x, position2.y, vector3.y);
		}
		else
		{
			base.transform.position = vector3;
		}
	}

	private void Shot()
	{
		if (_BulletPrefab != null)
		{
			UbhSingletonMonoBehavior<UbhObjectPool>.Instance.GetGameObject(_BulletPrefab, base.transform.position, base.transform.rotation);
			if (_AudioShot != null)
			{
				_AudioShot.Play();
			}
		}
	}

	private void OnTriggerEnter2D(Collider2D c)
	{
		HitCheck(c.transform);
	}

	private void OnTriggerEnter(Collider c)
	{
		HitCheck(c.transform);
	}

	private void HitCheck(Transform colTrans)
	{
		string name = colTrans.name;
		if (name.Contains("EnemyBullet"))
		{
			UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(colTrans.parent.gameObject);
		}
		if (name.Contains("Enemy"))
		{
			UbhManager ubhManager = Object.FindObjectOfType<UbhManager>();
			if (ubhManager != null)
			{
				ubhManager.GameOver();
			}
			_Spaceship.Explosion();
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
