using System;
using UnityEngine;

public class Podium : ObjectReal
{
	public Transform cameraFocus;

	public void SetVars()
	{
		base.damageThreshold = 30;
		base.damageAccumulates = false;
		base.damageThreshold = 100;
		this.cantBeDestroyed = true;
		base.fireProof = true;
		this.customShadow = true;
		this.importantToClient = true;
		this.noMetallicSound = true;
		this.collidersDontDisappear = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		base.StopAllCoroutines();
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.cameraFocus = this.tr.Find("CameraFocus").transform;
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
	}

	protected override void Start()
	{
		base.Start();
		base.MinimapDisplay();
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (!base.isBroken())
		{
			base.ShowObjectButtons();
		}
	}

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		bool flag = false;
		if (this.interactingAgent.inventory.HasItem("MayorHat") || this.gc.debugMode || this.gc.debugControls)
		{
			this.buttons.Add("MakeSpeech");
			flag = true;
		}
		if (!flag)
		{
			this.interactingAgent.SayDialogue("CantMakeSpeech");
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null && buttonText == "MakeSpeech")
		{
			this.MakeSpeech(this.interactingAgent);
			return;
		}
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null && myAction == "MakeSpeech")
		{
			this.MakeSpeech(causerAgent);
		}
		this.noMoreObjectActions = false;
	}

	public void MakeSpeech(Agent speechAgent)
	{
		if (speechAgent.localPlayer)
		{
			bool flag = true;
			if (speechAgent.inventory.equippedArmorHead != null && speechAgent.inventory.equippedArmorHead.invItemName == "MayorHat")
			{
				flag = false;
			}
			if (flag)
			{
				InvItem invItem = speechAgent.inventory.FindItem("MayorHat");
				if (invItem != null)
				{
					speechAgent.inventory.EquipArmorHead(invItem);
				}
			}
			if (speechAgent.inventory.equippedWeapon.invItemName != "Fist")
			{
				speechAgent.inventory.UnequipWeapon();
			}
		}
		if (speechAgent.localPlayer && this.gc.multiplayerMode)
		{
			speechAgent.objectMult.SendChatAnnouncement("WonGame", speechAgent.playerUniqueID, "");
		}
		if (this.gc.serverPlayer)
		{
			this.gc.ending.enabled = true;
			if (speechAgent.possessing)
			{
				if (this.gc.serverPlayer)
				{
					speechAgent.statusEffects.DepossessStart(speechAgent.inventory.FindItem("Depossessor"), false);
					speechAgent.objectMult.SpecialAbility("Depossess", null);
				}
				else if (!speechAgent.possessingChanging)
				{
					speechAgent.objectMult.SpecialAbility("DepossessStart", null);
					speechAgent.possessingChanging = true;
				}
			}
			this.gc.ending.StartCinematics(speechAgent);
			return;
		}
		speechAgent.objectMult.ObjectAction(this.objectNetID, "MakeSpeech");
		this.gc.ending.StartCinematicsClient(speechAgent);
	}
}
