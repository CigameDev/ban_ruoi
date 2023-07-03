using System;
using UnityEngine;

public static class UbhTransformExtention
{
	private static Vector3 _TempV3A = Vector3.zero;

	private static Vector3 _TempV3B = Vector3.zero;

	private static Vector2 _TempV2 = Vector2.zero;

	public static Vector2 GetLocalPositionVector2XY(this Transform transform)
	{
		Vector3 localPosition = transform.localPosition;
		_TempV2.x = localPosition.x;
		Vector3 localPosition2 = transform.localPosition;
		_TempV2.y = localPosition2.y;
		return _TempV2;
	}

	public static Vector2 GetPositionVector2XY(this Transform transform)
	{
		Vector3 position = transform.position;
		_TempV2.x = position.x;
		Vector3 position2 = transform.position;
		_TempV2.y = position2.y;
		return _TempV2;
	}

	public static void ResetTransform(this Transform transform, bool worldSpace = false)
	{
		transform.ResetPosition(worldSpace);
		transform.ResetRotation(worldSpace);
		transform.ResetLocalScale();
	}

	public static void ResetPosition(this Transform transform, bool worldSpace = false)
	{
		if (worldSpace)
		{
			transform.position = Vector3.zero;
		}
		else
		{
			transform.localPosition = Vector3.zero;
		}
	}

	public static void ResetRotation(this Transform transform, bool worldSpace = false)
	{
		if (worldSpace)
		{
			transform.rotation = Quaternion.identity;
		}
		else
		{
			transform.localRotation = Quaternion.identity;
		}
	}

	public static void ResetLocalScale(this Transform transform)
	{
		transform.localScale = Vector3.one;
	}

	public static void SetPosition(this Transform transform, float x, float y, float z)
	{
		_TempV3A.Set(x, y, z);
		transform.position = _TempV3A;
	}

	public static void SetPosition(this Transform transform, float x, float y)
	{
		Vector3 position = transform.position;
		transform.SetPosition(x, y, position.z);
	}

	public static void SetPositionX(this Transform transform, float x)
	{
		Vector3 position = transform.position;
		float y = position.y;
		Vector3 position2 = transform.position;
		transform.SetPosition(x, y, position2.z);
	}

	public static void SetPositionY(this Transform transform, float y)
	{
		Vector3 position = transform.position;
		float x = position.x;
		Vector3 position2 = transform.position;
		transform.SetPosition(x, y, position2.z);
	}

	public static void SetPositionZ(this Transform transform, float z)
	{
		Vector3 position = transform.position;
		float x = position.x;
		Vector3 position2 = transform.position;
		transform.SetPosition(x, position2.y, z);
	}

	public static void SetLocalPosition(this Transform transform, float x, float y, float z)
	{
		_TempV3A.Set(x, y, z);
		transform.localPosition = _TempV3A;
	}

	public static void SetLocalPosition(this Transform transform, float x, float y)
	{
		Vector3 localPosition = transform.localPosition;
		transform.SetLocalPosition(x, y, localPosition.z);
	}

	public static void SetLocalPositionX(this Transform transform, float x)
	{
		Vector3 localPosition = transform.localPosition;
		float y = localPosition.y;
		Vector3 localPosition2 = transform.localPosition;
		transform.SetLocalPosition(x, y, localPosition2.z);
	}

	public static void SetLocalPositionY(this Transform transform, float y)
	{
		Vector3 localPosition = transform.localPosition;
		float x = localPosition.x;
		Vector3 localPosition2 = transform.localPosition;
		transform.SetLocalPosition(x, y, localPosition2.z);
	}

	public static void SetLocalPositionZ(this Transform transform, float z)
	{
		Vector3 localPosition = transform.localPosition;
		float x = localPosition.x;
		Vector3 localPosition2 = transform.localPosition;
		transform.SetLocalPosition(x, localPosition2.y, z);
	}

	public static void SetEulerAngles(this Transform transform, float x, float y, float z)
	{
		_TempV3A.Set(x, y, z);
		transform.eulerAngles = _TempV3A;
	}

	public static void SetEulerAnglesX(this Transform transform, float x)
	{
		Vector3 eulerAngles = transform.eulerAngles;
		float y = eulerAngles.y;
		Vector3 eulerAngles2 = transform.eulerAngles;
		transform.SetEulerAngles(x, y, eulerAngles2.z);
	}

	public static void SetEulerAnglesY(this Transform transform, float y)
	{
		Vector3 eulerAngles = transform.eulerAngles;
		float x = eulerAngles.x;
		Vector3 eulerAngles2 = transform.eulerAngles;
		transform.SetEulerAngles(x, y, eulerAngles2.z);
	}

	public static void SetEulerAnglesZ(this Transform transform, float z)
	{
		Vector3 eulerAngles = transform.eulerAngles;
		float x = eulerAngles.x;
		Vector3 eulerAngles2 = transform.eulerAngles;
		transform.SetEulerAngles(x, eulerAngles2.y, z);
	}

	public static void SetLocalEulerAngles(this Transform transform, float x, float y, float z)
	{
		_TempV3A.Set(x, y, z);
		transform.localEulerAngles = _TempV3A;
	}

	public static void SetLocalEulerAnglesX(this Transform transform, float x)
	{
		Vector3 localEulerAngles = transform.localEulerAngles;
		float y = localEulerAngles.y;
		Vector3 localEulerAngles2 = transform.localEulerAngles;
		transform.SetLocalEulerAngles(x, y, localEulerAngles2.z);
	}

	public static void SetLocalEulerAnglesY(this Transform transform, float y)
	{
		Vector3 localEulerAngles = transform.localEulerAngles;
		float x = localEulerAngles.x;
		Vector3 localEulerAngles2 = transform.localEulerAngles;
		transform.SetLocalEulerAngles(x, y, localEulerAngles2.z);
	}

