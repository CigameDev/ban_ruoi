using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace SpaceShip.Core
{
	
	public class FrozenTimeline : MonoBehaviour
	{
		public DamageEffectManager damageEffectManager;
		public List<PlayableDirector> listDirectors;
		// Start is called before the first frame update
		void Start()
	    {
	        
	    }

		private void OnEnable()
		{
			if (damageEffectManager != null && damageEffectManager.enabled)
			{
				damageEffectManager.actionOnFrozen += Frozen;
				damageEffectManager.actionOnUnFrozen += UnFrozen;
			}
			
		}

        private void Frozen(CharacterStatComponent characterStatComponent, Vector3 position)
        {
            foreach(PlayableDirector director in listDirectors)
            {
				director.Pause();
            }
        }

        private void OnDisable()
		{
		
			if (damageEffectManager != null && damageEffectManager.enabled)
			{
				damageEffectManager.actionOnFrozen -= Frozen;
				damageEffectManager.actionOnUnFrozen -= UnFrozen;
			}
			
		}

        private void UnFrozen(CharacterStatComponent characterStatComponent)
        {
			foreach (PlayableDirector director in listDirectors)
			{
				director.Play();
			}
		}
    }
	
}