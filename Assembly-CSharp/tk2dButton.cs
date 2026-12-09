using System;
using System.Collections;
using UnityEngine;

[AddComponentMenu("2D Toolkit/Deprecated/GUI/tk2dButton")]
public class tk2dButton : MonoBehaviour
{
	public Camera viewCamera;

	public string buttonDownSprite = "button_down";

	public string buttonUpSprite = "button_up";

	public string buttonPressedSprite = "button_up";

	private int buttonDownSpriteId = -1;

	private int buttonUpSpriteId = -1;

	private int buttonPressedSpriteId = -1;

	public AudioClip buttonDownSound;

	public AudioClip buttonUpSound;

	public AudioClip buttonPressedSound;

	public GameObject targetObject;

	public string messageName = "";

	private tk2dBaseSprite sprite;

	private bool buttonDown;

	public float targetScale = 1.1f;

	public float scaleTime = 0.05f;

	public float pressedWaitTime = 0.3f;

	public event tk2dButton.ButtonHandlerDelegate ButtonPressedEvent;

	public event tk2dButton.ButtonHandlerDelegate ButtonAutoFireEvent;

	public event tk2dButton.ButtonHandlerDelegate ButtonDownEvent;

	public event tk2dButton.ButtonHandlerDelegate ButtonUpEvent;

	private void OnEnable()
	{
		this.buttonDown = false;
	}

	private void Start()
	{
		if (this.viewCamera == null)
		{
			Transform transform = base.transform;
			while (transform && transform.GetComponent<Camera>() == null)
			{
				transform = transform.parent;
			}
			if (transform && transform.GetComponent<Camera>() != null)
			{
				this.viewCamera = transform.GetComponent<Camera>();
			}
			if (this.viewCamera == null && tk2dCamera.Instance)
			{
				this.viewCamera = tk2dCamera.Instance.GetComponent<Camera>();
			}
			if (this.viewCamera == null)
			{
				this.viewCamera = Camera.main;
			}
		}
		this.sprite = base.GetComponent<tk2dBaseSprite>();
		if (this.sprite)
		{
			this.UpdateSpriteIds();
		}
		if (base.GetComponent<Collider>() == null)
		{
			BoxCollider boxCollider = base.gameObject.AddComponent<BoxCollider>();
			Vector3 size = boxCollider.size;
			size.z = 0.2f;
			boxCollider.size = size;
		}
		if ((this.buttonDownSound != null || this.buttonPressedSound != null || this.buttonUpSound != null) && base.GetComponent<AudioSource>() == null)
		{
			base.gameObject.AddComponent<AudioSource>().playOnAwake = false;
		}
	}

	public void UpdateSpriteIds()
	{
		this.buttonDownSpriteId = ((this.buttonDownSprite.Length > 0) ? this.sprite.GetSpriteIdByName(this.buttonDownSprite) : (-1));
		this.buttonUpSpriteId = ((this.buttonUpSprite.Length > 0) ? this.sprite.GetSpriteIdByName(this.buttonUpSprite) : (-1));
		this.buttonPressedSpriteId = ((this.buttonPressedSprite.Length > 0) ? this.sprite.GetSpriteIdByName(this.buttonPressedSprite) : (-1));
	}

	private void PlaySound(AudioClip source)
	{
		if (base.GetComponent<AudioSource>() && source)
		{
			base.GetComponent<AudioSource>().PlayOneShot(source);
		}
	}

	private IEnumerator coScale(Vector3 defaultScale, float startScale, float endScale)
	{
		float t0 = Time.realtimeSinceStartup;
		for (float num = 0f; num < this.scaleTime; num = Time.realtimeSinceStartup - t0)
		{
			float num2 = Mathf.Clamp01(num / this.scaleTime);
			float num3 = Mathf.Lerp(startScale, endScale, num2);
			Vector3 vector = defaultScale * num3;
			base.transform.localScale = vector;
			yield return 0;
		}
		base.transform.localScale = defaultScale * endScale;
		yield break;
	}

	private IEnumerator LocalWaitForSeconds(float seconds)
	{
		float t0 = Time.realtimeSinceStartup;
		for (float num = 0f; num < seconds; num = Time.realtimeSinceStartup - t0)
		{
			yield return 0;
		}
		yield break;
	}

