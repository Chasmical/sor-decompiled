using System;
using UnityEngine;

public struct tk2dUITouch
{
	public const int MOUSE_POINTER_FINGER_ID = 9999;

	public TouchPhase phase { readonly get; private set; }

	public int fingerId { readonly get; private set; }

	public Vector2 position { readonly get; private set; }

	public Vector2 deltaPosition { readonly get; private set; }

	public float deltaTime { readonly get; private set; }

	public tk2dUITouch(TouchPhase _phase, int _fingerId, Vector2 _position, Vector2 _deltaPosition, float _deltaTime)
	{
		this = default(tk2dUITouch);
		this.phase = _phase;
		this.fingerId = _fingerId;
		this.position = _position;
		this.deltaPosition = _deltaPosition;
		this.deltaTime = _deltaTime;
	}

	public tk2dUITouch(Touch touch)
	{
		this = default(tk2dUITouch);
		this.phase = touch.phase;
		this.fingerId = touch.fingerId;
		this.position = touch.position;
		this.deltaPosition = this.deltaPosition;
		this.deltaTime = this.deltaTime;
	}

	public override string ToString()
	{
		return string.Concat(new string[]
		{
			this.phase.ToString(),
			",",
			this.fingerId.ToString(),
			",",
			this.position.ToString(),
			",",
			this.deltaPosition.ToString(),
			",",
			this.deltaTime.ToString()
		});
	}
}