	public static void SetLocalEulerAnglesZ(this Transform transform, float z)
	{
		Vector3 localEulerAngles = transform.localEulerAngles;
		float x = localEulerAngles.x;
		Vector3 localEulerAngles2 = transform.localEulerAngles;
		transform.SetLocalEulerAngles(x, localEulerAngles2.y, z);
	}

	public static void SetLocalScale(this Transform transform, float x, float y, float z)
	{
		_TempV3A.Set(x, y, z);
		transform.localScale = _TempV3A;
	}

	public static void SetLocalScaleX(this Transform transform, float x)
	{
		Vector3 localScale = transform.localScale;
		float y = localScale.y;
		Vector3 localScale2 = transform.localScale;
		transform.SetLocalScale(x, y, localScale2.z);
	}

	public static void SetLocalScaleY(this Transform transform, float y)
	{
		Vector3 localScale = transform.localScale;
		float x = localScale.x;
		Vector3 localScale2 = transform.localScale;
		transform.SetLocalScale(x, y, localScale2.z);
	}

	public static void SetLocalScaleZ(this Transform transform, float z)
	{
		Vector3 localScale = transform.localScale;
		float x = localScale.x;
		Vector3 localScale2 = transform.localScale;
		transform.SetLocalScale(x, localScale2.y, z);
	}

	public static void AddPosition(this Transform transform, float x, float y, float z)
	{
		Vector3 position = transform.position;
		float x2 = position.x + x;
		Vector3 position2 = transform.position;
		float y2 = position2.y + y;
		Vector3 position3 = transform.position;
		transform.SetPosition(x2, y2, position3.z + z);
	}

	public static void AddPositionX(this Transform transform, float x)
	{
		Vector3 position = transform.position;
		transform.SetPositionX(position.x + x);
	}

	public static void AddPositionY(this Transform transform, float y)
	{
		Vector3 position = transform.position;
		transform.SetPositionY(position.y + y);
	}

	public static void AddPositionZ(this Transform transform, float z)
	{
		Vector3 position = transform.position;
		transform.SetPositionZ(position.z + z);
	}

	public static void AddLocalPosition(this Transform transform, float x, float y, float z)
	{
		Vector3 localPosition = transform.localPosition;
		float x2 = localPosition.x + x;
		Vector3 localPosition2 = transform.localPosition;
		float y2 = localPosition2.y + y;
		Vector3 localPosition3 = transform.localPosition;
		transform.SetLocalPosition(x2, y2, localPosition3.z + z);
	}

	public static void AddLocalPositionX(this Transform transform, float x)
	{
		Vector3 localPosition = transform.localPosition;
		transform.SetLocalPositionX(localPosition.x + x);
	}

	public static void AddLocalPositionY(this Transform transform, float y)
	{
		Vector3 localPosition = transform.localPosition;
		transform.SetLocalPositionY(localPosition.y + y);
	}

	public static void AddLocalPositionZ(this Transform transform, float z)
	{
		Vector3 localPosition = transform.localPosition;
		transform.SetLocalPositionZ(localPosition.z + z);
	}

	public static void AddEulerAngles(this Transform transform, float x, float y, float z)
	{
		Vector3 eulerAngles = transform.eulerAngles;
		float x2 = eulerAngles.x + x;
		Vector3 eulerAngles2 = transform.eulerAngles;
		float y2 = eulerAngles2.y + y;
		Vector3 eulerAngles3 = transform.eulerAngles;
		transform.SetEulerAngles(x2, y2, eulerAngles3.z + z);
	}

	public static void AddEulerAnglesX(this Transform transform, float x)
	{
		Vector3 eulerAngles = transform.eulerAngles;
		transform.SetEulerAnglesX(eulerAngles.x + x);
	}

	public static void AddEulerAnglesY(this Transform transform, float y)
	{
		Vector3 eulerAngles = transform.eulerAngles;
		transform.SetEulerAnglesY(eulerAngles.y + y);
	}

	public static void AddEulerAnglesZ(this Transform transform, float z)
	{
		Vector3 eulerAngles = transform.eulerAngles;
		transform.SetEulerAnglesZ(eulerAngles.z + z);
	}

	public static void AddLocalEulerAngles(this Transform transform, float x, float y, float z)
	{
		Vector3 localEulerAngles = transform.localEulerAngles;
		float x2 = localEulerAngles.x + x;
		Vector3 localEulerAngles2 = transform.localEulerAngles;
		float y2 = localEulerAngles2.y + y;
		Vector3 localEulerAngles3 = transform.localEulerAngles;
		transform.SetLocalEulerAngles(x2, y2, localEulerAngles3.z + z);
	}

	public static void AddLocalEulerAnglesX(this Transform transform, float x)
	{
		Vector3 localEulerAngles = transform.localEulerAngles;
		transform.SetLocalEulerAnglesX(localEulerAngles.x + x);
	}

	public static void AddLocalEulerAnglesY(this Transform transform, float y)
	{
		Vector3 localEulerAngles = transform.localEulerAngles;
		transform.SetLocalEulerAnglesY(localEulerAngles.y + y);
	}

	public static void AddLocalEulerAnglesZ(this Transform transform, float z)
	{
		Vector3 localEulerAngles = transform.localEulerAngles;
		transform.SetLocalEulerAnglesZ(localEulerAngles.z + z);
	}

	public static void AddLocalScale(this Transform transform, float x, float y, float z)
	{
		Vector3 localScale = transform.localScale;
		float x2 = localScale.x + x;
		Vector3 localScale2 = transform.localScale;
		float y2 = localScale2.y + y;
		Vector3 localScale3 = transform.localScale;
		transform.SetLocalScale(x2, y2, localScale3.z + z);
	}

	public static void AddLocalScaleX(this Transform transform, float x)
	{
		Vector3 localScale = transform.localScale;
		transform.SetLocalScaleX(localScale.x + x);
	}

