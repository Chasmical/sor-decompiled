using System;
using UnityEngine;
using UnityEngine.UI;

public class StatusText : MonoBehaviour
{
	public GameController gc;

	public Transform tr;

	public GameObject go;

	public Text myText;

	public PlayfieldObject playfieldObject;

	public int textOffset;

	public Animator animator;

	public Canvas canvas;

	public bool fakeActive;

	public bool hasSetParent;

	private void OnEnable()
	{
		this.gc = GameController.gameController;
		this.myText = base.GetComponentInChildren<Text>();
		this.tr = base.transform;
		this.go = base.gameObject;
		this.animator = base.GetComponent<Animator>();
		this.canvas = base.GetComponent<Canvas>();
		this.animator.enabled = true;
	}

	private void OnDisable()
	{
		this.tr.localScale = new Vector3(1f, 1f, 1f);
	}

	public void FakeSetActive()
	{
		this.fakeActive = true;
		this.OnEnable();
	}

	public void FakeSetInactive()
	{
		this.fakeActive = false;
		this.OnDisable();
	}

	private void Start()
	{
		if (this.gc.changeFont)
		{
			this.gc.SetFont(this.myText);
		}
		if (!this.fakeActive)
		{
			this.animator.enabled = false;
		}
	}

	public void DestroyMe()
	{
		if (this.fakeActive)
		{
			this.animator.enabled = false;
			this.myText.text = string.Empty;
			this.gc.statusTextList.Remove(this);
			if (base.gameObject)
			{
				this.FakeSetInactive();
				base.gameObject.Recycle();
			}
		}
	}

	private void LateUpdate()
	{
		if (!this.fakeActive)
		{
			return;
		}
		if (this.playfieldObject == null)
		{
			return;
		}
		if (this.playfieldObject.tr == null)
		{
			return;
		}
		Vector3 zero = Vector3.zero;
		if (this.playfieldObject.objectSprite.tr.localScale.x > 1f)
		{
			zero = new Vector3(this.playfieldObject.objectSprite.tr.position.x, this.playfieldObject.tr.position.y + 0.9f + (this.playfieldObject.objectSprite.tr.localScale.x / 1.6f - 0.625f), this.playfieldObject.tr.position.z);
		}
		else
		{
			zero = new Vector3(this.playfieldObject.tr.position.x, this.playfieldObject.objectSprite.tr.position.y + 0.12f + 0.52f * (float)this.textOffset + (this.playfieldObject.objectSprite.tr.localScale.x / 1.6f - 0.625f), this.playfieldObject.tr.position.z);
		}
		if (this.gc.finishedLevel && (this.gc.coopMode || this.gc.fourPlayerMode) && this.playfieldObject.playfieldObjectAgent != null && this.playfieldObject.playfieldObjectAgent.isPlayer != 0)
		{
			if (this.playfieldObject.playfieldObjectAgent.isPlayer == 1)
			{
				zero = new Vector3(zero.x - 3f, zero.y, zero.z);
			}
			else if (this.playfieldObject.playfieldObjectAgent.isPlayer == 2)
			{
				zero = new Vector3(zero.x + 3f, zero.y, zero.z);
			}
			else if (this.playfieldObject.playfieldObjectAgent.isPlayer == 3)
			{
				zero = new Vector3(zero.x - 3f, zero.y - 6f, zero.z);
			}
			else if (this.playfieldObject.playfieldObjectAgent.isPlayer == 4)
			{
				zero = new Vector3(zero.x + 3f, zero.y - 6f, zero.z);
			}
		}
		this.tr.position = zero;
		if (this.gc.fourPlayerMode && this.gc.splitScreen)
		{
			this.tr.localScale = new Vector3(0.8f, 0.8f, 1f);
		}
	}
}
