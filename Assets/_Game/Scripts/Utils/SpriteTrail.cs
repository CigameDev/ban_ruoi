using DG.Tweening;
using UnityEngine;


namespace SpaceShip.Utils
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteTrail : MonoBehaviour
    {
    // Internal Settings
		const HideFlags GhostHideFlags = HideFlags.HideInHierarchy;

		[Header("Animation")]
		public bool ghostingEnabled = true;
		[Tooltip("The time between invididual ghost pieces being spawned.")]
		[UnityEngine.Serialization.FormerlySerializedAs("spawnRate")]
		public float spawnInterval = 1f / 30f;
		[Tooltip("Maximum number of ghosts that can exist at a time. If the fade speed is not fast enough, the oldest ghost will immediately disappear to enforce the maximum number.")]
		public int maximumGhosts = 10;
		public float fadeDuration = 0.5f;

		[Header("Rendering")]
		public Material ghostMaterial;
		public Color32 color = new Color32(0xFF, 0xFF, 0xFF, 0x00); // default for additive.


		[Header("Sorting")]
		public bool sortWithDistanceOnly;
		public float zOffset = 0f;

		float nextSpawnTime;
		SpriteRenderer[] pool;
		int poolIndex = 0;
		SpriteRenderer spriteRenderer;

		protected Material cacheMaterial;

		public bool GhostingEnabled
		{
			get => ghostingEnabled;
			set => ghostingEnabled = value;
		}

		void Start () {
			Initialize(false);
		}

		public void Initialize (bool overwrite) {
			if (pool == null || overwrite)
			{
				spriteRenderer = GetComponent<SpriteRenderer>();
				if (ghostMaterial == null)
					ghostMaterial = spriteRenderer.sharedMaterial;
				cacheMaterial = new Material(ghostMaterial);
	
				nextSpawnTime = Time.time + spawnInterval;
				pool = new SpriteRenderer[maximumGhosts];
				for (int i = 0; i < maximumGhosts; i++) {
					GameObject go = new GameObject(gameObject.name + " Ghost", typeof(SpriteRenderer));
					pool[i] = go.GetComponent<SpriteRenderer>();
					go.SetActive(false);
					go.hideFlags = GhostHideFlags;
				}


			}
		}



		void Update () {
			if (!GhostingEnabled || poolIndex >= pool.Length)
				return;

			if (Time.time >= nextSpawnTime) {
				GameObject go = pool[poolIndex].gameObject;
				var goTransform = go.transform;
				goTransform.parent = transform;
				var spriteRendered = go.GetComponent<SpriteRenderer>();
				spriteRendered.sprite = spriteRenderer.sprite;
				spriteRendered.material = cacheMaterial;
				spriteRendered.color = color;
				spriteRendered.sortingLayerID = spriteRenderer.sortingLayerID;
				spriteRendered.sortingOrder = (sortWithDistanceOnly) ? spriteRenderer.sortingOrder : spriteRenderer.sortingOrder - 1;
				goTransform.localPosition = new Vector3(0f, 0f, zOffset);
				goTransform.localRotation = Quaternion.identity;
				goTransform.localScale = Vector3.one;
				DOTween.Kill(spriteRendered);
				spriteRendered.DOFade(0, fadeDuration).SetId(spriteRendered);
				goTransform.parent = null;
				go.gameObject.SetActive(true);
				poolIndex++;

				if (poolIndex == pool.Length)
					poolIndex = 0;

				nextSpawnTime = Time.time + spawnInterval;
			}
		}

		void OnDestroy()
		{
			if (pool != null)
			{
				for (int i = 0; i < maximumGhosts; i++)
					if (pool[i] != null)
						Destroy(pool[i].gameObject);
			}

			Destroy(cacheMaterial);
		}


    } 
}

