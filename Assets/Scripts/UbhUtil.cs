using System.Collections;
using UnityEngine;

public static class UbhUtil
{
	public enum AXIS
	{
		X_AND_Y,
		X_AND_Z
	}

	public static bool IsMobilePlatform()
	{
		return true;
	}

	public static IEnumerator WaitForSeconds(float waitTime)
	{
		float elapsedTime = 0f;
		while (elapsedTime < waitTime)
		{
			elapsedTime += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
			yield return 0;
		}
	}

	public static Transform GetTransformFromTagName(string tagName)
	{
		if (string.IsNullOrEmpty(tagName))
		{
			return null;
		}
		GameObject gameObject = GameObject.FindWithTag(tagName);
		if (gameObject == null)
		{
			return null;
		}
		return gameObject.transform;
	}

	public static float GetShiftedAngle(int wayIndex, float baseAngle, float betweenAngle)
	{
		return (wayIndex % 2 != 0) ? (baseAngle + betweenAngle * Mathf.Ceil((float)wayIndex / 2f)) : (baseAngle - betweenAngle * (float)wayIndex / 2f);
	}

	public static float GetShiftedAngleLeft(int wayIndex, float baseAngle, float betweenAngle)
	{
		return baseAngle + betweenAngle * Mathf.Ceil((float)wayIndex / 2f);
	}

	public static float GetShiftedAngleRight(int wayIndex, float baseAngle, float betweenAngle)
	{
		return baseAngle - betweenAngle * Mathf.Ceil((float)wayIndex / 2f);
	}

	public static float Get360Angle(float angle)
	{
		while (angle < 0f)
		{
			angle += 360f;
		}
		while (360f < angle)
		{
			angle -= 360f;
		}
		return angle;
	}

	public static float GetAngleFromTwoPosition(Transform fromTrans, Transform toTrans, AXIS axisMove)
	{
		switch (axisMove)
		{
		case AXIS.X_AND_Y:
			return GetZangleFromTwoPosition(fromTrans, toTrans);
		case AXIS.X_AND_Z:
			return GetYangleFromTwoPosition(fromTrans, toTrans);
		default:
			return 0f;
		}
	}
	
	public static float GetAngleFromTwoPosition(Vector3 fromPos, Vector3 toPos, AXIS axisMove)
	{
		switch (axisMove)
		{
			case AXIS.X_AND_Y:
				return GetZangleFromTwoPosition(fromPos, toPos);
			case AXIS.X_AND_Z:
				return GetYangleFromTwoPosition(fromPos, toPos);
			default:
				return 0f;
		}
	}

	private static float GetZangleFromTwoPosition(Transform fromTrans, Transform toTrans)
	{
		if (fromTrans == null || toTrans == null)
		{
			return 0f;
		}
		Vector3 position = toTrans.position;
		float x = position.x;
		Vector3 position2 = fromTrans.position;
		float y = x - position2.x;
		Vector3 position3 = toTrans.position;
		float y2 = position3.y;
		Vector3 position4 = fromTrans.position;
		float x2 = y2 - position4.y;
		float angle = Mathf.Atan2(y, x2) * 57.29578f;
		return 0f - Get360Angle(angle);
	}
	
	private static float GetZangleFromTwoPosition(Vector3 fromPos, Vector3 toPos)
	{
		Vector3 position = toPos;
		float x = position.x;
		Vector3 position2 = fromPos;
		float y = x - position2.x;
		Vector3 position3 = toPos;
		float y2 = position3.y;
		Vector3 position4 = fromPos;
		float x2 = y2 - position4.y;
		float angle = Mathf.Atan2(y, x2) * 57.29578f;
		return 0f - Get360Angle(angle);
	}

	private static float GetYangleFromTwoPosition(Transform fromTrans, Transform toTrans)
	{
		if (fromTrans == null || toTrans == null)
		{
			return 0f;
		}
		Vector3 position = toTrans.position;
		float x = position.x;
		Vector3 position2 = fromTrans.position;
		float y = x - position2.x;
		Vector3 position3 = toTrans.position;
		float z = position3.z;
		Vector3 position4 = fromTrans.position;
		float x2 = z - position4.z;
		float angle = Mathf.Atan2(y, x2) * 57.29578f;
		return 0f - Get360Angle(angle);
	}
	
	
	private static float GetYangleFromTwoPosition(Vector3 fromPos, Vector3 toPos)
	{
		Vector3 position = toPos;
		float x = position.x;
		Vector3 position2 = fromPos;
		float y = x - position2.x;
		Vector3 position3 = toPos;
		float z = position3.z;
		Vector3 position4 = fromPos;
		float x2 = z - position4.z;
		float angle = Mathf.Atan2(y, x2) * 57.29578f;
		return 0f - Get360Angle(angle);
	}

	public static T FindInParents<T>(GameObject go) where T : Component
	{
		if (go == null) return null;
		var comp = go.GetComponent<T>();

		if (comp != null) return comp;

		var t = go.transform.parent;
		while (t != null && comp == null)
		{
			comp = t.gameObject.GetComponent<T>();
			t = t.parent;
		}

		return comp;
	}
}
