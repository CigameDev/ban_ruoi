using System;
using System.Collections;
using System.Collections.Generic;
using DigitalRuby.ThunderAndLightning;
using UnityEngine;

namespace SpaceShip.Core
{
    public class ThunderFxCtrlOneShot : ThunderFxCtrl
    {
        public LightningBoltScript lightningBoltScript;

        private void Awake()
        {
            lightningBoltScript.Camera = Camera.main;
        }

        protected override void Update()
        {
        }

        public override void Show(ISupplyPosition from, ISupplyPosition to)
        {
            _from = from;
            _to = to;
            isShow = true;
            ShotThunder(_from.GetPosition(), _to.GetPosition());
            // fxHolder.gameObject.SetActive(true);
            // _from.RegisterOnStopSupply(OnFromTargetStop);
            // _to.RegisterOnStopSupply(OnToTargetStop);
        }

        protected override void Clear()
        {
            isShow = false;
            Recycle();
        }

        // public int count = 1;
        public float duration = 0.25f;
        public int generations = 7;
        public float chaosFactor = 0.1402137f;
        public float trunkWidth = 0.04439f;//7.4f;
        public float intensity = 1.32f;
        public float glowIntensity = 0.6431912f;
        public float glowWidthMultiplier = 4f;
        public float forkedness = 0.5f;
        public float fadePercent = 0.1228404f;
        public float growthMultiplier = 0.05846765f;
        public void ShotThunder(Vector3 start, Vector3 end)
        {
            int count = 1;
            float delay = 0.0f;
            int seed = -1705000878;
            seed = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
            // Important, make sure this script is assigned properly, or you will get null ref exceptions.
            DigitalRuby.ThunderAndLightning.LightningBoltScript script = lightningBoltScript;
            System.Random r = new System.Random(seed);
            float singleDuration = Mathf.Max(1.0f / 30.0f, (duration / (float)count));
            System.Collections.Generic.List<LightningBoltParameters> paramList =
                new System.Collections.Generic.List<LightningBoltParameters>();
            while (count-- > 0)
            {
                DigitalRuby.ThunderAndLightning.LightningBoltParameters parameters =
                    new DigitalRuby.ThunderAndLightning.LightningBoltParameters
                    {
                        Start = start,
                        End = end,
                        Generations = generations,
                        LifeTime = (count == 1
                            ? singleDuration
                            : (singleDuration * (((float)r.NextDouble() * 0.4f) + 0.8f))),
                        Delay = delay,
                        ChaosFactor = chaosFactor,
                        ChaosFactorForks = chaosFactor,
                        TrunkWidth = trunkWidth,
                        GlowIntensity = glowIntensity,
                        GlowWidthMultiplier = glowWidthMultiplier,
                        Forkedness = forkedness,
                        Random = r,
                        FadePercent = fadePercent, // set to 0 to disable fade in / out
                        GrowthMultiplier = growthMultiplier
                    };
                paramList.Add(parameters);
                delay += (singleDuration * (((float)r.NextDouble() * 0.8f) + 0.4f));
            }

            script.CreateLightningBolts(paramList);
        }
    }
}