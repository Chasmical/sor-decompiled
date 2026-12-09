using System;
using System.Collections;

public class LoadoutMachine : ObjectReal
{
	public InvDatabase inventory1;

	public InvDatabase inventory2;

	public InvDatabase inventory3;

	public InvDatabase inventory4;

	public bool collectedPart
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
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.damageThreshold = 15;
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
		this.canChargeRobot = true;
		this.canExplosiveStimulate = true;
		this.vendingMachine = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.collectedPart)
		{
			this.collectedPart = false;
		}
		this.inventory1.RevertAllVars();
		this.inventory2.RevertAllVars();
		this.inventory3.RevertAllVars();
		this.inventory4.RevertAllVars();
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.inventory1 = this.tr.Find("SpecialInventory1").GetComponent<InvDatabase>();
		this.inventory2 = this.tr.Find("SpecialInventory2").GetComponent<InvDatabase>();
		this.inventory3 = this.tr.Find("SpecialInventory3").GetComponent<InvDatabase>();
		this.inventory4 = this.tr.Find("SpecialInventory4").GetComponent<InvDatabase>();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
		this.inventory1.RecycleAwake();
		this.inventory1.RecycleStart();
		this.inventory2.RecycleAwake();
		this.inventory2.RecycleStart();
		this.inventory3.RecycleAwake();
		this.inventory3.RecycleStart();
		this.inventory4.RecycleAwake();
		this.inventory4.RecycleStart();
	}

	protected override void Start()
	{
		base.Start();
		base.MinimapDisplay();
		base.StartCoroutine(this.FillWhenPossible());
	}

	private IEnumerator FillWhenPossible()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		yield return null;
		this.inventory1.FillSpecialInv();
		this.inventory2.FillSpecialInv();
		this.inventory3.FillSpecialInv();
		this.inventory4.FillSpecialInv();
		yield break;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (!base.isBrokenShowButtons())
		{
			if (this.interactingAgent.bigQuest == "Alien" && this.interactingAgent.oma.bigQuestObjectCount < 3 && !this.interactingAgent.interactionHelper.interactingFar && !this.gc.loadLevel.LevelContainsMayor())
			{
				base.ShowObjectButtons();
			}
			else
			{
				this.OpenChestInventory();
			}
		}
	}

	public void OpenChestInventory()
	{
		if (this.interactingAgent.isPlayer == 1)
		{
			this.specialInvDatabase = this.inventory1;
		}
		else if (this.interactingAgent.isPlayer == 2)
		{
			this.specialInvDatabase = this.inventory2;
		}
		else if (this.interactingAgent.isPlayer == 3)
		{
			this.specialInvDatabase = this.inventory3;
		}
		else if (this.interactingAgent.isPlayer == 4)
		{
			this.specialInvDatabase = this.inventory4;
		}
		if (!base.isBroken())
		{
			base.ShowNPCChest();
		}
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		if (!base.isBroken() && !this.tempNoOperating)
		{
			base.HackObject(agent);
		}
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

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
		}
		base.FinishedOperating();
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			this.buttons.Add("CloneRandomPerson");
		}
		else
		{
			this.buttons.Add("BuyLoadoutItems");
			base.ShowCollectAlienPartButton();
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "CloneSelf")
			{
				if (this.interactingAgent.CanHaveMoreFollowers(true))
				{
					if (base.moneySuccess(buttonPrice))
					{
						this.CloneSelf(this.interactingAgent);
					}
				}
				base.StopInteraction();
				return;
			}
			if (buttonText == "BuyLoadoutItems")
			{
				this.OpenChestInventory();
				return;
			}
		}
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (myAction == "CloneSelf")
			{
				this.CloneSelf(causerAgent);
			}
		}
		this.noMoreObjectActions = false;
	}

	public void CloneSelf(Agent causerAgent)
	{
		if (!this.gc.serverPlayer)
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "CloneSelf");
		}
	}

	public override void CollectPart()
	{
		base.CollectPart();
		this.collectedPart = true;
	}

	public override bool CollectedPart()
	{
		return this.collectedPart;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}
}
