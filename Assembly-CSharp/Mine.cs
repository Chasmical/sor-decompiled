using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class Mine : ObjectReal
{
	[SyncVar]
	public bool setOff;

	private PlayfieldObject savedDamagerObject;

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
		this.electronic = true;
		this.dontDestroyImmediateOnClient = true;
		this.hasUpdate = true;
		this.mouseable = false;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.NetworksetOff = false;
		this.savedDamagerObject = null;
		base.CancelInvoke();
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
		this.spr.SetSprite("Clear");
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (this.functional)
		{
			base.Networkfunctional = false;
			base.DestroyLightReal();
		}
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (myAction == "SetOff")
			{
				this.SetOff();
			}
		}
		this.noMoreObjectActions = false;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		this.savedDamagerObject = damagerObject;
		this.gc.audioHandler.Stop(this, "ArmedMine");
		base.DestroyMe(damagerObject);
	}

	public override void DestroyMe3()
	{
		if (this.gc.serverPlayer)
		{
			this.gc.spawnerMain.SpawnExplosion(this.savedDamagerObject, this.tr.position, "Normal", false, -1, false, base.FindMustSpawnExplosionOnClients(this.savedDamagerObject));
		}
	}

	public void SetOff()
	{
		if (this.gc.serverPlayer)
		{
			this.gc.audioHandler.Play(this, "ArmedMine");
			this.NetworksetOff = true;
			this.timer = 3f;
			this.timeCountdownClock = (int)this.timer;
			base.InvokeRepeating("Countdown", 0.01f, 0.5f);
		}
		else
		{
			this.NetworksetOff = true;
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "SetOff");
		}
	}

	public override void ObjectCollide(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		if (!this.setOff)
		{
			this.SetOff();
		}
	}

	public void Countdown()
	{
		string text = this.timeCountdownClock + string.Empty;
		if (this.timeCountdownClock > 0)
		{
			this.gc.spawnerMain.SpawnStatusText(this, "Countdown", text);
		}
		this.timeCountdownClock--;
		if (this.timeCountdownClock == -1 || this.destroyed)
		{
			base.CancelInvoke();
			if (this.gc.loadComplete && !this.gc.levelTransitioning)
			{
				this.DestroyMe(this.savedDamagerObject);
			}
		}
	}

	public override void ObjectUpdate()
	{
		if (this.timer > 0f)
		{
			this.timer -= Time.deltaTime;
			if (this.timer <= 0f)
			{
			}
		}
	}

	private void UNetVersion()
	{
	}

	public bool NetworksetOff
	{
		get
		{
			return this.setOff;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.setOff, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.setOff);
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
			writer.Write(this.setOff);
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
			this.setOff = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.setOff = reader.ReadBoolean();
		}
	}
}
