using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.Equipment;
using Unity.VisualScripting;
using UnityEngine;

namespace SpaceShip.Data
{
    [System.Serializable]
    public class PlaneData
    {
        public bool canShoot = false;
        public bool canController = false;
        public float currentHealth;
        public bool showHealth = false;

        public void SetStartGame()
        {
            showHealth = true;
            canShoot = true;
            canController = true;
        }

        public StatSO statSo;
        public List<StatModifier> statModifiers = new List<StatModifier>();

    }
}