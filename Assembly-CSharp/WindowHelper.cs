using System;
using UnityEngine;

public class WindowHelper : ObjectReal
{
	public Window window;

	public void SetVars()
	{
		base.Start();
		this.notRealObject = true;
		this.innerHelperObject = true;
		base.interactable = false;
		this.mouseable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		this.noInterest = true;
		this.noShadow = true;
		this.dontRecycleOrDestroy = true;
		BoxCollider2D component = base.GetComponent<BoxCollider2D>();
		BoxCollider2D component2 = this.objectSprite.GetComponent<BoxCollider2D>();
		if (component.size != new Vector2(0.64f, 0.64f))
		{
			component.size = new Vector2(0.64f, 0.64f);
		}
		if (component2.size != Vector2.zero)
		{
			component2.GetComponent<BoxCollider2D>().size = Vector2.zero;
		}
	}

	public override void RevertAllVars()
	{
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
	}
}
