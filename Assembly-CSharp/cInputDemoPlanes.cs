using System;
using UnityEngine;

public class cInputDemoPlanes : MonoBehaviour
{
	public GUIText guiSpeed;

	public GUIText pauseText;

	public GUIText resetText;

	public GameObject bulletPrefab;

	private float speed;

	private float steer;

	private float shootTimer;

	private bool pause;

	private bool menu;

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape) && !cInput.scanning)
		{
			cGUI.ToggleGUI();
		}
		if (!cGUI.showingAnyGUI)
		{
			if (cInput.GetKeyDown("Pause"))
			{
				this.pause = !this.pause;
			}
			if (!this.pause)
			{
				if (cInput.GetButton("Shoot") && Time.time > this.shootTimer + 0.25f)
				{
					Vector3 vector = new Vector3(base.transform.position.x - 1f, base.transform.position.y, base.transform.position.z);
					Vector3 vector2 = new Vector3(base.transform.position.x + 1f, base.transform.position.y, base.transform.position.z);
					GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.bulletPrefab, vector, Quaternion.identity);
					gameObject.tag = "Player";
					GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.bulletPrefab, vector2, Quaternion.identity);
					gameObject2.tag = "Player";
					this.shootTimer = Time.time;
				}
				if (cInput.GetKey("Up"))
				{
					this.speed += 0.15f;
				}
				if (cInput.GetKey("Down"))
				{
					this.speed -= 0.15f;
				}
				float axis = cInput.GetAxis("Horizontal");
				this.steer = -axis * 45f;
				base.transform.localEulerAngles = new Vector3(base.transform.localEulerAngles.x, base.transform.localEulerAngles.y, this.steer);
				base.transform.Translate(Vector3.right * axis * 30f * Time.deltaTime);
				this.steer = Mathf.Clamp(this.steer, -45f, 45f);
				this.speed = Mathf.Clamp(this.speed, 5f, 10f);
				float num = Mathf.Clamp(base.transform.position.x, -24f, 24f);
				base.transform.position = new Vector3(num, 5f, base.transform.position.z);
				base.transform.Translate(Vector3.forward * this.speed * Time.deltaTime);
				int num2 = (int)(this.speed * 10f);
				this.guiSpeed.text = "Speed: " + num2;
			}
		}
		if (this.pause)
		{
			Time.timeScale = 0f;
			this.pauseText.enabled = true;
		}
		else
		{
			Time.timeScale = 1f;
			this.pauseText.enabled = false;
		}
	}

	private void OnEnable()
	{
		cGUI.OnGUIToggled += this.TogglePause;
	}

	private void OnDisable()
	{
		cGUI.OnGUIToggled -= this.TogglePause;
		if (this.resetText)
		{
			this.resetText.enabled = true;
		}
	}

	private void TogglePause()
	{
		this.pause = cGUI.showingAnyGUI;
	}
}
