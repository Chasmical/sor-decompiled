using System;
using UnityEngine;

public class MoonMan : MonoBehaviour
{
	public float _force = 10f;

	public float _angleMultiplier;

	public float _angleClamp;

	public Transform _sprite;

	public Transform _camera;

	public Transform _light;

	private float _angle;

	private void Update()
	{
		if (SystemInfo.supportsAccelerometer)
		{
			Vector3 vector = Vector3.zero;
			foreach (AccelerationEvent accelerationEvent in Input.accelerationEvents)
			{
				vector += accelerationEvent.acceleration * accelerationEvent.deltaTime;
			}
			vector.z = 0f;
			base.GetComponent<Rigidbody2D>().AddForce(vector * 90f);
		}
		else
		{
			Vector2 vector2 = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
			base.GetComponent<Rigidbody2D>().AddForce(vector2 * this._force + Vector2.up * -0.6f);
		}
	}

	private void LateUpdate()
	{
		Transform transform = base.transform;
		float num = Mathf.Clamp(-this._angleMultiplier * base.GetComponent<Rigidbody2D>().velocity.x, -this._angleClamp, this._angleClamp);
		this._angle = Mathf.LerpAngle(num, this._angle, Mathf.Pow(0.1f, Time.deltaTime));
		this._sprite.localRotation = Quaternion.AngleAxis(this._angle, Vector3.forward);
		Vector3 position = transform.position;
		position.z = this._camera.position.z;
		this._camera.position = position;
		Vector3 vector = transform.InverseTransformPoint(this._camera.GetComponent<Camera>().ScreenToWorldPoint(Input.mousePosition));
		float num2 = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		this._light.rotation = Quaternion.AngleAxis(num2, Vector3.forward);
	}
}
