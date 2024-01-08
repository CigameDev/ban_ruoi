using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICharacter
{
    public CharacterStatComponent GetCharacterStats();

    // Update is called once per frame
    public HealthManager GetHealthManager();
}
