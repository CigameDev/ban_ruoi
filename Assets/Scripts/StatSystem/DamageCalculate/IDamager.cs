using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDamager
{
    public CharacterStatComponent GetOwner();

    public void SetOwner(CharacterStatComponent characterStatComponent);
}
