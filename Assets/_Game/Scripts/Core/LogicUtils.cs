using EazyEngine.UI;
using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace SpaceShip.Core
{
    public static class LogicUtils
    {

        public static string ToStringI2(this string key)
        {
            return I2.Loc.LocalizationManager.GetTranslation(key);
        }
        public static void Show(this GameObject go,bool isShow)
        {
            if (go.TryGetComponent<UIElement>(out var uiElement))
            {
                if (isShow)
                {
                    uiElement.show();
                }
                else
                {   
                    uiElement.close();
                }
            }
            else
            {
                go.SetActive(isShow);
            }
        }
        public static string GetGameObjectPath(GameObject obj)
        {
            string path = "/" + obj.name;
            while (obj.transform.parent != null)
            {
                obj = obj.transform.parent.gameObject;
                path = "/" + obj.name + path;
            }

            return path;
        }

        public static CharacterStatComponent GetCompStats(this GameObject gameObject)
        {
            return gameObject.GetComponent<CharacterStatComponentAgent>() ??
                   gameObject.GetComponent<CharacterStatComponent>();
        }
        public static void SetParentKeepScale(this Transform transform, Transform parent)
        {
            // Vector3 currentGlobalScale = transform.lossyScale;
            var originScale = transform.localScale;

            transform.SetParent(parent);

            if (parent == null)
            {
                transform.localScale = originScale;
            }
            else
            {
                // var targetScale = transform.lossyScale;
                // var localScale = transform.localScale;
                // // localScale = new Vector3(
                // // 	localScale.x * targetScale.x,
                // // 	localScale.y * targetScale.y,
                // // 	localScale.z * targetScale.z
                // // );
                // localScale = new Vector3(
                // 	localScale.x * targetScale.x,
                // 	localScale.y * targetScale.y,
                // 	localScale.z * targetScale.z
                // );
                transform.localScale = originScale;
            }
        }

        public static Vector2 FindRandomPosInsideCircleClampScreenSize(
            Vector2 centerPos,
            float radius,
            Vector2 offsetScreen
        )
        {
            var camSize = Camera.main.orthographicSize;
            var dimHeightHalf = camSize;
            var dimWidthHalf = Camera.main.aspect * dimHeightHalf;

            //clamp x by screen size
            var minX = Mathf.Max(-dimWidthHalf + offsetScreen.x, centerPos.x - radius);
            var maxX = Mathf.Min(dimWidthHalf - offsetScreen.x, centerPos.x + radius);
            var posX = minX + Random.Range(0f, 1f) * (maxX - minX);
            var r2 = Mathf.Pow(radius, 2);
            //distance pos x to player center
            var pureX = Mathf.Abs(centerPos.x - posX);
            //calculate range y by radius
            var maxY = Mathf.Sqrt(r2 - Mathf.Pow(pureX, 2));
            var minY = -maxY;

            //clamp y by screen height
            minY = Mathf.Max(-dimHeightHalf + offsetScreen.y, centerPos.y + minY);
            maxY = Mathf.Min(dimHeightHalf - offsetScreen.y, centerPos.y + maxY);

            //random y 
            var posY = minY + Random.Range(0f, 1f) * (maxY - minY);
            // Debug.Log($"FindAimPos2 {r2}/{pureX}/{minY}/{maxY}/{posX}/{posY}");
            return new Vector2(posX, posY);
        }

        public static CharacterStatComponentAgent AddBuffStat(GameObject gameObject, ValueModified valueModified,
            StatType statType, object source)
        {
            var iDamager = gameObject.GetComponent<IDamager>();
            if (iDamager != null)
            {
                var statHolder = gameObject.GetOrAddComponent<CharacterStatComponentAgent>();
                statHolder.AddStatModified(valueModified.GetValue(statType, source));
                return statHolder;
            }

            return null;
        }

        public static GameObject[] FindChildObjectsByNameStartsWith(Transform parent, string nameStartsWith)
        {
            // List to store matching child objects
            List<GameObject> matchingChildren = new List<GameObject>();

            // Iterate through each child of the parent transform
            foreach (Transform child in parent)
            {
                // Check if the child's name starts with the specified string
                if (child.name.StartsWith(nameStartsWith))
                {
                    // Add the matching child to the list
                    matchingChildren.Add(child.gameObject);
                }

                // Recursively call the function for nested children
                GameObject[] nestedMatchingChildren = FindChildObjectsByNameStartsWith(child, nameStartsWith);

                // Add nested matching children to the list
                matchingChildren.AddRange(nestedMatchingChildren);
            }

            // Convert the list to an array and return it
            return matchingChildren.ToArray();
        }

        public static ModifiedType GetModType(string config)
        {
            switch (config)
            {
                default: return ModifiedType.PercentMulti;
                case "perMulti": return ModifiedType.PercentMulti;
                case "fixed": return ModifiedType.Fixed;
                case "f": return ModifiedType.Fixed;
                case "perAdd": return ModifiedType.PercentAdd;
                case "multi": return ModifiedType.Multi;
                case "fAdd": return ModifiedType.FlatAdd;
            }
        }

        public static float GetValueByModType(string config, ModifiedType modType)
        {
            switch (modType)
            {
                default: return Convert.ToSingle(config);
                case ModifiedType.PercentMulti:
                    return Mathf.Abs(Convert.ToSingle(config)) < 1f
                        ? (1f + Convert.ToSingle(config))
                        : Convert.ToSingle(config);
                case ModifiedType.Fixed: return Convert.ToSingle(config);
                case ModifiedType.PercentAdd: return Convert.ToSingle(config);
                case ModifiedType.Multi: return Convert.ToSingle(config);
                case ModifiedType.FlatAdd: return Convert.ToSingle(config);
            }
        }
        
        // Method to convert string to enum
        public static class EnumUtils
        {
            public static bool TryConvertStringToEnum<TEnum>(string value, out TEnum result) where TEnum : struct
            {
                return Enum.TryParse(value, true, out result);
            }
        }

        public static int GetPriorityInConfig(string[] infoConfigs,int defValue = 0 )
        {
            if (infoConfigs == null || infoConfigs.Length <= 2) return defValue;
            return Convert.ToInt32(infoConfigs[2]);
        }
        
        public static List<IReward> ExtractRewards(List<IReward> rewardReceive, List<IReward> rewardExtract)
        {
            foreach (var reward in rewardExtract)
            {
                var rewardClone = reward.Clone();
                switch (rewardClone)
                {
                    case MultiReward multi:
                        var extract = multi.ExtractRewards();
                        foreach (var extractInfo in extract)
                        {
                            ExtractRewards(rewardReceive, extractInfo);
                        }

                        break;
                    default:
                        rewardReceive.Add(rewardClone);
                        break;
                }
            }

            return rewardReceive;
        }
		
        public static List<IReward> ExtractRewards(List<IReward> rewardReceive, IReward reward)
        {
            switch (reward)
            {
                case MultiReward multi:
                    var extract = multi.ExtractRewards();
                    foreach (var extractInfo in extract)
                    {
                        ExtractRewards(rewardReceive, extractInfo);
                    }

                    break;
                default:
                    rewardReceive.Add(reward);
                    break;
            }

            return rewardReceive;
        }

        public static List<IReward> GetRewardExtracts(List<IReward> iRewards)
        {
            List<IReward> result = new();

            foreach (IReward reward in iRewards)
            {
                if (reward is PackageReward packageReward)
                {
                    result.AddRange(packageReward.ExtractRewards());
                }
                else if (reward is ListReward listReward)
                {
                    foreach (var r in listReward.rewards)
                    {
                        if (r is PackageReward nestedPackageReward)
                        {
                            result.AddRange(nestedPackageReward.ExtractRewards());
                        }
                        else
                        {
                            result.Add(r);
                        }
                    }
                }
                else
                {
                    result.Add(reward);
                }
            }
            return result;
        }
    }
}