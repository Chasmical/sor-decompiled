using System;
using System.Collections;
using System.Runtime.InteropServices;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class SlimePuddle : ObjectReal
{
	[SyncVar]
	public int state;

	public Fire myFire;

	public Coroutine fireCycleCoroutine;

	public void SetVars()
	{
		this.OnFloor = true;
		base.Networkinteractable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		base.NetworkdamageAccumulates = false;
		this.noInterest = true;
		base.NetworknoLight = true;
		base.NetworkfireProof = true;
		base.NetworkdamageAccumulates = false;
		this.noShadow = true;
		this.onShadowLayer = true;
		this.usingObjectColliderChild = true;
		base.StartCoroutine(this.WaitForLoadCompleteEarly());
		base.SetSDangerousToWalk(true);
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.Networkstate = 0;
		this.myFire = null;
		base.StopAllCoroutines();
		this.pathingHelper.RevertAllVars();
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.pathingHelper = this.tr.Find("PathingHelper").GetComponent<PlayfieldObject>();
		this.objectCollider = this.tr.Find("ObjectColliderChild").GetComponent<BoxCollider2D>();
		this.originalBoxColliderSize = this.objectCollider.size;
		this.originalBoxColliderOffset = this.objectCollider.offset;
		this.originalBoxColliderActive = this.objectCollider.enabled;
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
		this.objectCollider.enabled = true;
		this.pathingHelper.RecycleAwake();
	}

	protected override void Start()
	{
		base.Start();
		if (this.gc.serverPlayer)
		{
		}
		this.objectCollider.offset = new Vector2(0f, 0f);
		this.objectCollider.size = new Vector2(0.8f, 0.8f);
	}

	private IEnumerator WaitForLoadCompleteEarly()
	{
		if (this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 11;
		this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
		yield break;
	}

	public override void ObjectCollide(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		if (collidingObject.playfieldObjectType == "Agent")
		{
			Agent agent = (Agent)collidingObject;
			if (!agent.dead && !agent.ghost && !agent.objectAgent && !agent.hologram && agent.brain.active && !agent.statusEffects.hasStatusEffect("Poisoned"))
			{
				this.gc.audioHandler.Play(agent, "Poisoned");
				agent.statusEffects.AddStatusEffect("Poisoned");
			}
		}
	}

	private void UNetVersion()
	{
	}

	public int Networkstate
	{
		get
		{
			return this.state;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.state, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.WritePackedUInt32((uint)this.state);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.state);
		}
		if (!flag2)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
		if (initialState)
		{
			this.state = (int)reader.ReadPackedUInt32();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.state = (int)reader.ReadPackedUInt32();
		}
	}
}
