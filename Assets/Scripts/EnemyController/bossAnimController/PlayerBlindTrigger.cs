using ScriptableObjectArchitecture;
using UnityEngine;

public class PlayerBlindTrigger : MonoBehaviour
{
    [SerializeField] GameEvent eventBlindPlayer;

    public void RaiseEventBlindPlayer()//Inspector
    {
        eventBlindPlayer?.Raise();
    }
}
