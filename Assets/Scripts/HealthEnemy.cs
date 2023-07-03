using UnityEngine;
using UnityEngine.UI;

public class HealthEnemy : MonoBehaviour
{
	public GameObject genEnemy;

	private Image healthbar;

	private float maxHp;

	private void Awake()
	{
		healthbar = GetComponent<Image>();
	}

	private void Update()
	{
		BossController componentInChildren = genEnemy.GetComponentInChildren<BossController>();
		if (componentInChildren != null)
		{
			if (!componentInChildren.tag.Equals("Boss2") && !componentInChildren.tag.Equals("Boss8"))
			{
				Transform parent = base.transform.parent;
				Vector3 position = componentInChildren.transform.position;
				float x = position.x;
				Vector3 position2 = componentInChildren.transform.position;
				parent.position = (Vector2)new Vector3(x, position2.y + 0.5f, 0f);
				Vector2 v = base.transform.parent.localPosition;
				base.transform.parent.localPosition = v;
				healthbar.fillAmount = componentInChildren.hp / componentInChildren._Hp;
			}
			else
			{
				base.transform.parent.position = Camera.main.WorldToScreenPoint(new Vector3(1000f, 1000f, 0f));
				healthbar.fillAmount = 1f;
			}
		}
		else
		{
			base.transform.parent.position = Camera.main.WorldToScreenPoint(new Vector3(1000f, 1000f, 0f));
			healthbar.fillAmount = 1f;
		}
	}
}
