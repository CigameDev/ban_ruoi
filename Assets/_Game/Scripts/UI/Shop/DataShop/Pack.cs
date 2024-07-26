using Sirenix.OdinInspector;
using SpaceShip.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.UI
{
	[System.Serializable]
	public class Pack
	{
        public string idPack;
        public string packName;
        [SerializeReference]
        public IReward rewards;
        [SerializeReference]
        public IRequirement requirement;
    }

    [System.Serializable]
    public class ListPack
    {
        public List<Pack> packs;
    }
}