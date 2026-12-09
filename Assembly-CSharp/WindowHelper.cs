using System;
using UnityEngine;
using UnityEngine.Networking;

public class WindowHelper : ObjectReal
{
	public Window window;

	public void SetVars()
	{
		base.Start();
		this.notRealObject = true;
		base.Networkinteractable = false;
		this.mouseable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		this.noInterest = true;
		this.noShadow = true;
		this.dontRecycleOrDestroy = true;
		base.GetComponent<BoxCollider2D>().size = new Vector2(0.64f, 0.64f);
		this.objectSprite.GetComponent<BoxCollider2D>().size = new Vector2(0.4f, 0.52f);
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

	private void UNetVersion()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		bool flag2;
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
	}
}
