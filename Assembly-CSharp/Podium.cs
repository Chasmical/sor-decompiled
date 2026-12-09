using System;
using UnityEngine;
using UnityEngine.Networking;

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
		if (this.interactingAgent.inventory.HasItem("MayorHat"))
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
		if (buttonText != null)
		{
			if (buttonText == "MakeSpeech")
			{
				this.MakeSpeech();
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
			if (myAction == "MakeSpeech")
			{
				this.MakeSpeech();
			}
		}
		this.noMoreObjectActions = false;
	}

	public void MakeSpeech()
	{
		if (this.interactingAgent.localPlayer)
		{
			bool flag = true;
			if (this.interactingAgent.inventory.equippedArmorHead != null && this.interactingAgent.inventory.equippedArmorHead.invItemName == "MayorHat")
			{
				flag = false;
			}
			if (flag)
			{
				InvItem invItem = this.interactingAgent.inventory.FindItem("MayorHat");
				if (invItem != null)
				{
					this.interactingAgent.inventory.EquipArmorHead(invItem);
				}
			}
			if (this.interactingAgent.inventory.equippedWeapon.invItemName != "Fist")
			{
				this.interactingAgent.inventory.UnequipWeapon();
			}
		}
		if (this.interactingAgent.localPlayer && this.gc.multiplayerMode)
		{
			this.interactingAgent.objectMult.SendChatAnnouncement("WonGame", this.interactingAgent.playerUniqueID, string.Empty);
		}
		if (this.gc.serverPlayer)
		{
			Agent interactingAgent = this.interactingAgent;
			this.gc.ending.enabled = true;
			if (this.interactingAgent.possessing)
			{
				if (this.gc.serverPlayer)
				{
					this.interactingAgent.statusEffects.DepossessStart(this.interactingAgent.inventory.FindItem("Depossessor"), false);
					this.interactingAgent.objectMult.SpecialAbility("Depossess", null);
				}
				else
				{
					this.interactingAgent.objectMult.SpecialAbility("DepossessStart", null);
				}
			}
			this.gc.ending.StartCinematics(interactingAgent);
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "MakeSpeech");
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