	public static void AddLocalScaleY(this Transform transform, float y)
	{
		Vector3 localScale = transform.localScale;
		transform.SetLocalScaleY(localScale.y + y);
	}

	public static void AddLocalScaleZ(this Transform transform, float z)
	{
		Vector3 localScale = transform.localScale;
		transform.SetLocalScaleZ(localScale.z + z);
	}

	public static void LerpPosition(this Transform transform, Vector3 to, float t)
	{
		transform.position = Vector3.Lerp(transform.position, to, t);
	}

	public static void LerpPosition(this Transform transform, Vector2 to, float t)
	{
		float x = to.x;
		float y = to.y;
		Vector3 position = transform.position;
		_TempV3A.Set(x, y, position.z);
		transform.position = Vector3.Lerp(transform.position, _TempV3A, t);
	}

	public static void LerpPosition(this Transform transform, Vector3 from, Vector3 to, float t)
	{
		transform.position = Vector3.Lerp(from, to, t);
	}

	public static void LerpPosition(this Transform transform, Vector2 from, Vector2 to, float t)
	{
		float x = from.x;
		float y = from.y;
		Vector3 position = transform.position;
		_TempV3A.Set(x, y, position.z);
		float x2 = to.x;
		float y2 = to.y;
		Vector3 position2 = transform.position;
		_TempV3B.Set(x2, y2, position2.z);
		transform.position = Vector3.Lerp(_TempV3A, _TempV3B, t);
	}

	public static void LerpPositionX(this Transform transform, float to, float t)
	{
		Vector3 position = transform.position;
		transform.SetPositionX(Mathf.Lerp(position.x, to, t));
	}

	public static void LerpPositionY(this Transform transform, float to, float t)
	{
		Vector3 position = transform.position;
		transform.SetPositionY(Mathf.Lerp(position.y, to, t));
	}

	public static void LerpPositionZ(this Transform transform, float to, float t)
	{
		Vector3 position = transform.position;
		transform.SetPositionZ(Mathf.Lerp(position.z, to, t));
	}

	public static void LerpPositionX(this Transform transform, float from, float to, float t)
	{
		transform.SetPositionX(Mathf.Lerp(from, to, t));
	}

	public static void LerpPositionY(this Transform transform, float from, float to, float t)
	{
		transform.SetPositionY(Mathf.Lerp(from, to, t));
	}

	public static void LerpPositionZ(this Transform transform, float from, float to, float t)
	{
		transform.SetPositionZ(Mathf.Lerp(from, to, t));
	}

	public static void LerpLocalPosition(this Transform transform, Vector3 to, float t)
	{
		transform.localPosition = Vector3.Lerp(transform.localPosition, to, t);
	}

	public static void LerpLocalPosition(this Transform transform, Vector2 to, float t)
	{
		float x = to.x;
		float y = to.y;
		Vector3 localPosition = transform.localPosition;
		_TempV3A.Set(x, y, localPosition.z);
		transform.localPosition = Vector3.Lerp(transform.localPosition, _TempV3A, t);
	}

	public static void LerpLocalPosition(this Transform transform, Vector3 from, Vector3 to, float t)
	{
		transform.localPosition = Vector3.Lerp(from, to, t);
	}

	public static void LerpLocalPosition(this Transform transform, Vector2 from, Vector2 to, float t)
	{
		float x = from.x;
		float y = from.y;
		Vector3 localPosition = transform.localPosition;
		_TempV3A.Set(x, y, localPosition.z);
		float x2 = to.x;
		float y2 = to.y;
		Vector3 localPosition2 = transform.localPosition;
		_TempV3B.Set(x2, y2, localPosition2.z);
		transform.localPosition = Vector3.Lerp(_TempV3A, _TempV3B, t);
	}

	public static void LerpLocalPositionX(this Transform transform, float to, float t)
	{
		Vector3 localPosition = transform.localPosition;
		transform.SetLocalPositionX(Mathf.Lerp(localPosition.x, to, t));
	}

	public static void LerpLocalPositionY(this Transform transform, float to, float t)
	{
		Vector3 localPosition = transform.localPosition;
		transform.SetLocalPositionY(Mathf.Lerp(localPosition.y, to, t));
	}

	public static void LerpLocalPositionZ(this Transform transform, float to, float t)
	{
		Vector3 localPosition = transform.localPosition;
		transform.SetLocalPositionZ(Mathf.Lerp(localPosition.z, to, t));
	}

	public static void LerpLocalPositionX(this Transform transform, float from, float to, float t)
	{
		transform.SetLocalPositionX(Mathf.Lerp(from, to, t));
	}

	public static void LerpLocalPositionY(this Transform transform, float from, float to, float t)
	{
		transform.SetLocalPositionY(Mathf.Lerp(from, to, t));
	}

	public static void LerpLocalPositionZ(this Transform transform, float from, float to, float t)
	{
		transform.SetLocalPositionZ(Mathf.Lerp(from, to, t));
	}

	public static void LerpRotate(this Transform transform, Quaternion to, float t)
	{
		transform.rotation = Quaternion.Lerp(transform.rotation, to, t);
	}

	public static void LerpRotate(this Transform transform, Vector3 to, float t)
	{
		transform.LerpRotate(Quaternion.Euler(to), t);
	}

	public static void LerpRotate(this Transform transform, Quaternion from, Quaternion to, float t)
	{
		transform.rotation = Quaternion.Lerp(from, to, t);
	}

	public static void LerpRotate(this Transform transform, Vector3 from, Vector3 to, float t)
	{
		transform.LerpRotate(Quaternion.Euler(from), Quaternion.Euler(to), t);
	}

	public static void LerpEulerAnglesX(this Transform transform, float to, float t)
	{
		Vector3 eulerAngles = transform.eulerAngles;
		transform.SetEulerAnglesX(Mathf.LerpAngle(eulerAngles.x, to, t));
	}

