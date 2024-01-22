using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[System.Serializable]
public class DoubleValueLevel
{
    public double baseUnit;
    [SerializeReference] public IProgressLevel progressLevel;
    public float Factor { get; set; }

    public double GetValueLevel(int level)
    {
        return progressLevel != null ? progressLevel.GetValueAtLevel(baseUnit, level) : baseUnit;
    }

    public static implicit operator DoubleValueLevel(float a) => new DoubleValueLevel()
    {
        baseUnit = a
    };
}

public interface IProgressLevel
{
    double GetValueAtLevel(double baseUnit, int level);
    public string GetStringExtraAtLevel(double baseUnit, int level);
}

[System.Serializable]
public struct ConfigUnitLevel
{
    public ConfigUnitLevel(int from, double valueLevel)
    {
        fromLevel = from;
        value = valueLevel;
    }

    public int fromLevel;
    public double value;
}

[System.Serializable]
public class AddictiveLevel : IProgressLevel
{
    public ConfigUnitLevel[] extraEachLevel = new ConfigUnitLevel[] { new ConfigUnitLevel(2, 1) };

    public double GetValueAtLevel(double baseUnit, int level)
    {
        double valueExtra = 0;
        for (int i = 0; i < extraEachLevel.Length; ++i)
        {
            var configExtra = extraEachLevel[i];
            if (configExtra.fromLevel <= level)
            {
                var countExtra =
                    (i < extraEachLevel.Length - 1 && level >= extraEachLevel[i + 1].fromLevel
                        ? extraEachLevel[i + 1].fromLevel - 1
                        : level) -
                    extraEachLevel[i].fromLevel;
                valueExtra += (countExtra + 1) * configExtra.value;
            }
        }

        return baseUnit + valueExtra;
    }

    public string GetStringExtraAtLevel(double baseUnit, int level)
    {
        double valueExtra = 0;
        foreach (var extra in extraEachLevel)
        {
            if (level < extra.fromLevel)
            {
                break;
            }

            valueExtra = extra.value;
        }

        return $"+{valueExtra}";
    }
}