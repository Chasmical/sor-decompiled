using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class AlarmButton : ObjectReal
{
	[SyncVar]
	public bool switchOn;

	protected override void Awake()
	{
		base.Awake();
		this.shiftTowardWalls = true;
		base.NetworkdamageThreshold = 30;
		this.usable = true;
		this.customShadow = true;
		this.animates = true;
		this.pickUppable = false;
		base.Networkhackable = true;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		this.lastHitByAgent = this.interactingAgent;
		if (agent.agentName == "UpperCruster" || !this.hackable)
		{
			this.ToggleSwitch(this.interactingAgent, null);
		}
		else
		{
			this.interactingAgent.SayDialogue("CantUseAlarmButton");
		}
		base.StopInteraction();
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		if (!base.isBroken())
		{
			base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.interactingUsingItem, 2f, false, "Hacking"));
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			this.buttons.Add("AllAccessAlarmButton");
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "AllAccessAlarmButton")
			{
				base.Networkhackable = false;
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
			if (myAction == "ToggleSwitch")
			{
				this.ToggleSwitch(this.interactingAgent, null);
			}
		}
		this.noMoreObjectActions = false;
	}

	public void DetermineCloserAgent()
	{
		if (this.lastHitByAgent == null)
		{
			float num = 100000f;
			this.lastHitByAgent = this.gc.playerAgent;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				float num2 = Vector2.Distance(this.gc.playerAgentList[i].tr.position, this.tr.position);
				if (num2 < num && !this.gc.playerAgentList[i].ghost && !this.gc.playerAgentList[i].dead)
				{
					num = num2;
					this.lastHitByAgent = this.gc.playerAgentList[i];
				}
			}
		}
	}

	public void ToggleSwitch(Agent causerAgent, Agent criminal)
	{
		if (!this.switchOn)
		{
			if (this.gc.serverPlayer)
			{
				this.NetworkswitchOn = true;
				this.DetermineCloserAgent();
				this.gc.OwnCheck(this.lastHitByAgent, this.go, "Normal", 0);
				if (!this.destroyed || this.destroying)
				{
					base.SetObjectSprite("SwitchBasicOff");
					this.gc.audioHandler.Play(this, "ClickButton");
				}
				base.StartCoroutine(this.WaitToBecomeActive());
				this.SpawnEnforcer(causerAgent, criminal);
			}
			else
			{
				this.objectSprite.SetHighlight("Off");
				this.NetworkswitchOn = true;
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "ToggleSwitch");
			}
		}
		else
		{
			this.interactingAgent.SayDialogue("AlarmAlreadyActive");
			base.StopInteraction();
		}
	}

	public void SpawnEnforcer(Agent causerAgent, Agent criminal)
	{
		ObjectReal objectReal = null;
		float num = 99999f;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (this.gc.objectRealList[i].objectName == "PoliceBox")
			{
				float num2 = Vector2.Distance(this.gc.objectRealList[i].tr.position, this.tr.position);
				if (num2 < num)
				{
					num = num2;
					objectReal = this.gc.objectRealList[i];
				}
			}
		}
		if (objectReal != null)
		{
			PoliceBox policeBox = (PoliceBox)objectReal;
			policeBox.SpawnEnforcer(criminal, causerAgent);
		}
	}

	private IEnumerator WaitToBecomeActive()
	{
		for (;;)
		{
			yield return null;
		}
		yield break;
	}

	public override void NPCUseObject(Agent interactingNPC, PlayfieldObject extraObject)
	{
		base.NPCUseObject(interactingNPC, extraObject);
		if (!this.switchOn)
		{
			this.ToggleSwitch(interactingNPC, (Agent)extraObject);
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.SpawnEnforcer(this.lastHitByAgent, this.lastHitByAgent);
			this.DestroyMe(damagerObject);
		}
	}

	private void UNetVersion()
	{
	}

	public bool NetworkswitchOn
	{
		get
		{
			return this.switchOn;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.switchOn, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.switchOn);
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
			writer.Write(this.switchOn);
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
			this.switchOn = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.switchOn = reader.ReadBoolean();
		}
	}
}