	public static void LerpEulerAnglesY(this Transform transform, float to, float t)
	{
		Vector3 eulerAngles = transform.eulerAngles;
		transform.SetEulerAnglesY(Mathf.LerpAngle(eulerAngles.y, to, t));
	}

	public static void LerpEulerAnglesZ(this Transform transform, float to, float t)
	{
		Vector3 eulerAngles = transform.eulerAngles;
		transform.SetEulerAnglesZ(Mathf.LerpAngle(eulerAngles.z, to, t));
	}

	public static void LerpEulerAnglesX(this Transform transform, float from, float to, float t)
	{
		transform.SetEulerAnglesX(Mathf.LerpAngle(from, to, t));
	}

	public static void LerpEulerAnglesY(this Transform transform, float from, float to, float t)
	{
		transform.SetEulerAnglesY(Mathf.LerpAngle(from, to, t));
	}

	public static void LerpEulerAnglesZ(this Transform transform, float from, float to, float t)
	{
		transform.SetEulerAnglesZ(Mathf.LerpAngle(from, to, t));
	}

	public static void LerpLocalRotate(this Transform transform, Quaternion to, float t)
	{
		transform.localRotation = Quaternion.Lerp(transform.localRotation, to, t);
	}

	public static void LerpLocalRotate(this Transform transform, Vector3 to, float t)
	{
		transform.LerpLocalRotate(Quaternion.Euler(to), t);
	}

	public static void LerpLocalRotate(this Transform transform, Quaternion from, Quaternion to, float t)
	{
		transform.localRotation = Quaternion.Lerp(from, to, t);
	}

	public static void LerpLocalRotate(this Transform transform, Vector3 from, Vector3 to, float t)
	{
		transform.LerpLocalRotate(Quaternion.Euler(from), Quaternion.Euler(to), t);
	}

	public static void LerpLocalEulerAnglesX(this Transform transform, float to, float t)
	{
		Vector3 localEulerAngles = transform.localEulerAngles;
		transform.SetLocalEulerAnglesX(Mathf.LerpAngle(localEulerAngles.x, to, t));
	}

	public static void LerpLocalEulerAnglesY(this Transform transform, float to, float t)
	{
		Vector3 localEulerAngles = transform.localEulerAngles;
		transform.SetLocalEulerAnglesY(Mathf.LerpAngle(localEulerAngles.y, to, t));
	}

	public static void LerpLocalEulerAnglesZ(this Transform transform, float to, float t)
	{
		Vector3 localEulerAngles = transform.localEulerAngles;
		transform.SetLocalEulerAnglesZ(Mathf.LerpAngle(localEulerAngles.z, to, t));
	}

	public static void LerpLocalEulerAnglesX(this Transform transform, float from, float to, float t)
	{
		transform.SetLocalEulerAnglesX(Mathf.LerpAngle(from, to, t));
	}

	public static void LerpLocalEulerAnglesY(this Transform transform, float from, float to, float t)
	{
		transform.SetLocalEulerAnglesY(Mathf.LerpAngle(from, to, t));
	}

	public static void LerpLocalEulerAnglesZ(this Transform transform, float from, float to, float t)
	{
		transform.SetLocalEulerAnglesZ(Mathf.LerpAngle(from, to, t));
	}

	public static void SlerpRotate(this Transform transform, Quaternion to, float t)
	{
		transform.rotation = Quaternion.Slerp(transform.rotation, to, t);
	}

	public static void SlerpRotate(this Transform transform, Vector3 to, float t)
	{
		transform.SlerpRotate(Quaternion.Euler(to), t);
	}

	public static void SlerpRotate(this Transform transform, Quaternion from, Quaternion to, float t)
	{
		transform.rotation = Quaternion.Slerp(from, to, t);
	}

	public static void SlerpRotate(this Transform transform, Vector3 from, Vector3 to, float t)
	{
		transform.SlerpRotate(Quaternion.Euler(from), Quaternion.Euler(to), t);
	}

	public static void SlerpLocalRotate(this Transform transform, Quaternion to, float t)
	{
		transform.localRotation = Quaternion.Slerp(transform.localRotation, to, t);
	}

	public static void SlerpLocalRotate(this Transform transform, Vector3 to, float t)
	{
		transform.SlerpLocalRotate(Quaternion.Euler(to), t);
	}

	public static void SlerpLocalRotate(this Transform transform, Quaternion from, Quaternion to, float t)
	{
		transform.localRotation = Quaternion.Slerp(from, to, t);
	}

	public static void SlerpLocalRotate(this Transform transform, Vector3 from, Vector3 to, float t)
	{
		transform.SlerpLocalRotate(Quaternion.Euler(from), Quaternion.Euler(to), t);
	}

	public static void LerpLocalScale(this Transform transform, Vector3 to, float t)
	{
		transform.localScale = Vector3.Lerp(transform.localScale, to, t);
	}

	public static void LerpLocalScale(this Transform transform, Vector3 from, Vector3 to, float t)
	{
		transform.localScale = Vector3.Lerp(from, to, t);
	}

	public static void LerpLocalScaleX(this Transform transform, float to, float t)
	{
		Vector3 localScale = transform.localScale;
		transform.SetLocalScaleX(Mathf.Lerp(localScale.x, to, t));
	}

	public static void LerpLocalScaleY(this Transform transform, float to, float t)
	{
		Vector3 localScale = transform.localScale;
		transform.SetLocalScaleY(Mathf.Lerp(localScale.y, to, t));
	}

	public static void LerpLocalScaleZ(this Transform transform, float to, float t)
	{
		Vector3 localScale = transform.localScale;
		transform.SetLocalScaleZ(Mathf.Lerp(localScale.z, to, t));
	}

	public static void LerpLocalScaleX(this Transform transform, float from, float to, float t)
	{
		transform.SetLocalScaleX(Mathf.Lerp(from, to, t));
	}

	public static void LerpLocalScaleY(this Transform transform, float from, float to, float t)
	{
		transform.SetLocalScaleY(Mathf.Lerp(from, to, t));
	}

