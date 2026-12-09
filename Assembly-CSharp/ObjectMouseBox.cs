using System;
using System.Collections;
using UnityEngine;

public class ObjectMouseBox : MonoBehaviour
{
	private GameController gc;

	private ObjectSprite objectSprite;

	public Transform tr;

	public BoxCollider2D mouseBoxCollider;

	public ObjectReal objectReal;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.mouseBoxCollider = base.GetComponent<BoxCollider2D>();
	}

	private void Start()
	{
		base.StartCoroutine(this.WaitToSetup());
	}

	private IEnumerator WaitToSetup()
	{
		do
		{
			yield return null;
			this.objectReal = base.transform.parent.GetComponent<ObjectReal>();
		}
		while (this.objectReal == null && !this.gc.loadCompleteReally);
		if (this.objectReal != null)
		{
			this.objectSprite = this.objectReal.objectSprite;
			this.objectSprite.hasObjectMouseBox = true;
			this.objectSprite.objectMouseBox = this;
			this.tr.position = new Vector3(this.objectReal.tr.position.x, this.objectReal.tr.position.y, -9.5f);
			if (this.objectReal.gc.consoleVersion)
			{
				base.gameObject.SetActive(false);
			}
		}
		else
		{
			Debug.LogError("MouseBox Error (Parent): " + this.tr.parent);
			Debug.LogError("MouseBox Error (Parent's Parent): " + this.tr.parent.transform.parent);
		}
		yield break;
	}

	private void OnMouseEnter()
	{
	}

	private void OnMouseOver()
	{
		if (this.objectSprite != null)
		{
			this.objectSprite.MouseOrTargetOver(this.gc.playerAgent);
		}
	}

	private void OnMouseExit()
	{
		if (this.objectSprite != null)
		{
			this.objectSprite.MouseOrTargetExit(this.gc.playerAgent);
		}
	}

	public virtual void OnMouseDown()
	{
		if (this.objectSprite != null)
		{
			this.objectSprite.OnMouseDown();
		}
	}
}
