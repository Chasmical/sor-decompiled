using System;

public class PoliceBox : ObjectReal
{
	public bool hackedParameters;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.damageThreshold = 50;
		base.damageAccumulates = false;
		base.hackable = true;
		this.pickUppable = false;
		this.customShadow = true;
		this.electronic = true;
		base.fireProof = true;
		base.cantMakeFollowersAttack = true;
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || !base.hackable || this.hackedParameters)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
			return;
		}
		base.CheckSaveWorldData();
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.boolList[elementPosition] = base.hackable;
		worldData.boolList2[elementPosition] = this.hackedParameters;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		base.hackable = worldData.boolList[elementPosition];
		this.hackedParameters = worldData.boolList2[elementPosition];
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.hackedParameters = false;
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
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (!base.isBroken())
		{
			base.ShowObjectButtons();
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

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			this.buttons.Add("HackTeleporterParameters");
			return;
		}
		if (this.interactingAgent.inventory.HasItem("Wrench"))
		{
			this.buttons.Add("UseWrenchToDeactivate");
			this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("Wrench").invItemCount.ToString() + ") -20");
			return;
		}
		this.interactingAgent.SayDialogue("CantOperatePoliceBox");
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "UseWrenchToDeactivate")
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.inventory.FindItem("Wrench"), 2f, true, "Tampering"));
				return;
			}
			if (buttonText == "HackTeleporterParameters")
			{
				this.gc.audioHandler.Play(this.interactingAgent, "Success");
				this.HackTeleporterParameters(this.interactingAgent);
				base.StopInteraction();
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
			if (!(myAction == "UseWrenchToDeactivate"))
			{
				if (myAction == "HackTeleporterParameters")
				{
					this.HackTeleporterParameters(causerAgent);
				}
			}
			else
			{
				this.UseWrenchToDeactivate();
			}
		}
		this.noMoreObjectActions = false;
	}

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
			return;
		}
		string invItemName = this.operatingItem.invItemName;
		if (invItemName != null && invItemName == "Wrench")
		{
			this.UseWrenchToDeactivate();
			base.StopInteraction();
		}
	}

	public void UseWrenchToDeactivate()
	{
		if (this.gc.serverPlayer)
		{
			this.MakeNonFunctional(this.interactingAgent);
			this.interactingAgent.inventory.SubtractFromItemCount(this.interactingAgent.inventory.FindItem("Wrench"), 20);
			this.interactingAgent.skillPoints.AddPoints("TamperPoliceBoxPoints");
			this.gc.playerAgent.SetCheckUseWithItemsAgain(this);
			return;
		}
		base.functional = false;
		this.interactingAgent.inventory.SubtractFromItemCount(this.interactingAgent.inventory.FindItem("Wrench"), 20);
		this.gc.playerAgent.SetCheckUseWithItemsAgain(this);
		this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "UseWrenchToDeactivate");
	}

	public void HackTeleporterParameters(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			base.hackable = false;
			this.hackedParameters = true;
			return;
		}
		this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "HackTeleporterParameters");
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