	public static void LerpLocalScaleZ(this Transform transform, float from, float to, float t)
	{
		transform.SetLocalScaleZ(Mathf.Lerp(from, to, t));
	}

	public static void SmoothStepPosition(this Transform transform, Vector3 to, float t)
	{
		Vector3 position = transform.position;
		float x = Mathf.SmoothStep(position.x, to.x, t);
		Vector3 position2 = transform.position;
		float y = Mathf.SmoothStep(position2.y, to.y, t);
		Vector3 position3 = transform.position;
		float z = Mathf.SmoothStep(position3.z, to.z, t);
		transform.SetPosition(x, y, z);
	}

	public static void SmoothStepPosition(this Transform transform, Vector2 to, float t)
	{
		float x = to.x;
		float y = to.y;
		Vector3 position = transform.position;
		_TempV3A.Set(x, y, position.z);
		transform.SmoothStepPosition(_TempV3A, t);
	}

	public static void SmoothStepPosition(this Transform transform, Vector3 from, Vector3 to, float t)
	{
		float x = Mathf.SmoothStep(from.x, to.x, t);
		float y = Mathf.SmoothStep(from.y, to.y, t);
		float z = Mathf.SmoothStep(from.z, to.z, t);
		transform.SetPosition(x, y, z);
	}

	public static void SmoothStepPosition(this Transform transform, Vector2 from, Vector2 to, float t)
	{
		float x = from.x;
		float y = from.y;
		Vector3 position = transform.position;
		_TempV3A.Set(x, y, position.z);
		float x2 = to.x;
		float y2 = to.y;
		Vector3 position2 = transform.position;
		_TempV3B.Set(x2, y2, position2.z);
		transform.SmoothStepPosition(_TempV3A, _TempV3B, t);
	}

	public static void SmoothStepPositionX(this Transform transform, float to, float t)
	{
		Vector3 position = transform.position;
		transform.SetPositionX(Mathf.SmoothStep(position.x, to, t));
	}

	public static void SmoothStepPositionY(this Transform transform, float to, float t)
	{
		Vector3 position = transform.position;
		transform.SetPositionY(Mathf.SmoothStep(position.y, to, t));
	}

	public static void SmoothStepPositionZ(this Transform transform, float to, float t)
	{
		Vector3 position = transform.position;
		transform.SetPositionZ(Mathf.SmoothStep(position.z, to, t));
	}

	public static void SmoothStepPositionX(this Transform transform, float from, float to, float t)
	{
		transform.SetPositionX(Mathf.SmoothStep(from, to, t));
	}

	public static void SmoothStepPositionY(this Transform transform, float from, float to, float t)
	{
		transform.SetPositionY(Mathf.SmoothStep(from, to, t));
	}

	public static void SmoothStepPositionZ(this Transform transform, float from, float to, float t)
	{
		transform.SetPositionZ(Mathf.SmoothStep(from, to, t));
	}

	public static void SmoothStepLocalPosition(this Transform transform, Vector3 to, float t)
	{
		Vector3 localPosition = transform.localPosition;
		float x = Mathf.SmoothStep(localPosition.x, to.x, t);
		Vector3 localPosition2 = transform.localPosition;
		float y = Mathf.SmoothStep(localPosition2.y, to.y, t);
		Vector3 localPosition3 = transform.localPosition;
		float z = Mathf.SmoothStep(localPosition3.z, to.z, t);
		transform.SetLocalPosition(x, y, z);
	}

	public static void SmoothStepLocalPosition(this Transform transform, Vector2 to, float t)
	{
		float x = to.x;
		float y = to.y;
		Vector3 localPosition = transform.localPosition;
		_TempV3A.Set(x, y, localPosition.z);
		transform.SmoothStepLocalPosition(_TempV3A, t);
	}

	public static void SmoothStepLocalPosition(this Transform transform, Vector3 from, Vector3 to, float t)
	{
		float x = Mathf.SmoothStep(from.x, to.x, t);
		float y = Mathf.SmoothStep(from.y, to.y, t);
		float z = Mathf.SmoothStep(from.z, to.z, t);
		transform.SetLocalPosition(x, y, z);
	}

	public static void SmoothStepLocalPosition(this Transform transform, Vector2 from, Vector2 to, float t)
	{
		float x = from.x;
		float y = from.y;
		Vector3 localPosition = transform.localPosition;
		_TempV3A.Set(x, y, localPosition.z);
		float x2 = to.x;
		float y2 = to.y;
		Vector3 localPosition2 = transform.localPosition;
		_TempV3B.Set(x2, y2, localPosition2.z);
		transform.SmoothStepLocalPosition(_TempV3A, _TempV3B, t);
	}

	public static void SmoothStepLocalPositionX(this Transform transform, float to, float t)
	{
		Vector3 localPosition = transform.localPosition;
		transform.SetLocalPositionX(Mathf.SmoothStep(localPosition.x, to, t));
	}

	public static void SmoothStepLocalPositionY(this Transform transform, float to, float t)
	{
		Vector3 localPosition = transform.localPosition;
		transform.SetLocalPositionY(Mathf.SmoothStep(localPosition.y, to, t));
	}

	public static void SmoothStepLocalPositionZ(this Transform transform, float to, float t)
	{
		Vector3 localPosition = transform.localPosition;
		transform.SetLocalPositionZ(Mathf.SmoothStep(localPosition.z, to, t));
	}

	public static void SmoothStepLocalPositionX(this Transform transform, float from, float to, float t)
	{
		transform.SetLocalPositionX(Mathf.SmoothStep(from, to, t));
	}

	public static void SmoothStepLocalPositionY(this Transform transform, float from, float to, float t)
	{
		transform.SetLocalPositionY(Mathf.SmoothStep(from, to, t));
	}

