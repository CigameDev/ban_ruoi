using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
	public float Health = 50f;

	[Tooltip("Explosion Prefabs for Enemy")]
	public GameObject explosionFabs;

	private GameObject healthBar;

	private void Start()
	{
		healthBar = base.transform.GetChild(0).gameObject;
	}

	public void giveDamage(float dmg)
	{
		Vector3 localScale = healthBar.transform.localScale;
		float x = localScale.x;
		x -= Time.deltaTime * dmg / Health;
		if (x > 0f)
		{
			Transform transform = healthBar.transform;
			float x2 = x;
			Vector3 localScale2 = healthBar.transform.localScale;
			transform.localScale = new Vector2(x2, localScale2.y);
		}
		else
		{
			base.gameObject.SetActive(value: false);
			GameObject gameObject = UnityEngine.Object.Instantiate(explosionFabs, base.transform.position, Quaternion.identity);
			Transform transform2 = healthBar.transform;
			Vector3 localScale3 = healthBar.transform.localScale;
			transform2.localScale = new Vector2(1f, localScale3.y);
		}
	}
}
