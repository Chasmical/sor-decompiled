using System;
using UnityEngine;

public class Mine : ObjectReal
{
	private PlayfieldObject savedDamagerObject;

	public bool setOff
	{
		get
		{
			return this.ora.bool1;
		}
		set
		{
			this.ora.bool1 = value;
		}
	}

	public void SetVars()
	{
		this.OnFloor = true;
		base.interactable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		base.damageAccumulates = false;
		this.noInterest = true;
		base.noLight = true;
		base.fireProof = true;
		base.damageAccumulates = false;
		this.noShadow = true;
		this.electronic = true;
		this.canExplosiveStimulate = true;
		this.dontDestroyImmediateOnClient = true;
		this.hasUpdate = true;
		this.mouseable = false;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.setOff)
		{
			this.setOff = false;
		}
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
		if (base.functional)
		{
			base.functional = false;
			base.DestroyLightReal();
		}
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null && myAction == "SetOff")
		{
			this.SetOff();
		}
		this.noMoreObjectActions = false;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (!this.destroying)
		{
			this.savedDamagerObject = damagerObject;
			this.gc.audioHandler.Stop(this, "ArmedMine");
			base.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe3()
	{
		if (this.gc.serverPlayer && !this.spawnedExplosion)
		{
			this.spawnedExplosion = true;
			this.gc.spawnerMain.SpawnExplosion(this.savedDamagerObject, this.tr.position, "Normal", false, -1, false, base.FindMustSpawnExplosionOnClients(this.savedDamagerObject));
		}
	}

	public void SetOff()
	{
		if (this.gc.serverPlayer)
		{
			this.gc.audioHandler.Play(this, "ArmedMine");
			this.setOff = true;
			this.timer = 3f;
			this.timeCountdownClock = (int)this.timer;
			base.InvokeRepeating("Countdown", 0.01f, 0.5f);
			return;
		}
		this.setOff = true;
		this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "SetOff");
	}

	public override void ObjectCollideStay(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollideStay(collidingObject, isTrigger);
		if (collidingObject.isAgent && collidingObject.playfieldObjectAgent.justLandedFrame)
		{
			this.ObjectCollide(collidingObject, isTrigger);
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
		string text = this.timeCountdownClock.ToString() ?? "";
		if (this.timeCountdownClock > 0)
		{
			this.gc.spawnerMain.SpawnStatusText(this, "Countdown", text);
		}
		this.timeCountdownClock--;
		if (this.timeCountdownClock == -1 || base.destroyed)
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
			float timer = this.timer;
		}
	}
}
