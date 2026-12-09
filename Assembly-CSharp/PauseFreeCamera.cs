using System;
using System.Collections;
using UnityEngine;

public class PauseFreeCamera : MonoBehaviour
{
	private float turnSpeed = 2f;

	private float panSpeed = 1f;

	private float zoomSpeed = 1f;

	private Vector3 mouseOrigin;

	private bool isPanning;

	private bool isRotating;

	private bool isZooming;

	[HideInInspector]
	public bool usingPauseFreeCamera;

	[HideInInspector]
	public bool usingSlowMotion;

	public MonoBehaviour[] cameraScriptToDisable;

	private float originalTimeScale;

	private Vector3 originalCameraPos;

	private Quaternion originalCameraRotation;

	public KeyCode toggleScreenshotModeKey = KeyCode.F10;

	public KeyCode nextFrameKey = KeyCode.F11;

	public KeyCode toggleSlowMotionModeKey = KeyCode.F12;

	public GameController gc;

	private Transform originalParent;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	private void switchCameraMode()
	{
		MonoBehaviour[] array;
		if (this.usingPauseFreeCamera)
		{
			this.usingPauseFreeCamera = false;
			Time.timeScale = 1f;
			array = this.cameraScriptToDisable;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = true;
			}
			base.transform.localPosition = this.originalCameraPos;
			base.transform.localRotation = this.originalCameraRotation;
			base.transform.parent = this.originalParent;
			return;
		}
		array = this.cameraScriptToDisable;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = false;
		}
		this.originalParent = base.transform.parent;
		base.transform.parent = null;
		this.originalCameraRotation = base.transform.localRotation;
		this.originalCameraPos = base.transform.localPosition;
		Time.timeScale = 0f;
		this.gc.playerControl.StopVibration();
		this.usingPauseFreeCamera = true;
	}

	private IEnumerator AdvanceOneFrame()
	{
		Time.timeScale = 0.9f;
		yield return null;
		Time.timeScale = 0f;
		this.gc.playerControl.StopVibration();
		yield break;
	}

	private void Update()
	{
		if (this.gc.screenshotMode)
		{
			if (Input.GetKeyDown(this.nextFrameKey))
			{
				base.StartCoroutine(this.AdvanceOneFrame());
			}
			if (Input.GetKeyDown(this.toggleScreenshotModeKey))
			{
				this.switchCameraMode();
			}
			if (Input.GetKeyDown(KeyCode.F12))
			{
				this.usingSlowMotion = !this.usingSlowMotion;
				if (!this.usingSlowMotion)
				{
					Time.timeScale = 1f;
				}
			}
			if (this.usingSlowMotion)
			{
				if (Input.GetMouseButtonDown(2) || (Input.GetMouseButtonDown(1) && !this.gc.playerControl.cantRightClick))
				{
					this.usingSlowMotion = false;
					if (!this.usingPauseFreeCamera)
					{
						this.switchCameraMode();
					}
				}
				if (Input.GetAxis("Mouse ScrollWheel") > 0.1f)
				{
					Time.timeScale = Mathf.Clamp(Time.timeScale + 0.35f, 0.1f, 1f);
				}
				else if (Input.GetAxis("Mouse ScrollWheel") < -0.1f)
				{
					Time.timeScale = Mathf.Clamp(Time.timeScale - 0.35f, 0.1f, 1f);
				}
			}
			if (!this.usingPauseFreeCamera)
			{
				return;
			}
			if (Input.GetAxisRaw("Vertical") != 0f)
			{
				base.transform.localPosition = base.transform.localPosition + base.transform.forward * Input.GetAxisRaw("Vertical") * 0.035f;
			}
			if (Input.GetAxisRaw("Horizontal") != 0f)
			{
				base.transform.localPosition = base.transform.localPosition + base.transform.right * Input.GetAxisRaw("Horizontal") * 0.035f;
			}
			if (Input.GetMouseButtonDown(0))
			{
				this.mouseOrigin = Input.mousePosition;
				this.isRotating = true;
			}
			if (Input.GetMouseButtonDown(1) && !this.gc.playerControl.cantRightClick)
			{
				this.mouseOrigin = Input.mousePosition;
				this.isPanning = true;
			}
			if (Input.GetMouseButtonDown(2))
			{
				this.mouseOrigin = Input.mousePosition;
				this.isZooming = true;
			}
			if (!Input.GetMouseButton(0))
			{
				this.isRotating = false;
			}
			if (!Input.GetMouseButton(1))
			{
				this.isPanning = false;
			}
			if (!Input.GetMouseButton(2))
			{
				this.isZooming = false;
			}
			if (this.isRotating)
			{
				Vector3 vector = Camera.main.ScreenToViewportPoint(Input.mousePosition - this.mouseOrigin);
				base.transform.RotateAround(base.transform.localPosition, base.transform.right, -vector.y * this.turnSpeed);
				base.transform.RotateAround(base.transform.localPosition, Vector3.up, vector.x * this.turnSpeed);
			}
			if (this.isPanning)
			{
				Vector3 vector2 = Camera.main.ScreenToViewportPoint(Input.mousePosition - this.mouseOrigin);
				Vector3 vector3 = new Vector3(vector2.x * this.panSpeed, vector2.y * this.panSpeed, 0f);
				base.transform.Translate(vector3, Space.Self);
			}
			if (this.isZooming)
			{
				Vector3 vector4 = Camera.main.ScreenToViewportPoint(Input.mousePosition - this.mouseOrigin).y * this.zoomSpeed * base.transform.forward;
				base.transform.Translate(vector4, Space.World);
			}
		}
	}
}
