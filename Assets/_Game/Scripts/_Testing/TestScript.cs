using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip._Testing
{
	
	public class TestScript : MonoBehaviour
	{
		public CategoryItem categoryItem;
	    // Start is called before the first frame update
	    void Start()
	    {
	        
	    }
	
	    // Update is called once per frame
	    void Update()
	    {
	        
	    }

	    [SerializeReference]
	    public PackageReward reward;

	    [SerializeReference]
	    public PackageReward resultReward;

	    [Button]
	    public void TestReward()
	    {
		    resultReward = (PackageReward)reward.Clone();
		    resultReward.ExtractRewards();
	    }
	}
	
}