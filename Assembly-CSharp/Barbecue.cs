using System;
using UnityEngine;
using UnityEngine.Networking;

public class Barbecue : ObjectReal
{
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
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.savedDamagerObject = null;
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
		if (this.objectMultObject.hasParticleEffect)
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
						if (myAction == "StopFireParticles")
						{
							if (!this.gc.serverPlayer)
							{
								this.StopFireParticles();
							}
						}
					}
					else if (!this.gc.serverPlayer)
					{
						this.CreateFireParticles();
					}
				}
				else
				{
					this.StopFireInObject();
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

	public void GrilledFud()
	{
		InvItem invItem = this.interactingAgent.inventory.FindItem("Fud");
		int invItemCount = invItem.invItemCount;
		this.interactingAgent.inventory.DestroyItem(invItem);
		InvItem invItem2 = new InvItem();
		invItem2.invItemName = "HotFud";
		invItem2.SetupDetails(false);
		invItem2.invItemCount = invItemCount;
		this.interactingAgent.inventory.AddItem(invItem2);
		invItem2.ShowPickingUpText(this.interactingAgent);
		if (this.gc.audioHandler.newCraig)
		{
			this.gc.audioHandler.Play(this, "Grill");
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

	public override void StopFireInObject()
	{
		base.StopFireInObject();
		if (this.gc.serverPlayer)
		{
			this.StopFireParticles();
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "StopFireParticles");
		}
		else
		{
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "StopFireInObject");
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