	private IEnumerator coHandleButtonPress(int fingerId)
	{
		this.buttonDown = true;
		bool buttonPressed = true;
		Vector3 defaultScale = base.transform.localScale;
		if (this.targetScale != 1f)
		{
			yield return base.StartCoroutine(this.coScale(defaultScale, 1f, this.targetScale));
		}
		this.PlaySound(this.buttonDownSound);
		if (this.buttonDownSpriteId != -1)
		{
			this.sprite.spriteId = this.buttonDownSpriteId;
		}
		if (this.ButtonDownEvent != null)
		{
			this.ButtonDownEvent(this);
		}
		for (;;)
		{
			Vector3 vector = Vector3.zero;
			bool flag = true;
			if (fingerId != -1)
			{
				bool flag2 = false;
				for (int i = 0; i < Input.touchCount; i++)
				{
					Touch touch = Input.GetTouch(i);
					if (touch.fingerId == fingerId)
					{
						if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
						{
							break;
						}
						vector = touch.position;
						flag2 = true;
					}
				}
				if (!flag2)
				{
					flag = false;
				}
			}
			else
			{
				if (!Input.GetMouseButton(0))
				{
					flag = false;
				}
				vector = Input.mousePosition;
			}
			if (!flag)
			{
				break;
			}
			Ray ray = this.viewCamera.ScreenPointToRay(vector);
			RaycastHit raycastHit;
			bool flag3 = base.GetComponent<Collider>().Raycast(ray, out raycastHit, float.PositiveInfinity);
			if (buttonPressed && !flag3)
			{
				if (this.targetScale != 1f)
				{
					yield return base.StartCoroutine(this.coScale(defaultScale, this.targetScale, 1f));
				}
				this.PlaySound(this.buttonUpSound);
				if (this.buttonUpSpriteId != -1)
				{
					this.sprite.spriteId = this.buttonUpSpriteId;
				}
				if (this.ButtonUpEvent != null)
				{
					this.ButtonUpEvent(this);
				}
				buttonPressed = false;
			}
			else if (!buttonPressed && flag3)
			{
				if (this.targetScale != 1f)
				{
					yield return base.StartCoroutine(this.coScale(defaultScale, 1f, this.targetScale));
				}
				this.PlaySound(this.buttonDownSound);
				if (this.buttonDownSpriteId != -1)
				{
					this.sprite.spriteId = this.buttonDownSpriteId;
				}
				if (this.ButtonDownEvent != null)
				{
					this.ButtonDownEvent(this);
				}
				buttonPressed = true;
			}
			if (buttonPressed && this.ButtonAutoFireEvent != null)
			{
				this.ButtonAutoFireEvent(this);
			}
			yield return 0;
		}
		if (buttonPressed)
		{
			if (this.targetScale != 1f)
			{
				yield return base.StartCoroutine(this.coScale(defaultScale, this.targetScale, 1f));
			}
			this.PlaySound(this.buttonPressedSound);
			if (this.buttonPressedSpriteId != -1)
			{
				this.sprite.spriteId = this.buttonPressedSpriteId;
			}
			if (this.targetObject)
			{
				this.targetObject.SendMessage(this.messageName);
			}
			if (this.ButtonUpEvent != null)
			{
				this.ButtonUpEvent(this);
			}
			if (this.ButtonPressedEvent != null)
			{
				this.ButtonPressedEvent(this);
			}
			if (base.gameObject.activeInHierarchy)
			{
				yield return base.StartCoroutine(this.LocalWaitForSeconds(this.pressedWaitTime));
			}
			if (this.buttonUpSpriteId != -1)
			{
				this.sprite.spriteId = this.buttonUpSpriteId;
			}
		}
		this.buttonDown = false;
		yield break;
	}

	private void Update()
	{
		if (this.buttonDown)
		{
			return;
		}
		bool flag = false;
		if (Input.multiTouchEnabled)
		{
			for (int i = 0; i < Input.touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				if (touch.phase == TouchPhase.Began)
				{
					Ray ray = this.viewCamera.ScreenPointToRay(touch.position);
					RaycastHit raycastHit;
					if (base.GetComponent<Collider>().Raycast(ray, out raycastHit, 100000000f) && !Physics.Raycast(ray, raycastHit.distance - 0.01f))
					{
						base.StartCoroutine(this.coHandleButtonPress(touch.fingerId));
						flag = true;
						break;
					}
				}
			}
		}
		if (!flag && Input.GetMouseButtonDown(0))
		{
			Ray ray2 = this.viewCamera.ScreenPointToRay(Input.mousePosition);
			RaycastHit raycastHit2;
			if (base.GetComponent<Collider>().Raycast(ray2, out raycastHit2, 100000000f) && !Physics.Raycast(ray2, raycastHit2.distance - 0.01f))
			{
				base.StartCoroutine(this.coHandleButtonPress(-1));
			}
		}
	}

	public delegate void ButtonHandlerDelegate(tk2dButton source);
}
