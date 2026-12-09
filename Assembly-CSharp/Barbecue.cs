using System;
using UnityEngine;

public class Barbecue : ObjectReal
{
	private PlayfieldObject savedDamagerObject;

	public bool burntOut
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

	public int fudGrilled
	{
		get
		{
			return this.ora.objectInt1;
		}
		set
		{
			this.ora.objectInt1 = value;
		}
	}

	public void SetVars()
	{
		base.damageThreshold = 15;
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
		if (this.burntOut)
		{
			this.burntOut = false;
		}
		if (this.fudGrilled != 5)
		{
			this.fudGrilled = 5;
		}
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || this.burntOut || this.fudGrilled != 0 || this.ora.hasParticleEffect)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
			return;
		}
		base.CheckSaveWorldData();
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.boolList[elementPosition] = this.burntOut;
		worldData.intList[elementPosition] = this.fudGrilled;
		worldData.boolList2[elementPosition] = this.ora.hasParticleEffect;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.burntOut = worldData.boolList[elementPosition];
		this.fudGrilled = worldData.intList[elementPosition];
		this.ora.hasParticleEffect = worldData.boolList[elementPosition];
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
		if (this.gc.serverPlayer)
		{
			this.fudGrilled = 5;
		}
		if (!this.ora.hasParticleEffect)
		{
			this.gc.audioHandler.Stop(this, "FlamingBarrelCrackle");
			return;
		}
		this.CreateFireParticles();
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
			return;
		}
		if (this.ora.hasParticleEffect)
		{
			if (this.interactingAgent.inventory.HasItem("Fud"))
			{
				this.buttons.Add("GrillFud");
				return;
			}
			this.interactingAgent.SayDialogue("CantGrillFud");
			return;
		}
		else
		{
			if (this.interactingAgent.inventory.HasItem("CigaretteLighter"))
			{
				this.buttons.Add("LightBarbecue");
				return;
			}
			this.interactingAgent.SayDialogue("CantOperateBarbecue");
			return;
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
				if (!this.ora.hasParticleEffect)
				{
					this.CreateFireParticles();
					this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "CreateFireParticles");
					return;
				}
			}
			else
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "StartFireInObject");
				this.ora.hasParticleEffect = true;
			}
		}
	}

	public void GrilledFud()
	{
		InvItem invItem = this.interactingAgent.inventory.FindItem("Fud");
		int num = invItem.invItemCount;
		if (!this.gc.challenges.Contains("NoLimits") && num >= this.fudGrilled)
		{
			num = this.fudGrilled;
		}
		invItem.invItemCount -= num;
		if (invItem.invItemCount <= 0)
		{
			this.interactingAgent.inventory.DestroyItem(invItem);
		}
		InvItem invItem2 = new InvItem();
		invItem2.invItemName = "HotFud";
		invItem2.SetupDetails(false);
		invItem2.invItemCount = num;
		this.interactingAgent.inventory.AddItemOrDrop(invItem2);
		invItem2.ShowPickingUpText(this.interactingAgent);
		this.gc.audioHandler.Play(this, "Grill");
		this.GrilledFudAfter(num);
	}

	public void GrilledFudAfter(int myCount)
	{
		if (!this.gc.challenges.Contains("NoLimits"))
		{
			if (this.gc.serverPlayer)
			{
				this.fudGrilled -= myCount;
				if (this.fudGrilled <= 0)
				{
					this.burntOut = true;
					this.StopFireInObject(null);
					return;
				}
			}
			else
			{
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "GrilledFudAfter", (float)myCount);
			}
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
		this.ora.hasParticleEffect = true;
	}

	public override void StopFireInObject(Agent myAgent)
	{
		base.StopFireInObject(myAgent);
		if (this.ora.hasParticleEffect)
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
			base.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe3()
	{
		if ((this.gc.serverPlayer || !this.objectBeingThrown) && this.attachedParticleEffect != null && this.ora.hasParticleEffect)
		{
			this.gc.spawnerMain.SpawnFire(this.tossedBy, this.tr.position);
		}
	}
}
