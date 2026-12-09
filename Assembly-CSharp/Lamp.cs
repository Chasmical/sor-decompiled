using System;
using UnityEngine;

public class Lamp : ObjectReal
{
	public void SetVars()
	{
		base.noLight = true;
		base.interactable = false;
		this.chestMoneyTier = 10;
		this.chestReal = true;
		base.damageThreshold = 30;
		this.canSpill = false;
		this.colliderSize = "Long";
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
		this.specialDestroySoundAddition = "LampDestroy";
		this.breakForAthleteQuest = true;
		this.ambientAudio = "LampPostAmbience";
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		try
		{
			GameObject gameObject = this.tr.Find("LightTemp2(Clone)").gameObject;
			gameObject.Recycle();
			gameObject.transform.position = new Vector2(-100f, -100f);
		}
		catch
		{
		}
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
		if ((this.gc.serverPlayer || base.functional) && (this.gc.lightingType == "Full" || this.gc.lightingType == "Med"))
		{
			LightTemp lightTemp = this.gc.spawnerMain.SpawnLightTemp(base.transform.position, this, "Lamp");
			lightTemp.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + 0.24f, lightTemp.transform.position.z);
			base.StartCoroutine(base.WaitToStartAmbientAudio());
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (base.functional)
		{
			base.functional = false;
			this.gc.audioHandler.StopSoundsOnDeath(this);
			try
			{
				this.tr.Find("LightTemp(Clone)").gameObject.Recycle();
			}
			catch
			{
			}
			try
			{
				this.tr.Find("LightTemp2(Clone)").gameObject.Recycle();
			}
			catch
			{
			}
			base.SetObjectSprite("LampOff");
			if (this.gc.serverPlayer && this.gc.multiplayerMode)
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "MakeNonFunctional");
			}
		}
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
			bool flag = false;
			if (this.lastHitByAgent != null && this.lastHitByAgent.inventory.HasItem("CubeOfLampey"))
			{
				this.canSpill = true;
				if ((!this.objectInvDatabase.isEmpty() || !this.gc.serverPlayer) && this.lastHitByAgent.localPlayer)
				{
					InvItem invItem = this.lastHitByAgent.inventory.FindItem("CubeOfLampey");
					if (invItem != null)
					{
						flag = true;
						this.lastHitByAgent.inventory.SubtractFromItemCount(invItem, 1);
						if (!this.lastHitByAgent.inventory.HasItem("CubeOfLampey"))
						{
							this.gc.spawnerMain.SpawnStatusText(this.lastHitByAgent, "UseItem", "CubeOfLampey", "Item");
							if (!this.gc.serverPlayer && this.lastHitByAgent.isPlayer > 0)
							{
								this.lastHitByAgent.objectMultPlayfield.SpawnStatusText("OutOfAmmo", "CubeOfLampey", "Item", this.lastHitByAgent.objectNetID, "", "");
							}
						}
					}
				}
			}
			if (this.objectBeingThrown && this.tossedBy != null && this.tossedBy.inventory.HasItem("CubeOfLampey"))
			{
				this.canSpill = true;
				if (!this.objectInvDatabase.isEmpty())
				{
					InvItem invItem2 = this.lastHitByAgent.inventory.FindItem("CubeOfLampey");
					if (invItem2 != null && !flag)
					{
						this.lastHitByAgent.inventory.SubtractFromItemCount(invItem2, 1);
					}
				}
			}
			base.DestroyMe(damagerObject);
		}
	}
}
