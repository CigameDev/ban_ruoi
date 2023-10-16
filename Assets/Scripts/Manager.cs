using System.Collections.Generic;
using UnityEngine;
using System;

public class Manager : MonoBehaviour
{
	public static bool isShowVideo;

	public const string url = "https://play.google.com/store/apps/details?id=";

	public int UpgradeLevel = 1;
	
	public bool isEndGame;

	[Header("Ability Categories")]

	[SerializeField] private CategoryPowerUp powerUpCategory;

	[SerializeField] private WeaponEffectManager weaponEffectManager;

	private List<AbilityItem> listAbilities;

	private List<AbilityItem> threeAbilities = new();

	private List<AbilityItem> poolLow = new();

	private List<AbilityItem> poolMedium = new();

	private List<AbilityItem> poolHigh = new();

	private List<AbilityItem> poolHighest = new();

	private List<AbilityItem> selectedAbilities = new();

	private System.Random rand = new();
	
	private System.Random randomInPool = new();

	private List<AbilityItem> listAtkParterns = new();

	private List<int> cacheAbilities = new();

	public static Manager Instance
	{
		get;
		private set;
	}

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		Input.multiTouchEnabled = false;
		AudioListener.volume = PlayerPrefs.GetFloat("Audio");
		var abilities = Resources.Load<ListAbilities>("ListAbilities");
		if(abilities != null)
        {
			listAbilities = abilities.listAbilities.GetRange(10, abilities.listAbilities.Count - 10);
			listAtkParterns = abilities.listAbilities.GetRange(0, 10);

			poolLow = listAbilities.FindAll(a => a.piority == AbilityPiority.Low);
			poolMedium = listAbilities.FindAll(a => a.piority == AbilityPiority.Medium);
			poolHigh = listAbilities.FindAll(a => a.piority == AbilityPiority.High);
			poolHighest = listAbilities.FindAll(a => a.piority == AbilityPiority.Highest);
		}
	}

	public AbilityItem RandomAbility()
	{
		double low = 0.4f;
		double medium = 0.3f;
		double high = 0.2f;
		double highest = 0.1f;
		double min = 0;
		double max = 1f;

		List<AbilityItem> pool = new List<AbilityItem>();
		for (int i = 0; i < 1000; i++)
		{
			double randomNumber = rand.NextDouble() * (max - min) + min;

			if (randomNumber <= low)
			{
				Debug.Log("Low Pool");
				pool = poolLow;
				break;
			}

			else if (randomNumber <= low + medium)
			{
				Debug.Log("Medium Pool");
				pool = poolMedium;
				break;
			}

			else if (randomNumber <= low + medium + high)
			{
				Debug.Log("High Pool");
				pool = poolHigh;
				break;
			} else
			{
				Debug.Log("Highest Pool");
				pool = poolHighest;
				break;
			}
		}
		if (pool.Count <= 0) return RandomAbility();
		if (UpgradeLevel == 2) pool = listAtkParterns; // Get list atk parterns to random at level 2
		var randomItem = randomInPool.Next(0, pool.Count);
		// Check required
		var ability = pool[randomItem];
		
		CheckRequiredIds(ability);
		return pool[randomItem];
	}

	public List<AbilityItem> GetAbilitiesFromPool()
    {
		if(UpgradeLevel > 1)
        {
			threeAbilities.Add(listAbilities[4]);
			cacheAbilities.Add(listAbilities[15].id);
		}
		if(threeAbilities.Count < 3)
        {
			var ability = RandomAbility();
			var found = threeAbilities.Find(a => a.id == ability.id);
			var selected = selectedAbilities.FindAll(a => a.id == ability.id);
			if (cacheAbilities.Count > listAbilities.Count - 3 || cacheAbilities.Count > listAtkParterns.Count - 3) cacheAbilities.Clear();
			var checkCache = cacheAbilities.FindIndex(i => i == ability.id);
			if (found == null && !string.IsNullOrEmpty(ability.name.ToString()) && checkCache <= -1)
			{
				if (selected.Count == 0 || (ability.limit > 0 && ability.limit <= selected.Count))
                {
					threeAbilities.Add(ability);
					cacheAbilities.Add(ability.id);
				}
			}
			return GetAbilitiesFromPool();
		} else
        {
			return threeAbilities;
		}
    }

	private void CheckRequiredIds(AbilityItem ability)
    {
		var requiredIds = ability.requiredId;
		if (requiredIds.Length <= 0) return;
		bool found = false;

		for (var i = 0; i < requiredIds.Length; i++)
		{
			var selected = selectedAbilities.Find(a => a.id == requiredIds[i]);
			if (selected != null)
			{
				found = true;
				break;
			}
		}
		if (!found) RandomAbility();
	}

	public void ClearAbilitiesList() {
		threeAbilities.Clear();
		cacheAbilities.Clear();
	}

	public void UpdateSelectedAbilities(AbilityItem ability)
    {
		selectedAbilities.Add(ability);
		if (ability.atkPartern != PlaneAttackPartern.undefined) PlaneController.Instance.UpdateAtkPartern(ability.atkPartern);
		
		// check ability tag and move update piority
		var tag = ability.tag;
		var abilityCategory = ability.abilityTag;

        switch (abilityCategory)
        {
			case AbilityTags.PowerUp:
				powerUpCategory.ApplyAbility(ability);
				break;
			case AbilityTags.Blast:
				ApplyBlastEffect(ability);
				break;
        }

		if (string.IsNullOrEmpty(tag)) return;
		var piority = ability.piority;
		var abilities = listAbilities.FindAll(a => a.tag == tag);
		for(var i = 0; i < abilities.Count; i++)
        {
			abilities[i].piority += 1;
        }
		switch (piority)
        {
			case AbilityPiority.Low:
				poolLow = listAbilities.FindAll(a => a.piority == AbilityPiority.Low);
				poolMedium = listAbilities.FindAll(a => a.piority == AbilityPiority.Medium);
				break;
			case AbilityPiority.Medium:
				poolMedium = listAbilities.FindAll(a => a.piority == AbilityPiority.Medium);
				poolHigh = listAbilities.FindAll(a => a.piority == AbilityPiority.High);
				break;
			case AbilityPiority.High:
				poolHigh = listAbilities.FindAll(a => a.piority == AbilityPiority.High);
				poolHighest = listAbilities.FindAll(a => a.piority == AbilityPiority.Highest);
				break;
			case AbilityPiority.Highest:
				poolHigh = listAbilities.FindAll(a => a.piority == AbilityPiority.High);
				poolHighest = listAbilities.FindAll(a => a.piority == AbilityPiority.Highest);
				break;
        }
	}

	public List<AbilityItem> AvailableAbilities() {
		return threeAbilities;
	}

	public void UpdateLevel()
    {
		UpgradeLevel++;
    }

	public void ReRoll()
    {
		threeAbilities.Clear();
    }

	public List<AbilityItem> GetSelectedAbilities()
    {
		return selectedAbilities;
    }

	public void ApplyBlastEffect(AbilityItem ability)
    {
        switch (ability.id)
        {
			case 15:
				weaponEffectManager.ApplyBlastEffect(WeaponEffect.Radiant);
				break;
			case 16:
				weaponEffectManager.ApplyBlastEffect(WeaponEffect.Frozen);
				break;
			case 17:
				weaponEffectManager.ApplyBlastEffect(WeaponEffect.Corrosive);
				break;
			case 18:
				weaponEffectManager.ApplyBlastEffect(WeaponEffect.Shock);
				break;
		}
		
    }
}


