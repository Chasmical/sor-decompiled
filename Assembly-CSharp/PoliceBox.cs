using System;
using UnityEngine;
using UnityEngine.Networking;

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
		base.NetworkdamageThreshold = 50;
		base.NetworkdamageAccumulates = false;
		base.Networkhackable = true;
		this.pickUppable = false;
		this.customShadow = true;
		this.electronic = true;
		base.NetworkfireProof = true;
		base.NetworkcantMakeFollowersAttack = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.hackedParameters = false;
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
		if (!base.isBroken())
		{
			base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.interactingUsingItem, 2f, false, "Hacking"));
		}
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

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			this.buttons.Add("HackTeleporterParameters");
		}
		else if (this.interactingAgent.inventory.HasItem("Wrench"))
		{
			this.buttons.Add("UseWrenchToDeactivate");
			this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("Wrench").invItemCount + ") -20");
		}
		else
		{
			this.interactingAgent.SayDialogue("CantOperatePoliceBox");
		}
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
			if (myAction == "UseWrenchToDeactivate")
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
		}
		else
		{
			string invItemName = this.operatingItem.invItemName;
			if (invItemName != null)
			{
				if (invItemName == "Wrench")
				{
					this.UseWrenchToDeactivate();
					base.StopInteraction();
				}
			}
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
		}
		else
		{
			base.Networkfunctional = false;
			this.gc.playerAgent.SetCheckUseWithItemsAgain(this);
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "UseWrenchToDeactivate");
		}
	}

	public void HackTeleporterParameters(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			base.Networkhackable = false;
			this.hackedParameters = true;
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "HackTeleporterParameters");
		}
	}

	public void SpawnEnforcer(Agent criminal, Agent causerAgent)
	{
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = new Vector3(this.tr.position.x, this.tr.position.y - 0.64f, this.tr.position.z);
		Vector3 vector3 = new Vector3(this.tr.position.x, this.tr.position.y + 0.64f, this.tr.position.z);
		Vector3 vector4 = new Vector3(this.tr.position.x + 0.64f, this.tr.position.y, this.tr.position.z);
		Vector3 vector5 = new Vector3(this.tr.position.x - 0.64f, this.tr.position.y, this.tr.position.z);
		TileData tileData = this.gc.tileInfo.GetTileData(vector2);
		TileData tileData2 = this.gc.tileInfo.GetTileData(vector3);
		TileData tileData3 = this.gc.tileInfo.GetTileData(vector4);
		TileData tileData4 = this.gc.tileInfo.GetTileData(vector5);
		if (tileData.wallMaterial == wallMaterialType.None)
		{
			vector = vector2;
		}
		else if (tileData2.wallMaterial == wallMaterialType.None)
		{
			vector = vector3;
		}
		else if (tileData3.wallMaterial == wallMaterialType.None)
		{
			vector = vector4;
		}
		else if (tileData4.wallMaterial == wallMaterialType.None)
		{
			vector = vector5;
		}
		string text = "Cop2";
		Agent agent = this.gc.spawnerMain.SpawnAgent(vector, this, text, "PoliceBox", causerAgent);
		if (this.hackedParameters)
		{
			agent.statusEffects.ChangeHealth(-200f);
		}
		else if (criminal != null)
		{
			agent.investigationTarget = criminal;
			agent.investigatePosition = criminal.tr.position;
			agent.SetDefaultGoal("Investigate");
			agent.investigation = 1;
			agent.relationships.SetRelHate(criminal, 5);
			criminal.relationships.SetRelHate(agent, 5);
			agent.inventory.DontPlayPickupSounds(true);
			agent.inventory.AddRandWeapon();
			agent.inventory.DontPlayPickupSounds(false);
		}
		else if (causerAgent != null && causerAgent.isPlayer != 0)
		{
			agent.relationships.StartCoroutine(agent.relationships.joinPartyDelay(causerAgent, "HireAsProtection"));
			agent.relationships.LeavePartyAfterSeconds(10f);
			agent.protectingAgent = causerAgent;
			causerAgent.hasProtector = true;
			agent.SetDefaultGoal("Investigate");
			agent.investigation = 5;
			agent.inventory.DontPlayPickupSounds(true);
			agent.inventory.AddRandWeapon();
			agent.inventory.DontPlayPickupSounds(false);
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
