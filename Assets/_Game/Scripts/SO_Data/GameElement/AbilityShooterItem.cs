using System.Collections;
using System.Collections.Generic;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.SO_Data
{
	
	[CreateAssetMenu(menuName = "Game Item SO/AbilityShooterItem", fileName = "AbilityShooterItem.asset")]
	public class AbilityShooterItem : BaseItem
	{
        public string Label => abilityShooterController?.prefabAbility != null
            ? (idAbility + " " + abilityShooterController.prefabAbility.name)
            : "Undefined";

        public int idAbility;
        public bool isAttackPattern;
        [SerializeReference] public AbilityShooterController abilityShooterController;
	}
	
}