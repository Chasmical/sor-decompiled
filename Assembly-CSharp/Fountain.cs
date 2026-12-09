using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class Fountain : ObjectReal
{
	public void SetVars()
	{
		base.Networkinteractable = false;
		base.NetworkdamageThreshold = 30;
		this.colliderSize = "Long";
		this.pickUppable = false;
		this.customShadow = true;
		this.lightAlpha = 64;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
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

	protected override void Start()
	{
		base.Start();
		this.spr.transform.position = new Vector3(this.spr.transform.position.x, this.spr.transform.position.y + 0.24f, this.spr.transform.position.z);
		this.objectCollider.size = new Vector2(0.64f, this.objectCollider.size.y);
		base.StartCoroutine(this.SetLightExtras());
	}

	private IEnumerator SetLightExtras()
	{
		while (this.lightReal == null)
		{
			yield return null;
		}
		this.lightReal.tr.position = new Vector3(this.lightReal.tr.position.x, this.lightReal.tr.position.y + 0.16f, this.lightReal.tr.position.z);
		yield break;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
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