	public static void SmoothStepLocalPositionZ(this Transform transform, float from, float to, float t)
	{
		transform.SetLocalPositionZ(Mathf.SmoothStep(from, to, t));
	}

	public static void SmoothStepEulerAngles(this Transform transform, Vector3 to, float t)
	{
		Vector3 eulerAngles = transform.eulerAngles;
		float x = Mathf.SmoothStep(eulerAngles.x, to.x, t);
		Vector3 eulerAngles2 = transform.eulerAngles;
		float y = Mathf.SmoothStep(eulerAngles2.y, to.y, t);
		Vector3 eulerAngles3 = transform.eulerAngles;
		float z = Mathf.SmoothStep(eulerAngles3.z, to.z, t);
		transform.SetEulerAngles(x, y, z);
	}

	public static void SmoothStepEulerAngles(this Transform transform, Vector3 from, Vector3 to, float t)
	{
		float x = Mathf.SmoothStep(from.x, to.x, t);
		float y = Mathf.SmoothStep(from.y, to.y, t);
		float z = Mathf.SmoothStep(from.z, to.z, t);
		transform.SetEulerAngles(x, y, z);
	}

	public static void SmoothStepEulerAnglesX(this Transform transform, float to, float t)
	{
		Vector3 eulerAngles = transform.eulerAngles;
		transform.SetEulerAnglesX(Mathf.SmoothStep(eulerAngles.x, to, t));
	}

	public static void SmoothStepEulerAnglesY(this Transform transform, float to, float t)
	{
		Vector3 eulerAngles = transform.eulerAngles;
		transform.SetEulerAnglesY(Mathf.SmoothStep(eulerAngles.y, to, t));
	}

	public static void SmoothStepEulerAnglesZ(this Transform transform, float to, float t)
	{
		Vector3 eulerAngles = transform.eulerAngles;
		transform.SetEulerAnglesZ(Mathf.SmoothStep(eulerAngles.z, to, t));
	}

	public static void SmoothStepEulerAnglesX(this Transform transform, float from, float to, float t)
	{
		transform.SetEulerAnglesX(Mathf.SmoothStep(from, to, t));
	}

	public static void SmoothStepEulerAnglesY(this Transform transform, float from, float to, float t)
	{
		transform.SetEulerAnglesY(Mathf.SmoothStep(from, to, t));
	}

	public static void SmoothStepEulerAnglesZ(this Transform transform, float from, float to, float t)
	{
		transform.SetEulerAnglesZ(Mathf.SmoothStep(from, to, t));
	}

	public static void SmoothStepLocalEulerAngles(this Transform transform, Vector3 to, float t)
	{
		Vector3 localEulerAngles = transform.localEulerAngles;
		float x = Mathf.SmoothStep(localEulerAngles.x, to.x, t);
		Vector3 localEulerAngles2 = transform.localEulerAngles;
		float y = Mathf.SmoothStep(localEulerAngles2.y, to.y, t);
		Vector3 localEulerAngles3 = transform.localEulerAngles;
		float z = Mathf.SmoothStep(localEulerAngles3.z, to.z, t);
		transform.SetLocalEulerAngles(x, y, z);
	}

	public static void SmoothStepLocalEulerAngles(this Transform transform, Vector3 from, Vector3 to, float t)
	{
		float x = Mathf.SmoothStep(from.x, to.x, t);
		float y = Mathf.SmoothStep(from.y, to.y, t);
		float z = Mathf.SmoothStep(from.z, to.z, t);
		transform.SetLocalEulerAngles(x, y, z);
	}

	public static void SmoothStepLocalEulerAnglesX(this Transform transform, float to, float t)
	{
		Vector3 localEulerAngles = transform.localEulerAngles;
		transform.SetLocalEulerAnglesX(Mathf.SmoothStep(localEulerAngles.x, to, t));
	}

	public static void SmoothStepLocalEulerAnglesY(this Transform transform, float to, float t)
	{
		Vector3 localEulerAngles = transform.localEulerAngles;
		transform.SetLocalEulerAnglesY(Mathf.SmoothStep(localEulerAngles.y, to, t));
	}

	public static void SmoothStepLocalEulerAnglesZ(this Transform transform, float to, float t)
	{
		Vector3 localEulerAngles = transform.localEulerAngles;
		transform.SetLocalEulerAnglesZ(Mathf.SmoothStep(localEulerAngles.z, to, t));
	}

	public static void SmoothStepLocalEulerAnglesX(this Transform transform, float from, float to, float t)
	{
		transform.SetLocalEulerAnglesX(Mathf.SmoothStep(from, to, t));
	}

	public static void SmoothStepLocalEulerAnglesY(this Transform transform, float from, float to, float t)
	{
		transform.SetLocalEulerAnglesY(Mathf.SmoothStep(from, to, t));
	}

	public static void SmoothStepLocalEulerAnglesZ(this Transform transform, float from, float to, float t)
	{
		transform.SetLocalEulerAnglesZ(Mathf.SmoothStep(from, to, t));
	}

	public static void SmoothStepLocalScale(this Transform transform, Vector3 to, float t)
	{
		Vector3 localScale = transform.localScale;
		float x = Mathf.SmoothStep(localScale.x, to.x, t);
		Vector3 localScale2 = transform.localScale;
		float y = Mathf.SmoothStep(localScale2.y, to.y, t);
		Vector3 localScale3 = transform.localScale;
		float z = Mathf.SmoothStep(localScale3.z, to.z, t);
		transform.SetLocalScale(x, y, z);
	}

	public static void SmoothStepLocalScale(this Transform transform, Vector2 to, float t)
	{
		Vector3 localScale = transform.localScale;
		float num = Mathf.SmoothStep(localScale.x, to.x, t);
		Vector3 localScale2 = transform.localScale;
		float num2 = Mathf.SmoothStep(localScale2.y, to.y, t);
		float x = num;
		float y = num2;
		Vector3 localScale3 = transform.localScale;
		transform.SetLocalScale(x, y, localScale3.z);
	}

