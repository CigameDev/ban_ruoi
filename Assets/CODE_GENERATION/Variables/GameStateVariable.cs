using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class GameStateEvent : UnityEvent<GameStateModel> { }

	[CreateAssetMenu(
	    fileName = "GameStateVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "Game02/GameState",
	    order = 120)]
	public class GameStateVariable : BaseVariable<GameStateModel, GameStateEvent>
	{
		public void OnChangeState(GameState state)
		{
			Value.prevState = Value.curState;
			Value.curState = state;
			Raise();
		}

		public GameState GetPrevState() {
			return Value.prevState;
		}

		public GameState GetCurrentState()
        {
			return Value.curState;
        }

		public void ReturnPrevState()
        {
			var curState = Value.curState;
			Value.curState = Value.prevState;
			Value.prevState = curState;
        }

		public void SetPause(bool isPause)
        {
			Value.isPause = isPause;
        }

		public bool CheckIsPause()
        {
			return Value.isPause;
        }
	}
}