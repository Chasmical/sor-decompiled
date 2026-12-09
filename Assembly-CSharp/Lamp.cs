using System;
using UnityEngine;
using UnityEngine.Networking;

public class Lamp : ObjectReal
{
	public void SetVars()
	{
		base.NetworknoLight = true;
		base.Networkinteractable = false;
		this.chestMoneyTier = 10;
		this.chestReal = true;
		base.NetworkdamageThreshold = 30;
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
		if (this.gc.serverPlayer || this.functional)
		{
			if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
			{
				LightTemp lightTemp = this.gc.spawnerMain.SpawnLightTemp(base.transform.position, this, "Lamp");
				lightTemp.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + 0.24f, lightTemp.transform.position.z);
				base.StartCoroutine(base.WaitToStartAmbientAudio());
			}
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (this.functional)
		{
			base.Networkfunctional = false;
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
		}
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
		if (this.lastHitByAgent != null && this.lastHitByAgent.inventory.HasItem("CubeOfLampey"))
		{
			this.canSpill = true;
			if (!this.objectInvDatabase.isEmpty())
			{
				InvItem invItem = this.lastHitByAgent.inventory.FindItem("CubeOfLampey");
				if (invItem != null)
				{
					this.lastHitByAgent.inventory.SubtractFromItemCount(invItem, 1);
				}
			}
		}
		if (this.objectBeingThrown && this.tossedBy != null && this.tossedBy.inventory.HasItem("CubeOfLampey"))
		{
			this.canSpill = true;
			if (!this.objectInvDatabase.isEmpty())
			{
				InvItem invItem2 = this.lastHitByAgent.inventory.FindItem("CubeOfLampey");
				if (invItem2 != null)
				{
					this.lastHitByAgent.inventory.SubtractFromItemCount(invItem2, 1);
				}
			}
		}
		base.DestroyMe(damagerObject);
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
