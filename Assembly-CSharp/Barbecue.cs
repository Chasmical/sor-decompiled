using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class Barbecue : ObjectReal
{
	[SyncVar]
	public bool burntOut;

	[SyncVar]
	public int fudGrilled;

	private PlayfieldObject savedDamagerObject;

	public void SetVars()
	{
		base.NetworkdamageThreshold = 15;
		this.pickUppable = true;
		this.customShadow = true;
		this.fireDoesntDamage = true;
		this.canStartFireInObject = true;
		this.customShadow = true;
		this.ambientAudio = "FlamingBarrelCrackle";
		this.NetworkfudGrilled = 5;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.savedDamagerObject = null;
		this.NetworkburntOut = false;
		this.NetworkfudGrilled = 5;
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
		if (!this.objectMultObject.hasParticleEffect)
		{
			this.gc.audioHandler.Stop(this, "FlamingBarrelCrackle");
		}
		else
		{
			this.CreateFireParticles();
		}
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		base.ShowObjectButtons();
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.burntOut)
		{
			this.interactingAgent.SayDialogue("BarbecueBurntOut");
		}
		else if (this.objectMultObject.hasParticleEffect)
		{
			if (this.interactingAgent.inventory.HasItem("Fud"))
			{
				this.buttons.Add("GrillFud");
			}
			else
			{
				this.interactingAgent.SayDialogue("CantGrillFud");
			}
		}
		else if (this.interactingAgent.inventory.HasItem("CigaretteLighter"))
		{
			this.buttons.Add("LightBarbecue");
		}
		else
		{
			this.interactingAgent.SayDialogue("CantOperateBarbecue");
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "LightBarbecue")
			{
				this.StartFireInObject();
				base.StopInteraction();
				return;
			}
			if (buttonText == "GrillFud")
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, null, 2f, true, "Grilling"));
				return;
			}
		}
		base.StopInteraction();
	}

	public override void FinishedOperating()
	{
		this.GrilledFud();
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (!(myAction == "StartFireInObject"))
			{
				if (!(myAction == "StopFireInObject"))
				{
					if (!(myAction == "CreateFireParticles"))
					{
						if (!(myAction == "StopFireParticles"))
						{
							if (myAction == "GrilledFudAfter")
							{
								this.GrilledFudAfter((int)extraFloat);
							}
						}
						else if (!this.gc.serverPlayer)
						{
							this.StopFireParticles();
						}
					}
					else if (!this.gc.serverPlayer)
					{
						this.CreateFireParticles();
					}
				}
				else
				{
					this.StopFireInObject(null);
				}
			}
			else
			{
				this.StartFireInObject();
			}
		}
		this.noMoreObjectActions = false;
	}

	public override void StartFireInObject()
	{
		if (!this.burntOut)
		{
			base.StartFireInObject();
			if (this.gc.serverPlayer)
			{
				if (!this.objectMultObject.hasParticleEffect)
				{
					this.CreateFireParticles();
					this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "CreateFireParticles");
				}
			}
			else
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "StartFireInObject");
				this.objectMultObject.NetworkhasParticleEffect = true;
			}
		}
	}

	public void GrilledFud()
	{
		InvItem invItem = this.interactingAgent.inventory.FindItem("Fud");
		int invItemCount = invItem.invItemCount;
		if (invItemCount >= this.fudGrilled)
		{
			invItemCount = this.fudGrilled;
		}
		invItem.invItemCount -= invItemCount;
		if (invItem.invItemCount <= 0)
		{
			this.interactingAgent.inventory.DestroyItem(invItem);
		}
		InvItem invItem2 = new InvItem();
		invItem2.invItemName = "HotFud";
		invItem2.SetupDetails(false);
		invItem2.invItemCount = invItemCount;
		this.interactingAgent.inventory.AddItemOrDrop(invItem2);
		invItem2.ShowPickingUpText(this.interactingAgent);
		this.gc.audioHandler.Play(this, "Grill");
		this.GrilledFudAfter(invItemCount);
	}

	public void GrilledFudAfter(int myCount)
	{
		if (this.gc.serverPlayer)
		{
			this.NetworkfudGrilled = this.fudGrilled - myCount;
			if (this.fudGrilled <= 0)
			{
				this.NetworkburntOut = true;
				this.StopFireInObject(null);
			}
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "GrilledFudAfter", (float)myCount);
		}
	}

	public void CreateFireParticles()
	{
		this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "Fire");
		Vector3 vector = new Vector3(this.tr.position.x, this.tr.position.y + 0.24f, this.tr.position.z);
		if (this.attachedParticleEffect == null)
		{
			this.attachedParticleEffect = this.gc.spawnerMain.SpawnParticleEffect("FireBarrel", vector, 0f).GetComponent<ParticleEffect>();
		}
		else
		{
			this.attachedParticleEffect.tr.position = vector;
		}
		this.attachedParticleEffect.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
		this.myParticleSystem = this.attachedParticleEffect.GetComponent<ParticleSystem>();
		this.myParticleSystem.emission.enabled = true;
		base.StartCoroutine(base.WaitToStartAmbientAudio());
		this.objectMultObject.NetworkhasParticleEffect = true;
	}

	public override void StopFireInObject(Agent myAgent)
	{
		base.StopFireInObject(myAgent);
		if (this.objectMultObject.hasParticleEffect)
		{
			if (this.gc.serverPlayer)
			{
				this.StopFireParticles();
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "StopFireParticles");
			}
			else
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "StopFireInObject");
			}
			if (myAgent != null && myAgent.localPlayer)
			{
				this.gc.sessionData.firesExtinguished[myAgent.isPlayer]++;
				if (this.gc.sessionData.firesExtinguished[myAgent.isPlayer] == this.gc.unlocks.fireUnlockAmount)
				{
					this.gc.unlocks.DoUnlock("Firefighter", "Agent");
				}
			}
		}
	}

	public override void StopFireParticles()
	{
		base.StopFireParticles();
		this.gc.audioHandler.Stop(this, "FlamingBarrelCrackle");
		if (this.lightTemp != null)
		{
			this.lightTemp.RecycleMe();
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
		this.savedDamagerObject = damagerObject;
		base.DestroyMe(damagerObject);
	}

	public override void DestroyMe3()
	{
		if ((this.gc.serverPlayer || !this.objectBeingThrown) && this.attachedParticleEffect != null && this.objectMultObject.hasParticleEffect)
		{
			this.gc.spawnerMain.SpawnFire(this.tossedBy, this.tr.position);
		}
	}

	private void UNetVersion()
	{
	}

	public bool NetworkburntOut
	{
		get
		{
			return this.burntOut;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.burntOut, 1048576U);
		}
	}

	public int NetworkfudGrilled
	{
		get
		{
			return this.fudGrilled;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.fudGrilled, 2097152U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.burntOut);
			writer.WritePackedUInt32((uint)this.fudGrilled);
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
			writer.Write(this.burntOut);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.fudGrilled);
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
			this.burntOut = reader.ReadBoolean();
			this.fudGrilled = (int)reader.ReadPackedUInt32();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.burntOut = reader.ReadBoolean();
		}
		if ((num & 2097152) != 0)
		{
			this.fudGrilled = (int)reader.ReadPackedUInt32();
		}
	}
}