	public static void SmoothStepLocalScale(this Transform transform, Vector3 from, Vector3 to, float t)
	{
		float x = Mathf.SmoothStep(from.x, to.x, t);
		float y = Mathf.SmoothStep(from.y, to.y, t);
		float z = Mathf.SmoothStep(from.z, to.z, t);
		transform.SetLocalScale(x, y, z);
	}

	public static void SmoothStepLocalScale(this Transform transform, Vector2 from, Vector2 to, float t)
	{
		float num = Mathf.SmoothStep(from.x, to.x, t);
		float num2 = Mathf.SmoothStep(from.y, to.y, t);
		float x = num;
		float y = num2;
		Vector3 localScale = transform.localScale;
		transform.SetLocalScale(x, y, localScale.z);
	}

	public static void SmoothStepLocalScaleX(this Transform transform, float to, float t)
	{
		Vector3 localScale = transform.localScale;
		transform.SetLocalScaleX(Mathf.SmoothStep(localScale.x, to, t));
	}

	public static void SmoothStepLocalScaleY(this Transform transform, float to, float t)
	{
		Vector3 localScale = transform.localScale;
		transform.SetLocalScaleY(Mathf.SmoothStep(localScale.y, to, t));
	}

	public static void SmoothStepLocalScaleZ(this Transform transform, float to, float t)
	{
		Vector3 localScale = transform.localScale;
		transform.SetLocalScaleZ(Mathf.SmoothStep(localScale.z, to, t));
	}

	public static void SmoothStepLocalScaleX(this Transform transform, float from, float to, float t)
	{
		transform.SetLocalScaleX(Mathf.SmoothStep(from, to, t));
	}

	public static void SmoothStepLocalScaleY(this Transform transform, float from, float to, float t)
	{
		transform.SetLocalScaleY(Mathf.SmoothStep(from, to, t));
	}

	public static void SmoothStepLocalScaleZ(this Transform transform, float from, float to, float t)
	{
		transform.SetLocalScaleZ(Mathf.SmoothStep(from, to, t));
	}

	public static void ClampPosition(this Transform transform, Vector3 min, Vector3 max)
	{
		Vector3 position = transform.position;
		float x = Mathf.Clamp(position.x, min.x, max.x);
		Vector3 position2 = transform.position;
		float y = Mathf.Clamp(position2.y, min.y, max.y);
		Vector3 position3 = transform.position;
		float z = Mathf.Clamp(position3.z, min.z, max.z);
		transform.SetPosition(x, y, z);
	}

	public static void ClampPosition(this Transform transform, Vector2 min, Vector2 max)
	{
		Vector3 position = transform.position;
		float x = Mathf.Clamp(position.x, min.x, max.x);
		Vector3 position2 = transform.position;
		float y = Mathf.Clamp(position2.y, min.y, max.y);
		transform.SetPosition(x, y);
	}

	public static void ClampPositionX(this Transform transform, float min, float max)
	{
		Vector3 position = transform.position;
		transform.SetPositionX(Mathf.Clamp(position.x, min, max));
	}

	public static void ClampPositionY(this Transform transform, float min, float max)
	{
		Vector3 position = transform.position;
		transform.SetPositionY(Mathf.Clamp(position.y, min, max));
	}

	public static void ClampPositionZ(this Transform transform, float min, float max)
	{
		Vector3 position = transform.position;
		transform.SetPositionZ(Mathf.Clamp(position.z, min, max));
	}

	public static void ClampLocalPosition(this Transform transform, Vector3 min, Vector3 max)
	{
		Vector3 localPosition = transform.localPosition;
		float x = Mathf.Clamp(localPosition.x, min.x, max.x);
		Vector3 localPosition2 = transform.localPosition;
		float y = Mathf.Clamp(localPosition2.y, min.y, max.y);
		Vector3 localPosition3 = transform.localPosition;
		float z = Mathf.Clamp(localPosition3.z, min.z, max.z);
		transform.SetLocalPosition(x, y, z);
	}

	public static void ClampLocalPosition(this Transform transform, Vector2 min, Vector2 max)
	{
		Vector3 localPosition = transform.localPosition;
		float x = Mathf.Clamp(localPosition.x, min.x, max.x);
		Vector3 localPosition2 = transform.localPosition;
		float y = Mathf.Clamp(localPosition2.y, min.y, max.y);
		transform.SetLocalPosition(x, y);
	}

	public static void ClampLocalPositionX(this Transform transform, float min, float max)
	{
		Vector3 localPosition = transform.localPosition;
		transform.SetLocalPositionX(Mathf.Clamp(localPosition.x, min, max));
	}

	public static void ClampLocalPositionY(this Transform transform, float min, float max)
	{
		Vector3 localPosition = transform.localPosition;
		transform.SetLocalPositionY(Mathf.Clamp(localPosition.y, min, max));
	}

	public static void ClampLocalPositionZ(this Transform transform, float min, float max)
	{
		Vector3 localPosition = transform.localPosition;
		transform.SetLocalPositionZ(Mathf.Clamp(localPosition.z, min, max));
	}

	public static void ClampEulerAngles(this Transform transform, Vector3 min, Vector3 max)
	{
		Vector3 eulerAngles = transform.eulerAngles;
		float x = Mathf.Clamp(eulerAngles.x, min.x, max.x);
		Vector3 eulerAngles2 = transform.eulerAngles;
		float y = Mathf.Clamp(eulerAngles2.y, min.y, max.y);
		Vector3 eulerAngles3 = transform.eulerAngles;
		float z = Mathf.Clamp(eulerAngles3.z, min.z, max.z);
		transform.SetEulerAngles(x, y, z);
	}

	public static void ClampEulerAnglesX(this Transform transform, float min, float max)
	{
		Vector3 eulerAngles = transform.eulerAngles;
		transform.SetEulerAnglesX(Mathf.Clamp(eulerAngles.x, min, max));
	}

