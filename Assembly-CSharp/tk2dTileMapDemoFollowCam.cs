using System;
using UnityEngine;

public class tk2dTileMapDemoFollowCam : MonoBehaviour
{
	private tk2dCamera cam;

	public Transform target;

	public float followSpeed = 1f;

	public float minZoomSpeed = 20f;

	public float maxZoomSpeed = 40f;

	public float maxZoomFactor = 0.6f;

	private void Awake()
	{
		this.cam = base.GetComponent<tk2dCamera>();
	}

	private void FixedUpdate()
	{
		Vector3 position = base.transform.position;
		Vector3 vector = Vector3.MoveTowards(position, this.target.position, this.followSpeed * Time.deltaTime);
		vector.z = position.z;
		base.transform.position = vector;
		Rigidbody component = this.target.GetComponent<Rigidbody>();
		if (component != null && this.cam != null)
		{
			float magnitude = component.velocity.magnitude;
			float num = Mathf.Clamp01((magnitude - this.minZoomSpeed) / (this.maxZoomSpeed - this.minZoomSpeed));
			float num2 = Mathf.Lerp(1f, this.maxZoomFactor, num);
			this.cam.ZoomFactor = Mathf.MoveTowards(this.cam.ZoomFactor, num2, 0.2f * Time.deltaTime);
		}
	}
}