	public static void ClampEulerAnglesY(this Transform transform, float min, float max)
	{
		Vector3 eulerAngles = transform.eulerAngles;
		transform.SetEulerAnglesY(Mathf.Clamp(eulerAngles.y, min, max));
	}

	public static void ClampEulerAnglesZ(this Transform transform, float min, float max)
	{
		Vector3 eulerAngles = transform.eulerAngles;
		transform.SetEulerAnglesZ(Mathf.Clamp(eulerAngles.z, min, max));
	}

	public static void ClampLocalEulerAngles(this Transform transform, Vector3 min, Vector3 max)
	{
		Vector3 localEulerAngles = transform.localEulerAngles;
		float x = Mathf.Clamp(localEulerAngles.x, min.x, max.x);
		Vector3 localEulerAngles2 = transform.localEulerAngles;
		float y = Mathf.Clamp(localEulerAngles2.y, min.y, max.y);
		Vector3 localEulerAngles3 = transform.localEulerAngles;
		float z = Mathf.Clamp(localEulerAngles3.z, min.z, max.z);
		transform.SetLocalEulerAngles(x, y, z);
	}

	public static void ClampLocalEulerAnglesX(this Transform transform, float min, float max)
	{
		Vector3 localEulerAngles = transform.localEulerAngles;
		transform.SetLocalEulerAnglesX(Mathf.Clamp(localEulerAngles.x, min, max));
	}

	public static void ClampLocalEulerAnglesY(this Transform transform, float min, float max)
	{
		Vector3 localEulerAngles = transform.localEulerAngles;
		transform.SetLocalEulerAnglesY(Mathf.Clamp(localEulerAngles.y, min, max));
	}

	public static void ClampLocalEulerAnglesZ(this Transform transform, float min, float max)
	{
		Vector3 localEulerAngles = transform.localEulerAngles;
		transform.SetLocalEulerAnglesZ(Mathf.Clamp(localEulerAngles.z, min, max));
	}

	public static void ClampLocalScale(this Transform transform, Vector3 min, Vector3 max)
	{
		Vector3 localScale = transform.localScale;
		float x = Mathf.Clamp(localScale.x, min.x, max.x);
		Vector3 localScale2 = transform.localScale;
		float y = Mathf.Clamp(localScale2.y, min.y, max.y);
		Vector3 localScale3 = transform.localScale;
		float z = Mathf.Clamp(localScale3.z, min.z, max.z);
		transform.SetLocalScale(x, y, z);
	}

	public static void ClampLocalScaleX(this Transform transform, float min, float max)
	{
		Vector3 localScale = transform.localScale;
		transform.SetLocalScaleX(Mathf.Clamp(localScale.x, min, max));
	}

	public static void ClampLocalScaleY(this Transform transform, float min, float max)
	{
		Vector3 localScale = transform.localScale;
		transform.SetLocalScaleY(Mathf.Clamp(localScale.y, min, max));
	}

	public static void ClampLocalScaleZ(this Transform transform, float min, float max)
	{
		Vector3 localScale = transform.localScale;
		transform.SetLocalScaleZ(Mathf.Clamp(localScale.z, min, max));
	}

	public static void HasChanged(this Transform transform, Action changed)
	{
		if (transform.hasChanged)
		{
			changed();
			transform.hasChanged = false;
		}
	}

	private static void HasChanged(this Transform transform, Action<Transform> changed)
	{
		if (transform.hasChanged)
		{
			changed(transform);
			transform.hasChanged = false;
		}
	}

	public static void HasChangedInChildren(this Transform transform, Action<Transform> changed)
	{
		Transform[] componentsInChildren = transform.GetComponentsInChildren<Transform>();
		if (componentsInChildren != null)
		{
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].HasChanged(changed);
			}
		}
	}

	public static void HasChangedInParent(this Transform transform, Action<Transform> changed)
	{
		Transform[] componentsInParent = transform.GetComponentsInParent<Transform>();
		if (componentsInParent != null)
		{
			for (int i = 0; i < componentsInParent.Length; i++)
			{
				componentsInParent[i].HasChanged(changed);
			}
		}
	}

	public static void LookAt2D(this Transform transform, Transform target)
	{
		transform.LookAt2D(target.position, Vector3.forward, 0f);
	}

	public static void LookAt2D(this Transform transform, Vector2 target)
	{
		transform.LookAt2D(target, Vector3.forward, 0f);
	}

	public static void LookAt2D(this Transform transform, Transform target, float angle)
	{
		transform.LookAt2D(target.position, Vector3.forward, angle);
	}

	public static void LookAt2D(this Transform transform, Vector2 target, float angle)
	{
		transform.LookAt2D(target, Vector3.forward, angle);
	}

	public static void LookAt2D(this Transform transform, Transform target, Vector3 axis)
	{
		transform.LookAt2D(target.position, axis, 0f);
	}

	public static void LookAt2D(this Transform transform, Vector2 target, Vector3 axis)
	{
		transform.LookAt2D(target, axis, 0f);
	}

	public static void LookAt2D(this Transform transform, Transform target, Vector3 axis, float angle)
	{
		transform.LookAt2D(target.position, axis, angle);
	}

	public static void LookAt2D(this Transform transform, Vector2 target, Vector3 axis, float angle)
	{
		float x = target.x;
		Vector3 position = transform.position;
		float newX = x - position.x;
		float y = target.y;
		Vector3 position2 = transform.position;
		_TempV2.Set(newX, y - position2.y);
		angle += Mathf.Atan2(_TempV2.y, _TempV2.x) * 57.29578f;
		transform.rotation = Quaternion.AngleAxis(angle, axis);
	}

	public static Transform FindInChildren(this Transform self, string name)
	{
		int childCount = self.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = self.GetChild(i);
			if (child.name == name)
			{
				return child;
			}
			Transform transform = child.FindInChildren(name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}
}
